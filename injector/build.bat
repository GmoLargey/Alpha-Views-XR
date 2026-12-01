@echo off
rem Builds AlphaViewsXRInjector.exe here, with the .NET Framework compiler that comes with Windows.
rem SPDX-License-Identifier: GPL-3.0-only - Copyright (C) 2026 GmoLargey
setlocal
cd /d "%~dp0"
set CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe
if not exist "%CSC%" set CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe
if not exist injector.ico powershell -NoProfile -ExecutionPolicy Bypass -File make_icon.ps1
"%CSC%" /nologo /optimize+ /target:winexe /platform:anycpu /win32icon:injector.ico /out:AlphaViewsXRInjector.exe ^
  /r:System.Web.Extensions.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll ^
  /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll ^
  AlphaViewsXRInjector.cs
exit /b %ERRORLEVEL%
