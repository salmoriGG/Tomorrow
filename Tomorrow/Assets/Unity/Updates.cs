using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace Tomorrow
{
    public sealed partial class HideoutHost
    {
        bool updates,autoCheck,fetching;
        string channel="",editChannel="",updateStatus="feedEmpty",downloaded,updateRoot;
        string VersionName => Application.version.Replace("-beta"," Beta");
        string Preferences => Path.Combine(updateRoot,"UpdateSource.txt");
        ReleaseFeed feed;
        ReleaseInfo release;
        CancellationTokenSource timeout;
        Task<string> transfer;
        long received;
        bool Busy => transfer!=null;
        void LoadUpdates(string project,string data)
        {
            updateRoot=data;
            try
            {
                bool custom=File.Exists(Preferences);
                string file=custom?Preferences:Path.Combine(project,"DefaultFeed.txt");
                if(!File.Exists(file) || new FileInfo(file).Length>4096) return;
                var lines=File.ReadAllLines(file);
                channel=editChannel=lines.Length>0?lines[0].Trim():"";
                if(channel.Length==0) return;
                feed=new ReleaseFeed(channel);
                autoCheck=feed.Remote && (!custom || lines.Length>1 && lines[1]=="auto");
                updateStatus="feedReady";
                if(autoCheck) CheckUpdates();
            }
            catch(Exception) { updateStatus="feedBad"; }
        }
        void SaveSource(bool check)
        {
            try
            {
                string value=editChannel.Trim().Trim('"');
                if(value.Contains("\r") || value.Contains("\n")) throw new ArgumentException();
                var next=value.Length>0?new ReleaseFeed(value):null;
                bool enabled=autoCheck && next!=null && next.Remote;
                Directory.CreateDirectory(updateRoot);
                File.WriteAllLines(Preferences,new[]{value,enabled?"auto":"manual"});
                editChannel=channel=value; autoCheck=enabled; feed=next;
                release=null; downloaded=null;
                updateStatus=feed==null?"feedEmpty":"feedReady";
                if(check && feed!=null) CheckUpdates();
            }
            catch(ArgumentException) { updateStatus="feedBad"; }
            catch(UriFormatException) { updateStatus="feedBad"; }
            catch(Exception) { updateStatus="feedWrite"; }
        }
        void CheckUpdates()
        {
            if(Busy || feed==null) return;
            release=null; downloaded=null; fetching=false; updateStatus="feedLooking";
            timeout=new CancellationTokenSource(TimeSpan.FromSeconds(16));
            var token=timeout.Token;
            transfer=Task.Run(()=>feed.Read(token),token);
        }
        void GetUpdate()
        {
            if(Busy || release==null) return;
            fetching=true; Interlocked.Exchange(ref received,0); updateStatus="feedGetting";
            timeout=new CancellationTokenSource(TimeSpan.FromMinutes(15));
            var token=timeout.Token;
            string version=Application.version;
            transfer=Task.Run(()=>feed.Fetch(release,version,Path.Combine(updateRoot,"Updates"),n=>Interlocked.Exchange(ref received,n),token),token);
        }
        void PollUpdate()
        {
            if(!Busy || !transfer.IsCompleted) return;
            try
            {
                var result=transfer.GetAwaiter().GetResult();
                if(timeout.IsCancellationRequested) throw new OperationCanceledException();
                if(fetching)
                {
                    downloaded=result; updateStatus="feedDone";
                }
                else
                {
                    var item=JsonUtility.FromJson<ReleaseInfo>(result);
                    if(item==null) throw new InvalidDataException();
                    if(item.Newer(Application.version))
                    {
                        release=item; updateStatus="feedFound";
                        if(!updates) Notify("feedFound");
                    }
                    else updateStatus="feedLatest";
                }
            }
            catch(Exception e)
            {
                updateStatus=timeout.IsCancellationRequested?"feedStopped":e is InvalidDataException || e is ArgumentException?"feedInvalid":"feedError";
            }
            finally { transfer=null; timeout.Dispose(); timeout=null; fetching=false; }
        }
        void ShowDownloaded()
        {
            try
            {
                if(!File.Exists(downloaded)) { downloaded=null; updateStatus="feedError"; return; }
                if(!Save()) return;
                System.Diagnostics.Process.Start("explorer.exe","/select,\""+downloaded+"\"");
                Application.Quit();
            }
            catch(Exception) { updateStatus="feedError"; }
        }
        void UpdatePanel()
        {
            Scrim();
            float x=width/2-327,y=height/2-242+lift;
            Pane(R(x,y,654,484),28);
            Glyph(Mark.Update,x+37,y+35,22,Ice);
            Label(R(x+58,y+17,345,36),T("updateMenu"),22,Text,true);
            Label(R(x+417,y+17,205,36),VersionName,17,Amber,true,TextAnchor.MiddleRight);
            Surface(R(x+26,y+68,602,91),19,Quiet);
            string status=T(updateStatus);
            if(release!=null && !fetching) status+="   /   "+release.version;
            if(fetching) status+="   "+(100*Interlocked.Read(ref received)/release.bytes)+"%";
            Label(R(x+42,y+74,570,43),status,15,Text,true,TextAnchor.MiddleLeft,true);
            if(fetching) Fill(R(x+42,y+112,570f*Interlocked.Read(ref received)/release.bytes,3),Aqua);
            Label(R(x+42,y+116,570,39),T(downloaded==null?"feedHint":"feedRun"),13,Dim,false,TextAnchor.MiddleLeft,true);
            Label(R(x+27,y+172,595,30),T("feedSource"),14,Amber,true);
            var box=R(x+26,y+206,602,37);
            if(Busy) { Surface(box,14,Quiet); Label(box,channel,14,Dim); }
            else editChannel=Field(box,"ReleaseURL",editChannel,790);
            Copy(x+27,y+252,592,55,T("feedHelp"),Dim,13);
            if(!Busy)
            {
                Label(R(x+28,y+310,231,37),T("feedAuto"),14,Text,true);
                if(SwitchGlass(R(x+259,y+314,56,29),1,autoCheck) || Touch(R(x+26,y+310,231,37))) autoCheck=!autoCheck;
                if(Button(R(x+334,y+310,142,37),T("feedPaste"))) editChannel=GUIUtility.systemCopyBuffer.Trim();
                if(Button(R(x+486,y+310,142,37),T("feedOff"))) { editChannel=""; SaveSource(false); }
            }
            Label(R(x+26,y+353,602,46),T("feedTrust"),13,Dim,false,TextAnchor.MiddleLeft,true);
            if(Button(R(x+26,y+413,140,44),T("done"))) { Fold(()=>updates=false); return; }
            if(Busy)
            {
                if(Button(R(x+406,y+413,222,44),T("back"))) timeout.Cancel();
            }
            else
            {
                bool offer=release!=null && editChannel==channel;
                if(Button(R(x+176,y+413,offer?181:452,44),T("feedCheck"),!offer)) SaveSource(true);
                else if(offer && Button(R(x+367,y+413,261,44),T(downloaded==null?"feedDownload":"feedReveal"),true))
                {
                    if(downloaded==null) GetUpdate(); else ShowDownloaded();
                }
            }
        }
    }
}
