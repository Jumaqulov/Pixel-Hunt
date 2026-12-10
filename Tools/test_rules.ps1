# Run the same portable rules tests with the compiler and runtime shipped with Unity.
param([string]$EditorData, [switch]$Pace)
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot -Parent
if (!$EditorData) {
    $EditorData = $env:PIXELHUNT_EDITOR_DATA
}
if (!$EditorData) {
    $line=Get-Content (Join-Path $root 'Unity3D/ProjectSettings/ProjectVersion.txt') -First 1
    $version=($line -split ': ')[1]
    $EditorData=Join-Path $env:ProgramFiles "Unity/Hub/Editor/$version/Editor/Data"
    if (!(Test-Path $EditorData) -and (Test-Path "D:/Unity/Editors/$version/Editor/Data")) {
        $EditorData="D:/Unity/Editors/$version/Editor/Data"
    }
}
$runtime=Join-Path $EditorData 'NetCoreRuntime'
$dotnet=Join-Path $runtime 'dotnet.exe'
$csc=Join-Path $EditorData 'DotNetSdkRoslyn/csc.dll'
$shared=Get-ChildItem (Join-Path $runtime 'shared/Microsoft.NETCore.App') -Directory |
    Sort-Object { [version]$_.Name } -Descending | Select-Object -First 1
$test=Join-Path $root 'Tests/BerryTray'
[xml]$project=Get-Content (Join-Path $test 'BerryTray.csproj') -Raw
$work=Join-Path ([IO.Path]::GetTempPath()) ('PixelHunt-rules-'+[guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $work | Out-Null
$out=Join-Path $work 'Verify.dll'
$entry=if($Pace){Join-Path $root "Tests/Pace.cs"}else{Join-Path $test "Verify.cs"}
$response=Join-Path $work 'compile.rsp'
@('/nologo','/nostdlib+','/langversion:9.0','/target:exe',('/out:"'+$out+'"')) +
    @('System.Private.CoreLib','System.Runtime','System.Collections','System.Console' | ForEach-Object {
        '/r:"'+(Join-Path $shared.FullName ($_+'.dll'))+'"'
    }) + @('"'+$entry+'"') +
    @($project.Project.ItemGroup.Compile | ForEach-Object {
        '"'+(Resolve-Path (Join-Path $test $_.Include)).Path+'"'
    }) | Set-Content $response -Encoding UTF8
@{runtimeOptions=@{framework=@{name='Microsoft.NETCore.App';version=$shared.Name}}} |
    ConvertTo-Json -Depth 4 | Set-Content (Join-Path $work 'Verify.runtimeconfig.json') -Encoding ASCII
& $dotnet $csc "@$response"
if($LASTEXITCODE -ne 0){throw 'Rules test compilation failed'}
& $dotnet $out
if($LASTEXITCODE -ne 0){throw 'Rules test failed'}
