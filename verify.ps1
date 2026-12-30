#!/usr/bin/env pwsh
param([switch]$Fast)

function Step([string]$name, [scriptblock]$command) {
    Write-Host "== $name"
    & $command
    if ($LASTEXITCODE -ne 0) {
        Write-Host "FAILED: $name (exit code $LASTEXITCODE)"
        exit 1
    }
}

function Test-Project([string]$name) {
    # A test project without source files is skipped; once it has any, running zero tests is a failure.
    $sources = Get-ChildItem "tests/$name" -Recurse -Filter *.cs |
        Where-Object FullName -NotMatch '[\\/](bin|obj)[\\/]'
    if (-not $sources) {
        Write-Host "SKIPPED: $name (no tests yet)"
        return
    }
    Step $name { dotnet test --project "tests/$name" --no-build }
}

Push-Location $PSScriptRoot
try {
    Step 'Build' { dotnet build ReservaPlazas.slnx --nologo }
    Step 'Format' { dotnet format ReservaPlazas.slnx --verify-no-changes --no-restore }

    Test-Project 'Events.UnitTests'
    Test-Project 'Reservations.UnitTests'
    Test-Project 'ReservaPlazas.ArchitectureTests'

    if (-not $Fast) {
        Test-Project 'ReservaPlazas.IntegrationTests'
    }

    Write-Host 'VERIFY OK'
}
finally {
    Pop-Location
}
