$ErrorActionPreference='Stop'
Push-Location -LiteralPath (Split-Path $PSScriptRoot -Parent)
try {
  if (!(Test-Path -LiteralPath 'Flying Eggs.scr')) {throw 'Run Source\Build.ps1 first.'}
  New-Item -Type Directory -Force -Path QA | Out-Null
  $fx=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
  $refs=@('/r:System.Drawing.dll','/r:System.Windows.Forms.dll','/r:System.Xaml.dll',
          "/r:$fx\WPF\PresentationCore.dll","/r:$fx\WPF\PresentationFramework.dll","/r:$fx\WPF\WindowsBase.dll",
          "/r:$fx\WPF\UIAutomationProvider.dll","/r:$fx\WPF\UIAutomationTypes.dll")
  & "$fx\csc.exe" /nologo /platform:x64 /optimize+ @refs /out:QA\Quality.exe /main:FlyingEggs.Quality /resource:Source\Preferences.xaml,Preferences.xaml /win32manifest:Source\App.manifest Source\*.cs Tests\Quality.cs
  if ($LASTEXITCODE) {throw 'Test build failed.'}
  Set-Location QA
  & .\Quality.exe
  if ($LASTEXITCODE) {throw 'Quality checks failed.'}
} finally {
  Pop-Location
}
