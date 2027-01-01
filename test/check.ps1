param([string]$GameDir = "D:\Program Files (x86)\Steam\steamapps\common\Pummel Party")
. "$PSScriptRoot\..\src\build.ps1" -GameDir $GameDir
$plugins = "$PSScriptRoot\..\BepInEx\plugins"
& $compiler /noconfig /nostdlib /nologo /optimize+ /target:exe "/out:$PSScriptRoot\Check.exe" $refs "/r:$plugins\PP16BoardFix.dll" "$PSScriptRoot\Check.cs"
if ($LASTEXITCODE -ne 0) { throw "Test build failed" }
& python "$PSScriptRoot\mono_check.py" $GameDir
if ($LASTEXITCODE -ne 0) { throw "Test failed" }

