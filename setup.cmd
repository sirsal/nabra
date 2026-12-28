@echo off
rem Builds NabraSetup.exe (one file, nothing to unzip) from Nabra.exe. Run build.cmd first. Usage: setup.cmd [Nabra.exe] [output folder]
cd /d "%~dp0src"
set N=%~1
if "%N%"=="" set N=..\Nabra.exe
set O=%~2
if "%O%"=="" set O=..
set F=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319
set C="%F%\csc.exe" -nologo -codepage:65001 -target:winexe -platform:x64 -optimize+ -highentropyva+ -win32icon:nabra.ico -win32manifest:setup.manifest -resource:..\site\img\logo.png,logo.png -resource:..\logo\word.png,word.png -lib:"%F%\WPF" -r:PresentationCore.dll -r:PresentationFramework.dll -r:WindowsBase.dll -r:System.Xaml.dll
%C% -out:"%O%\Uninstall.exe" Setup.cs || exit /b 1
%C% -out:"%O%\NabraSetup.exe" -resource:"%N%",Nabra.exe -resource:"%O%\Uninstall.exe",Uninstall.exe -resource:..\LICENSE.txt,LICENSE.txt -resource:..\THIRD-PARTY.txt,THIRD-PARTY.txt -resource:..\driver\USBip-0.9.8.1-x64.exe,USBip-0.9.8.1-x64.exe Setup.cs || exit /b 1
del "%O%\Uninstall.exe"
