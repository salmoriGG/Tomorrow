Unicode true
RequestExecutionLevel user
ManifestSupportedOS all
SetCompressor /SOLID lzma
SetCompressorDictSize 32
SetDatablockOptimize on
CRCCheck force
!include MUI2.nsh
!include x64.nsh
!include WinVer.nsh
!include FileFunc.nsh
!include WordFunc.nsh
!define KEY "Software\Microsoft\Windows\CurrentVersion\Uninstall\Tomorrow.Windows.x64"
Name "Tomorrow ${DISPLAY}"
OutFile "${OUTPUT}"
InstallDir "$LOCALAPPDATA\Programs\Tomorrow"
InstallDirRegKey HKCU "${KEY}" "InstallLocation"
BrandingText "Tomorrow  /  ${DISPLAY}"
VIProductVersion "${NUMERIC}"
VIAddVersionKey "ProductName" "Tomorrow"
VIAddVersionKey "ProductVersion" "${DISPLAY}"
VIAddVersionKey "FileDescription" "Tomorrow ${DISPLAY} - Windows x64 Setup"
VIAddVersionKey "FileVersion" "${NUMERIC}"
VIAddVersionKey "LegalCopyright" "Tomorrow"
!define MUI_ABORTWARNING
!define MUI_WELCOMEPAGE_TITLE "Tomorrow  /  ${DISPLAY}"
!define MUI_WELCOMEPAGE_TEXT "Install or update Tomorrow for this Windows user.$\r$\n$\r$\nClose the game first. No Unity Editor or administrator account is required.$\r$\n$\r$\nFor an upgrade, keep the existing location. Your saves and update preferences will be preserved."
!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_DIRECTORY
!insertmacro MUI_PAGE_INSTFILES
!define MUI_FINISHPAGE_RUN "$INSTDIR\Game\Tomorrow.exe"
!define MUI_FINISHPAGE_RUN_TEXT "Play Tomorrow"
!define MUI_FINISHPAGE_RUN_NOTCHECKED
!insertmacro MUI_PAGE_FINISH
!define MUI_UNCONFIRMPAGE_TEXT_TOP "Remove Tomorrow? Saved games, downloaded updates and update preferences will be kept."
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_LANGUAGE "English"
Var Detached
Var Stage
Var Old
Var Root

!macro fail message
    MessageBox MB_OK|MB_ICONSTOP "${message}" /SD IDOK
    SetErrorLevel 2
    Abort
!macroend

!macro closeCheck
    FindWindow $0 "UnityWndClass" "Tomorrow"
    ${If} $0 != 0
        !insertmacro fail "Save and close Tomorrow before continuing."
    ${EndIf}
!macroend

Function .onInit
    ${IfNot} ${RunningX64}
    ${OrIfNot} ${AtLeastWin10}
        !insertmacro fail "Tomorrow requires 64-bit Windows 10 or 11."
    ${EndIf}
    System::Call 'kernel32::CreateMutexW(p0,i0,w "Local\Tomorrow.Windows.Setup")p.r1 ?e'
    Pop $0
    ${If} $0 == 183
        !insertmacro fail "Another Tomorrow installation is in progress."
    ${EndIf}
    ${GetParameters} $0
    ClearErrors
    ${GetOptions} $0 "/NOINTEGRATION" $1
    ${IfNot} ${Errors}
        StrCpy $Detached 1
    ${Else}
        StrCpy $Detached 0
    ${EndIf}
    !insertmacro closeCheck
FunctionEnd

