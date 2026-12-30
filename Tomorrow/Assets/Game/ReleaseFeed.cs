using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace Tomorrow
{
    [Serializable]
    public sealed class ReleaseInfo
    {
        public string product,version,file,sha256;
        public long bytes;
        static Version Number(string value)
        {
            var parts=Regex.Match(value??"",@"\A(0|[1-9][0-9]{0,3})\.(0|[1-9][0-9]{0,3})\.(0|[1-9][0-9]{0,3})(-beta)?\z");
            if(!parts.Success) throw new InvalidDataException();
            return new Version(int.Parse(parts.Groups[1].Value),int.Parse(parts.Groups[2].Value),int.Parse(parts.Groups[3].Value),parts.Groups[4].Success?0:1);
        }
        public bool Newer(string current)
        {
            if(product!="Tomorrow" || file!="Tomorrow-"+version+"-win64.exe" || bytes<1 || bytes>1073741824 || !Regex.IsMatch(sha256??"",@"\A[a-fA-F0-9]{64}\z")) throw new InvalidDataException();
            return Number(version)>Number(current);
        }
    }

    public sealed class ReleaseFeed
    {
        readonly Uri online;
        readonly string folder;
        public bool Remote => online!=null;
        public ReleaseFeed(string source)
        {
            source=source.Trim().Trim('"');
            if(source.StartsWith("https://",StringComparison.OrdinalIgnoreCase))
            {
                var url=new Uri(source,UriKind.Absolute);
                if(url.Scheme!="https" || url.UserInfo.Length>0 || url.Query.Length>0 || url.Fragment.Length>0 || !url.AbsolutePath.EndsWith("/latest.json",StringComparison.Ordinal) || source.Contains("\\")) throw new ArgumentException();
                online=url;
            }
            else
            {
                if(!Regex.IsMatch(source,@"\A(?:[a-zA-Z]:[\\/]|\\\\[^.?\\/][^\\/]*\\[^\\/]+)") || source.IndexOfAny(Path.GetInvalidPathChars())>=0) throw new ArgumentException();
                string path=Path.GetFullPath(source);
                folder=string.Equals(Path.GetFileName(path),"latest.json",StringComparison.OrdinalIgnoreCase)?Path.GetDirectoryName(path):path;
            }
        }
        static bool Redirect(Uri start,Uri next)
        {
            if(next.Scheme!="https" || next.UserInfo.Length>0) return false;
            if(start.Authority==next.Authority) return true;
            return start.Authority=="github.com" && (next.Authority=="release-assets.githubusercontent.com" || next.Authority=="objects.githubusercontent.com");
        }
        async Task Transfer(string name,Stream output,long limit,Action<long> report,CancellationToken ct)
        {
            async Task Copy(Stream input)
            {
                long total=0;
                var buffer=new byte[65536];
                while(true)
                {
                    int count=await input.ReadAsync(buffer,0,buffer.Length,ct).ConfigureAwait(false);
                    if(count==0) break;
                    total+=count;
                    if(total>limit) throw new InvalidDataException();
                    output.Write(buffer,0,count);
                    report?.Invoke(total);
                }
            }
            if(!Remote)
            {
                using var file=File.OpenRead(Path.Combine(folder,name));
                await Copy(file).ConfigureAwait(false);
                return;
            }
            using var client=new HttpClient(new HttpClientHandler { AllowAutoRedirect=false, UseCookies=false });
            client.DefaultRequestHeaders.UserAgent.ParseAdd("Tomorrow-Windows/1.0");
            Uri url=new Uri(online,name);
            for(int i=0;i<6;i++)
            {
                using var response=await client.GetAsync(url,HttpCompletionOption.ResponseHeadersRead,ct).ConfigureAwait(false);
                if((int)response.StatusCode>=300 && (int)response.StatusCode<400 && response.Headers.Location!=null)
                {
                    url=new Uri(url,response.Headers.Location);
                    if(!Redirect(online,url)) throw new InvalidDataException();
                    continue;
                }
                if(response.StatusCode!=HttpStatusCode.OK) throw new IOException();
                if(response.Content.Headers.ContentLength>limit) throw new InvalidDataException();
                using var stream=await response.Content.ReadAsStreamAsync().ConfigureAwait(false);
                using var abort=ct.Register(stream.Dispose);
                await Copy(stream).ConfigureAwait(false);
                return;
            }
            throw new IOException();
        }
        public async Task<string> Read(CancellationToken ct)
        {
            using var data=new MemoryStream();
            await Transfer("latest.json",data,16384,null,ct).ConfigureAwait(false);
            return new UTF8Encoding(false,true).GetString(data.ToArray()).TrimStart('\uFEFF');
        }
        public async Task<string> Fetch(ReleaseInfo item,string current,string destination,Action<long> progress,CancellationToken ct)
        {
            if(!item.Newer(current)) throw new InvalidDataException();
            Directory.CreateDirectory(destination);
            string partial=Path.Combine(destination,Guid.NewGuid().ToString("N")+".part");
            string target=Path.Combine(destination,item.file);
            try
            {
                using(var output=new FileStream(partial,FileMode.CreateNew,FileAccess.ReadWrite,FileShare.None))
                {
                    await Transfer(item.file,output,item.bytes,progress,ct).ConfigureAwait(false);
                    if(output.Length!=item.bytes) throw new InvalidDataException();
                    output.Position=0;
                    using var hash=SHA256.Create();
                    string actual=BitConverter.ToString(hash.ComputeHash(output)).Replace("-","");
                    if(!actual.Equals(item.sha256,StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException();
                }
                ct.ThrowIfCancellationRequested();
                if(File.Exists(target)) File.Replace(partial,target,null); else File.Move(partial,target);
                return target;
            }
            finally { if(File.Exists(partial)) File.Delete(partial); }
        }
    }
}
