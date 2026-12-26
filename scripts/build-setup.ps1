$ErrorActionPreference = "Stop"

Write-Host "1/2 Publishing self-contained Privacy Manager (win-x64)..."
dotnet publish .\PrivacyManager.csproj `
  -c Release `
  -r win-x64 `
  --self-contained true `
  -p:PublishSingleFile=true `
  -p:IncludeNativeLibrariesForSelfExtract=true `
  -o .\publish\win-x64

$iscc = "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe"
if (-not (Test-Path $iscc)) {
  $cmd = Get-Command ISCC.exe -ErrorAction SilentlyContinue
  if ($cmd) {
    $iscc = $cmd.Source
  } else {
    throw "Inno Setup 6 compiler not found at $iscc. Install Inno Setup 6 or run the GitHub Actions workflow (.github/workflows/build-windows-setup.yml) to build in the cloud."
  }
}

Write-Host "2/2 Building Setup.exe via Inno Setup..."
& $iscc ".\installer\PrivacyManager.iss"

Write-Host "Done. Output written to .\dist-installer\Setup.exe"
