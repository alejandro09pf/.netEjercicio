# Script para agregar dotnet al PATH
$dotnetPath = "C:\Program Files\dotnet"
$currentPath = [Environment]::GetEnvironmentVariable("Path", "User")

if ($currentPath -notlike "*$dotnetPath*") {
    $newPath = $currentPath + ";" + $dotnetPath
    [Environment]::SetEnvironmentVariable("Path", $newPath, "User")
    Write-Host "✓ dotnet agregado al PATH correctamente" -ForegroundColor Green
    Write-Host "IMPORTANTE: Cierra y vuelve a abrir la terminal para que tome efecto" -ForegroundColor Yellow
} else {
    Write-Host "dotnet ya está en el PATH" -ForegroundColor Cyan
}

Write-Host "`nPATH actual:" -ForegroundColor Cyan
[Environment]::GetEnvironmentVariable("Path", "User")
