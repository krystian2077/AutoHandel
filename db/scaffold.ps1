# AutoHandel – db/scaffold.ps1
# Database-first: regenerates entity classes and AutoHandelDbContext from the database in AUTOHANDEL_DB.
# Run from the repository root after every schema change (new db/1xx_*.sql script):  ./db/scaffold.ps1
# Generated files are overwritten (--force). Hand-written code lives only in partial files:
#   src/AutoHandel.Domain/Entities/*.Behavior.cs and Persistence/AutoHandelDbContext.Partial.cs.
$ErrorActionPreference = 'Stop'
Set-Location (Split-Path $PSScriptRoot -Parent)

if (-not $env:AUTOHANDEL_DB) {
    throw 'Environment variable AUTOHANDEL_DB is not set.'
}

dotnet tool restore
dotnet ef dbcontext scaffold $env:AUTOHANDEL_DB Microsoft.EntityFrameworkCore.SqlServer `
  --project src/AutoHandel.Infrastructure --startup-project src/AutoHandel.Infrastructure `
  --output-dir ../AutoHandel.Domain/Entities --namespace AutoHandel.Domain.Entities `
  --context-dir Persistence --context AutoHandelDbContext `
  --context-namespace AutoHandel.Infrastructure.Persistence --no-onconfiguring --force
if ($LASTEXITCODE -ne 0) { throw "Scaffold failed (exit code $LASTEXITCODE)." }
