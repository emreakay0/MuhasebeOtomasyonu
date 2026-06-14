Get-ChildItem -Path $PSScriptRoot -Recurse -Directory -Include bin,obj |
    Remove-Item -Recurse -Force -ErrorAction SilentlyContinue

dotnet clean (Join-Path $PSScriptRoot "FinansYonetim.sln")
dotnet build (Join-Path $PSScriptRoot "FinansYonetim.sln")

Write-Host "Temiz derleme tamamlandi." -ForegroundColor Green
