@echo off
setlocal
cd /d "%~dp0"
set "extra=/resource:stickers\02.gif,pose02.gif /resource:stickers\03.gif,pose03.gif /resource:stickers\04.gif,pose04.gif /resource:stickers\05.gif,pose05.gif /resource:stickers\06.gif,pose06.gif /resource:stickers\07.gif,pose07.gif /resource:stickers\08.gif,pose08.gif /resource:stickers\09.gif,pose09.gif /resource:stickers\10.gif,pose10.gif /resource:stickers\11.gif,pose11.gif"
set "gif=stickers\01.gif"
if exist mascot.gif set "gif=mascot.gif"
if not "%~1"=="" set "gif=%~f1"
if not "%gif%"=="stickers\01.gif" set "extra="
if not exist "%gif%" (
  echo Please put mascot.gif next to Start.cmd.
  pause
  exit /b 1
)
"%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe" /codepage:65001 /nologo /target:winexe /out:FemmeSoulePyonPyon.exe /resource:"%gif%",mascot.gif %extra% /r:System.Xml.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll PyonPyon.cs
if errorlevel 1 (
  pause
  exit /b 1
)
start "" FemmeSoulePyonPyon.exe
