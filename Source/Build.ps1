$ErrorActionPreference = 'Stop'
Push-Location -LiteralPath $PSScriptRoot
try {
    $fx = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
    $refs = @('/r:System.Drawing.dll','/r:System.Windows.Forms.dll','/r:System.Xaml.dll',
        "/r:$fx\WPF\PresentationCore.dll","/r:$fx\WPF\PresentationFramework.dll","/r:$fx\WPF\WindowsBase.dll")
    & "$fx\csc.exe" /nologo /platform:x64 /optimize+ @refs /define:ICON /out:BuildIcon.exe Art.cs Plumes.cs Liquid.cs Frankie.cs Seasons.cs Orbit.cs Sunlight.cs Flight.cs Gravity.cs Ships.cs Encounters.cs Hunter.cs Carrier.cs Sky.cs Slime.cs Reservoir.cs Collisions.cs BuildIcon.cs
    if ($LASTEXITCODE) {throw "Icon compilation failed"}
    & .\BuildIcon.exe
    if ($LASTEXITCODE) {throw "Icon creation failed"}
    & "$fx\csc.exe" /nologo /target:winexe /platform:x64 /optimize+ @refs '/out:..\Flying Eggs.scr' /win32icon:FlyingEggs.ico /win32manifest:App.manifest /resource:Preferences.xaml,Preferences.xaml /resource:Wings.bin,Wings.bin Art.cs Plumes.cs Liquid.cs Frankie.cs Seasons.cs Orbit.cs Sunlight.cs Flight.cs Gravity.cs Ships.cs Encounters.cs Hunter.cs Carrier.cs Sky.cs Slime.cs Reservoir.cs Collisions.cs Setup.cs App.cs
    if ($LASTEXITCODE) {throw "Screensaver compilation failed"}
    Get-FileHash -LiteralPath '..\Flying Eggs.scr'
} finally {
    Pop-Location
}
