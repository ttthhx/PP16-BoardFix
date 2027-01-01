param([string]$GameDir = "D:\Program Files (x86)\Steam\steamapps\common\Pummel Party")
$ErrorActionPreference = 'Stop'
$managed = "$GameDir\PummelParty_Data\Managed"
$core = "$GameDir\BepInEx\core"
$compiler = "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$refs = @("mscorlib", "netstandard", "System", "System.Core", "UnityEngine", "UnityEngine.CoreModule", "UnityEngine.PhysicsModule", "Assembly-CSharp") | ForEach-Object { "/r:$managed\$_.dll" }
$refs += @("/r:$core\0Harmony.dll", "/r:$core\BepInEx.dll")
New-Item -ItemType Directory -Force -Path "$PSScriptRoot\..\BepInEx\plugins" | Out-Null
& $compiler /noconfig /nostdlib /nologo /optimize+ /target:library "/out:$PSScriptRoot\..\BepInEx\plugins\PP16BoardFix.dll" $refs "$PSScriptRoot\BoardFix.cs"
if ($LASTEXITCODE -ne 0) { throw "Build failed" }


