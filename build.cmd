@echo off
cd /d "%~dp0src"
set O=%~1
if "%O%"=="" set O=..\Nabra.exe
for %%I in ("%O%") do set A=%%~nI
set F=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319
"%F%\csc.exe" -nologo -codepage:65001 -target:winexe -platform:x64 -optimize+ -nowarn:0649,0169,0414,0618 -out:"%O%" -highentropyva+ -win32icon:nabra.ico -resource:ui.xaml,ui.xaml -resource:voice.bin,voice.bin -resource:lang.txt,lang.txt -resource:fonts.resources,"%A%.g.resources" -lib:"%F%\WPF" -r:System.IO.Compression.dll -r:PresentationCore.dll -r:PresentationFramework.dll -r:WindowsBase.dll -r:System.Xaml.dll -r:System.Web.Extensions.dll -r:UIAutomationTypes.dll -r:System.Drawing.dll -r:System.Windows.Forms.dll Interop.cs Usb.cs Voices.cs Dsp.cs Side.cs SideTests.cs VoiceAi.cs Engine.cs SelfTest.cs Hub.cs Keys.cs Settings.cs Split.cs SplitTest.cs Lang.cs Theme.cs Views.cs UI.cs Pages.cs SidePage.cs Marks.cs Update.cs UiTests.cs
