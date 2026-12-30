@echo off
setlocal
set "ROOT=%~dp0"
for %%I in ("%ROOT%..\UnityData") do set "DATA=%%~fI"
set "TEMP=%DATA%\Temp"
set "TMP=%TEMP%"
set "UPM_CACHE_ROOT=%DATA%\Cache\UPM"
set "ASSETSTORE_CACHE_PATH=%DATA%\Cache\AssetStore"
set "BEE_CACHE_DIRECTORY=%DATA%\Cache\Bee"
if not exist "%TEMP%" mkdir "%TEMP%"
set "EDITOR=%ROOT%..\UnityHub\Editor\6000.7.1f1\Editor\Unity.exe"
if not exist "%EDITOR%" set "EDITOR=%ProgramFiles%\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe"
if not "%~1"=="" set "EDITOR=%~f1"
if not exist "%EDITOR%" (
    echo Unity 6000.7.1f1 was not found. Install it from Unity Hub, or pass the full Unity.exe path.
    echo Official Unity Hub link: unityhub://6000.7.1f1/d6f3d73be958
    pause
    exit /b 1
)
if not exist "%ROOT%Build" mkdir "%ROOT%Build"
findstr /r /c:"^  bundleVersion: [0-9][0-9]*\.[0-9][0-9]*\.[0-9][0-9]*-beta" "%ROOT%ProjectSettings\ProjectSettings.asset" >nul
if errorlevel 1 (
    python -B "%ROOT%Distribution\StageOpening.py" "%EDITOR%"
) else (
    start /wait "" "%EDITOR%" -batchmode -quit -projectPath "%ROOT%." -buildTarget Win64 -buildWindows64Player "%ROOT%Build\Tomorrow.exe" -logFile "%ROOT%Build\Editor.log"
)
if errorlevel 1 goto failure
findstr /i /c:"Shader error in" /c:"error CS" "%ROOT%Build\Editor.log" >nul
if not errorlevel 1 goto failure
if not exist "%ROOT%Build\Tomorrow.exe" goto failure
if exist "%ROOT%LanguagePacks\zh-CN\strings.txt" (
    if not exist "%ROOT%Build\LanguagePacks\zh-CN" mkdir "%ROOT%Build\LanguagePacks\zh-CN"
    copy /y "%ROOT%LanguagePacks\zh-CN\strings.txt" "%ROOT%Build\LanguagePacks\zh-CN\strings.txt" >nul
    if errorlevel 1 goto failure
    copy /y "%ROOT%LanguagePacks\zh-CN\market.txt" "%ROOT%Build\LanguagePacks\zh-CN\market.txt" >nul
    if errorlevel 1 goto failure
)
echo Build complete: "%ROOT%Build\Tomorrow.exe"
exit /b 0
:failure
echo Build failed. Check "%ROOT%Build\Editor.log".
pause
exit /b 1
