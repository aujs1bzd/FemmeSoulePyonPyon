@echo off
setlocal
cd /d "%~dp0"
set "gif=stickers\01.gif"
if exist mascot.gif set "gif=mascot.gif"
if not "%~1"=="" set "gif=%~f1"
if not exist "%gif%" (
  echo Please put mascot.gif next to Start.cmd.
  pause
  exit /b 1
)
"%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe" /codepage:65001 /nologo /target:winexe /out:FemmeSoulePyonPyon.exe /resource:"%gif%",mascot.gif /r:System.Xml.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll PyonPyon.cs
if errorlevel 1 (
  pause
  exit /b 1
)
start "" FemmeSoulePyonPyon.exe
