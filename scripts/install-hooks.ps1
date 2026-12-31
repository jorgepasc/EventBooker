#!/usr/bin/env pwsh
# Points git at the versioned hooks in .githooks. Run once per clone.
$ErrorActionPreference = 'Stop'

Push-Location $PSScriptRoot/..
try {
    git config core.hooksPath .githooks
    Write-Host 'Git hooks installed: core.hooksPath = .githooks'
}
finally {
    Pop-Location
}
