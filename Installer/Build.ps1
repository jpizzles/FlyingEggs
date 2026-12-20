param([string]$WixBin,[switch]$Fixture,[string]$TestVersion)
$ErrorActionPreference='Stop'
Push-Location (Split-Path $PSScriptRoot -Parent)
try {
  if(!$WixBin){
    $WixBin='QA/wix314'
    if(!(Test-Path "$WixBin/candle.exe")){
      New-Item -ItemType Directory -Force -Path QA | Out-Null
      Invoke-WebRequest -UseBasicParsing -Uri 'https://github.com/wixtoolset/wix3/releases/download/wix3141rtm/wix314-binaries.zip' -OutFile QA/wix314.zip
      if((Get-FileHash QA/wix314.zip).Hash -ne '6AC824E1642D6F7277D0ED7EA09411A508F6116BA6FAE0AA5F2C7DAA2FF43D31'){throw 'Unexpected WiX archive'}
      Expand-Archive QA/wix314.zip $WixBin -Force
    }
  }
  $WixBin=(Resolve-Path $WixBin).Path
  $version=[version](Get-Item -LiteralPath 'Flying Eggs.scr').VersionInfo.FileVersion
  $version=$version.ToString(3)
  $name='Flying Eggs'
  $family='3EB4F502-C09A-497B-83F5-81C1A50B988B'
  $component='DFB307C4-7B9E-46FF-8588-A5F8B12909B6'
  $flags=@()
  $build='msi'
  if($Fixture){
    $name='Flying Eggs MSI Test'
    $family='AA518834-E1E0-419B-9918-163F175C8546'
    $component='6639905C-D8CB-40C1-A41E-75DAD26B167B'
    $flags=@('/define:FIXTURE')
    $build='msi-test'
    if($TestVersion){$version=([version]$TestVersion).ToString(3)}
  }
  $folder=New-Item -ItemType Directory -Force -Path "QA/$build"
  $fx=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
  $refs=@('/r:System.Drawing.dll','/r:System.Windows.Forms.dll','/r:System.Xaml.dll',
    "/r:$fx\WPF\PresentationCore.dll","/r:$fx\WPF\PresentationFramework.dll","/r:$fx\WPF\WindowsBase.dll")
  & "$fx/csc.exe" /nologo /optimize+ /platform:x64 /target:winexe @flags "/out:QA\$build\Selection.exe" Installer\Selection.cs
  if($LASTEXITCODE){throw 'Preference helper compilation failed'}
  & "$fx/csc.exe" /nologo /optimize+ /platform:x64 /target:winexe /win32icon:Source\FlyingEggs.ico /r:System.Windows.Forms.dll "/out:QA\$build\Settings.exe" Installer\Settings.cs
  if($LASTEXITCODE){throw 'Settings launcher compilation failed'}
  & "$fx/csc.exe" /nologo /optimize+ /platform:x64 @refs "/out:QA\$build\Artwork.exe" /main:FlyingEggs.Artwork Source\*.cs Installer\Artwork.cs
  if($LASTEXITCODE){throw 'Artwork compilation failed'}
  Set-Location $folder.FullName
  & .\Artwork.exe
  if($LASTEXITCODE){throw 'Artwork failed'}
  & "$WixBin\candle.exe" -nologo -arch x64 "-dName=$name" "-dVersion=$version" "-dFamily=$family" "-dComponent=$component" ..\..\Installer\FlyingEggs.wxs
  if($LASTEXITCODE){throw 'Package compilation failed'}
  $msi="FlyingEggs-$version-x64.msi"
  & "$WixBin\light.exe" -nologo -ext WixUIExtension -cultures:en-us -out $msi FlyingEggs.wixobj
  if($LASTEXITCODE){throw 'Package validation failed'}
  Get-FileHash $msi
} finally {Pop-Location}
