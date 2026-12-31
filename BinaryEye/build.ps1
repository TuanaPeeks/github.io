param([switch]$WithClip,[switch]$WithRobot)
$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$media=@()
if($WithClip){$media+=@('/resource:clip.mp4,EyeClip')}
if($WithRobot){$media+=@('/resource:robot.mp4,RobotClip')}
$fx='C:\Windows\Microsoft.NET\Framework64\v4.0.30319'
$refs=@('/r:C:\Program Files (x86)\Windows Kits\10\UnionMetadata\10.0.26100.0\Windows.winmd',"/r:$fx\System.Runtime.WindowsRuntime.dll",'/r:C:\Program Files (x86)\Reference Assemblies\Microsoft\Framework\.NETFramework\v4.8\Facades\System.Runtime.dll','/r:C:\Program Files (x86)\Reference Assemblies\Microsoft\Framework\.NETFramework\v4.8\Facades\System.Runtime.InteropServices.WindowsRuntime.dll')
& "$fx\csc.exe" /nologo /unsafe @media /optimize+ /target:winexe /platform:x64 @refs /r:System.Web.Extensions.dll /win32icon:eye.ico /win32manifest:app.manifest /out:BinaryEye-V1.exe *.cs



if($LASTEXITCODE){throw "Build failed"}

