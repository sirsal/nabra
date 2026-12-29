# Packs the .ttf files here into ..\fonts.resources, which build.cmd puts inside Nabra.exe.
$w=New-Object System.Resources.ResourceWriter((Join-Path $PSScriptRoot '..\fonts.resources'))
Get-ChildItem $PSScriptRoot -Filter *.ttf|Sort-Object Name|ForEach-Object{$w.AddResource('fonts/'+$_.Name.ToLowerInvariant(),(New-Object IO.MemoryStream(,[IO.File]::ReadAllBytes($_.FullName))))}
$w.Close()
