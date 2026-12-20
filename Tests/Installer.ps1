# This uses separate Windows Installer product codes, an isolated directory,
# a temporary shortcut, and a test selection key instead of the real desktop.
$ErrorActionPreference='Stop'
Push-Location (Split-Path $PSScriptRoot -Parent)
try {
  $version=([version](Get-Item 'Flying Eggs.scr').VersionInfo.FileVersion).ToString(3)
  $folder=Join-Path $env:LOCALAPPDATA 'Hatch IQ Flying Eggs MSI Test'
  $key='HKCU:\Software\Hatch IQ\Flying Eggs MSI Test\Desktop'
  $link=Join-Path ([Environment]::GetFolderPath('Programs')) 'Flying Eggs MSI Test Settings.lnk'
  $target=Join-Path $folder 'Flying Eggs.scr'
  $live=(Get-ItemProperty 'HKCU:\Control Panel\Desktop').'SCRNSAVE.EXE'
  if((Test-Path $folder) -or (Test-Path $link)){throw 'Remove the existing Flying Eggs MSI Test first.'}
  function Invoke-TestPackage($mode,$build,$step,$code=0) {
    $msi=(Resolve-Path "QA/msi-test/FlyingEggs-$build-x64.msi").Path
    $log=Join-Path $PWD "QA/msi-test/$step.log"
    $p=Start-Process -WindowStyle Hidden -FilePath msiexec.exe -ArgumentList "$mode ""$msi"" /qn /norestart /L*v ""$log""" -PassThru -Wait
    if($p.ExitCode -ne $code){throw "$step failed. See $log"}
    if((Get-ItemProperty 'HKCU:\Control Panel\Desktop').'SCRNSAVE.EXE' -ne $live){throw 'Live selection changed'}
    Write-Output "$step passed"
  }
  function Assert-TestState($present,$selection,$enabled) {
    if((Test-Path $target) -ne $present -or (Test-Path $link) -ne $present){throw 'Unexpected files'}
    if((Get-ItemPropertyValue $key 'SCRNSAVE.EXE') -ne $selection -or (Get-ItemPropertyValue $key 'ScreenSaveActive') -ne $enabled){throw 'Unexpected selection'}
  }
  & .\Installer\Build.ps1 -Fixture -TestVersion 1.0.0
  & .\Installer\Build.ps1 -Fixture
  New-Item -Path $key -Force | Out-Null
  Set-ItemProperty $key 'SCRNSAVE.EXE' 'original.scr'
  Set-ItemProperty $key ScreenSaveActive '0'
  Set-ItemProperty $key FailAfterChange ''
  Invoke-TestPackage /i 1.0.0 fresh
  Invoke-TestPackage /i $version upgrade
  Invoke-TestPackage /fa $version repair
  Assert-TestState $true $target '1'
  Set-ItemProperty $key 'SCRNSAVE.EXE' 'later.scr'
  Invoke-TestPackage /x $version keepNewChoice
  Assert-TestState $false 'later.scr' '1'
  Set-ItemProperty $key 'SCRNSAVE.EXE' 'original.scr'
  Set-ItemProperty $key ScreenSaveActive '0'
  Set-ItemProperty $key FailAfterChange 'select'
  Invoke-TestPackage /i $version faultInstall 1603
  Assert-TestState $false 'original.scr' '0'
  Set-ItemProperty $key FailAfterChange 'restore'
  Invoke-TestPackage /i $version retryInstall
  Invoke-TestPackage /x $version faultRemove 1603
  Assert-TestState $true $target '1'
  Remove-ItemProperty -LiteralPath $key -Name FailAfterChange
  Invoke-TestPackage /i $version restoreRegistration
  Invoke-TestPackage /x $version retryRemove
  Assert-TestState $false 'original.scr' '0'
} finally {
  Pop-Location
}
