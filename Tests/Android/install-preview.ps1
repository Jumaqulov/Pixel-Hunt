#requires -Version 7.0
# Windows, JDK 17 and Android SDK 36. Use a fresh, dedicated test emulator.
[CmdletBinding(PositionalBinding=$false)]
param(
    [ValidatePattern('\A(?-i:emulator)-[0-9]+\z')][string]$Serial,
    [switch]$BuildOnly
)
$ErrorActionPreference = 'Stop'
if (!$BuildOnly -and !$Serial) { throw 'Specify -Serial emulator-N or use -BuildOnly.' }

function Invoke-PreviewTool([string]$File, [string[]]$Arguments) {
    & $File @Arguments
    if ($LASTEXITCODE -ne 0) { throw "$File exited with code $LASTEXITCODE." }
}

$sdk = $env:ANDROID_HOME ?? $env:ANDROID_SDK_ROOT
if (!$sdk -or !$env:JAVA_HOME) { throw 'Set ANDROID_HOME and JAVA_HOME for the Android SDK and JDK 17.' }
$tools = Join-Path $sdk 'build-tools/36.0.0'
$platform = Join-Path $sdk 'platforms/android-36/android.jar'
$java = Join-Path $env:JAVA_HOME 'bin/java.exe'
$javac = Join-Path $env:JAVA_HOME 'bin/javac.exe'
$keytool = Join-Path $env:JAVA_HOME 'bin/keytool.exe'
$signer = Join-Path $tools 'lib/apksigner.jar'
if ((Invoke-PreviewTool $javac @('-version')) -notmatch '^javac 17(?:\.|\s|$)') { throw 'JDK 17 required.' }

$work = Join-Path ([IO.Path]::GetTempPath()) ('PixelHunt-preview-' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $work | Out-Null
$apk = Join-Path $work 'preview.apk'
Push-Location -LiteralPath $work
try {
    Invoke-PreviewTool $javac @('--release','17','-classpath',$platform,'-d','.',"$PSScriptRoot/Preview.java")
    $classes = (Get-ChildItem -LiteralPath 'test/pixelhunt/preview' -Filter '*.class').FullName
    Invoke-PreviewTool $java (@('-cp',"$tools/lib/d8.jar",'com.android.tools.r8.D8','--min-api','28',
        '--lib',$platform,'--output','.') + $classes)
    Invoke-PreviewTool "$tools/aapt.exe" @('package','-M',"$PSScriptRoot/AndroidManifest.xml",
        '-I',$platform,'-F','raw.apk')
    Invoke-PreviewTool "$tools/aapt.exe" @('add','raw.apk','classes.dex')
    Invoke-PreviewTool "$tools/zipalign.exe" @('4','raw.apk','aligned.apk')

    # One signing key per build, kept out of the project and the user's debug keystore.
    $key = Join-Path $work 'preview.p12'
    $secret = 'PIXELHUNT_QA_' + [guid]::NewGuid().ToString('N')
    try {
        Set-Item -LiteralPath "Env:$secret" -Value ([guid]::NewGuid().ToString('N'))
        Invoke-PreviewTool $keytool @('-genkeypair','-keystore',$key,'-storetype','PKCS12',
            '-storepass:env',$secret,'-alias','preview','-keyalg','RSA','-keysize','2048',
            '-validity','1','-dname','CN=PixelHunt temporary QA','-noprompt')
        Invoke-PreviewTool $java @('-jar',$signer,'sign','--ks',$key,'--ks-pass',"env:$secret",
            '--v4-signing-enabled','false','--out',$apk,'aligned.apk')
    } finally {
        Remove-Item -LiteralPath "Env:$secret" -ErrorAction SilentlyContinue
        if (Test-Path -LiteralPath $key) { Remove-Item -LiteralPath $key }
    }
    Invoke-PreviewTool $java @('-jar',$signer,'verify','--verbose',$apk)
} finally {
    Pop-Location
}
"Verified $apk"
if ($BuildOnly) { return }

$adb = Join-Path $sdk 'platform-tools/adb.exe'
function Invoke-PreviewDevice {
    Invoke-PreviewTool $adb (@('-s',$Serial) + $args)
}
if (((Invoke-PreviewDevice shell getprop ro.kernel.qemu) -ne '1' -and
     (Invoke-PreviewDevice shell getprop ro.boot.qemu) -ne '1') -or
    (Invoke-PreviewDevice shell getprop sys.boot_completed) -ne '1' -or
    (Invoke-PreviewDevice shell am get-current-user) -ne '0') {
    throw 'Expected a booted test emulator with the primary user active.'
}
if (Invoke-PreviewDevice shell pm list packages --user 0 test.pixelhunt.preview) {
    throw 'Preview is already installed. Use a fresh QA emulator. No app data was changed.'
}
Invoke-PreviewDevice install --no-incremental -t --user 0 $apk
Invoke-PreviewDevice reverse --no-rebind tcp:8592 tcp:8592
Invoke-PreviewDevice shell am start --user 0 -n test.pixelhunt.preview/.Preview
