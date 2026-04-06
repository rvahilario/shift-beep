# shiftbeep — dev mode
# Roda os testes automaticamente a cada mudanca de arquivo.
# Usage: ./dev.ps1

$host.UI.RawUI.WindowTitle = "shiftbeep — dev"

Write-Host ""
Write-Host "  shiftbeep dev mode" -ForegroundColor Cyan
Write-Host "  Watching for changes... (Ctrl+C to stop)" -ForegroundColor DarkGray
Write-Host ""

dotnet watch test `
    --project tests/ShiftBeep.Tests/ShiftBeep.Tests.csproj `
    -- `
    --no-header `
    -v normal
