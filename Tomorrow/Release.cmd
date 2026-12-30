@echo off
setlocal
set "ROOT=%~dp0"
tasklist /fi "imagename eq Tomorrow.exe" /nh | findstr /i /c:"Tomorrow.exe" >nul
if not errorlevel 1 (
    echo Close Tomorrow before building.
    exit /b 2
)
call "%ROOT%Build.cmd"
if errorlevel 1 exit /b 1
if "%~1"=="" (
    pwsh -NoProfile -File "%ROOT%Distribution\Package.ps1"
) else (
    pwsh -NoProfile -File "%ROOT%Distribution\Package.ps1" -Feed "%~1"
)
exit /b %errorlevel%