Section "Tomorrow"
    SetShellVarContext current
    SetRegView 64
    !insertmacro closeCheck
    ${If} $Detached == 0
        ReadRegStr $0 HKCU "${KEY}" "InstallLocation"
        ${If} $0 != ""
        ${AndIf} $0 != $INSTDIR
        ${AndIf} ${FileExists} "$0\Game\Installed.txt"
            !insertmacro fail "Keep the existing installation folder to upgrade: $0"
        ${EndIf}
    ${EndIf}
    ${If} ${FileExists} "$INSTDIR\Tomorrow.exe"
    ${OrIf} ${FileExists} "$INSTDIR\Assets\*.*"
        !insertmacro fail "Select a separate installation folder, not a development build or Unity project."
    ${EndIf}
    StrCpy $Old ""
    ${If} ${FileExists} "$INSTDIR\Game\*.*"
        ReadINIStr $0 "$INSTDIR\Game\Installed.txt" "Tomorrow" "Version"
        ${If} $0 == ""
            !insertmacro fail "The Game folder is not a managed Tomorrow installation. Choose another location."
        ${EndIf}
        ${VersionCompare} "$0" "${NUMERIC}" $1
        ${If} $1 == 1
            !insertmacro fail "A newer Tomorrow release is already installed."
        ${EndIf}
        StrCpy $Old "$INSTDIR\Game"
    ${ElseIf} ${FileExists} "$INSTDIR\Uninstall.exe"
        !insertmacro fail "This directory is already used by another application. Choose a new folder."
    ${EndIf}
    ClearErrors
    CreateDirectory "$INSTDIR"
    GetTempFileName $Stage "$INSTDIR"
    ${If} ${Errors}
        !insertmacro fail "Choose a writable location for this user."
    ${EndIf}
    Delete "$Stage"
    SetOutPath "$Stage"
    ${If} ${Errors}
        !insertmacro fail "Unable to prepare the game folder."
    ${EndIf}
    File /r "${PAYLOAD}\*.*"
    SetOutPath "$INSTDIR"
    ${If} ${Errors}
    ${OrIfNot} ${FileExists} "$Stage\Tomorrow.exe"
        StrCpy $Root "$Stage"
        !include "${CLEAN}"
        !insertmacro fail "Could not extract the game. The previous version was not replaced."
    ${EndIf}
    ${If} $Old != ""
        GetTempFileName $Old "$INSTDIR"
        Delete "$Old"
        ClearErrors
        Rename "$INSTDIR\Game" "$Old"
        ${If} ${Errors}
            StrCpy $Root "$Stage"
            !include "${CLEAN}"
            !insertmacro fail "The game is in use. Close Tomorrow and run setup again."
        ${EndIf}
    ${EndIf}
    ClearErrors
    Rename "$Stage" "$INSTDIR\Game"
    ${If} ${Errors}
        ${If} $Old != ""
            Rename "$Old" "$INSTDIR\Game"
        ${EndIf}
        !insertmacro fail "Installation could not finish. Reopen setup to retry."
    ${EndIf}
    ClearErrors
    WriteUninstaller "$INSTDIR\Uninstall.exe"
    ${If} ${Errors}
        Rename "$INSTDIR\Game" "$Stage"
        ${If} $Old != ""
            Rename "$Old" "$INSTDIR\Game"
        ${EndIf}
        !insertmacro fail "Could not write the uninstaller. Please retry."
    ${EndIf}
    ${If} $Old != ""
        StrCpy $Root "$Old"
        !include "${CLEAN}"
    ${EndIf}
    ${If} $Detached == 0
        SetOutPath "$INSTDIR\Game"
        CreateShortcut "$SMPROGRAMS\Tomorrow.lnk" "$INSTDIR\Game\Tomorrow.exe"
        CreateShortcut "$DESKTOP\Tomorrow.lnk" "$INSTDIR\Game\Tomorrow.exe"
        WriteRegStr HKCU "${KEY}" "DisplayName" "Tomorrow"
        WriteRegStr HKCU "${KEY}" "DisplayIcon" "$INSTDIR\Game\Tomorrow.exe"
        WriteRegStr HKCU "${KEY}" "DisplayVersion" "${DISPLAY}"
        WriteRegStr HKCU "${KEY}" "InstallLocation" "$INSTDIR"
        WriteRegStr HKCU "${KEY}" "UninstallString" '$\"$INSTDIR\Uninstall.exe$\"'
        WriteRegDWORD HKCU "${KEY}" "EstimatedSize" ${KIB}
        WriteRegDWORD HKCU "${KEY}" "NoModify" 1
        WriteRegDWORD HKCU "${KEY}" "NoRepair" 1
    ${EndIf}
SectionEnd

Section "Uninstall"
    SetShellVarContext current
    SetRegView 64
    !insertmacro closeCheck
    ReadINIStr $0 "$INSTDIR\Game\Installed.txt" "Tomorrow" "Version"
    ${If} $0 == ""
        !insertmacro fail "No managed game folder found. No files were removed."
    ${EndIf}
    ReadRegStr $0 HKCU "${KEY}" "InstallLocation"
    ${If} $0 == $INSTDIR
        Delete "$DESKTOP\Tomorrow.lnk"
        Delete "$SMPROGRAMS\Tomorrow.lnk"
        DeleteRegKey HKCU "${KEY}"
    ${EndIf}
    StrCpy $Root "$INSTDIR\Game"
    !include "${CLEAN}"
    Delete "$INSTDIR\Uninstall.exe"
    RMDir "$INSTDIR"
SectionEnd
