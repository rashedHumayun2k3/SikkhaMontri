# Local setup for SikkhaMontri (replaces docker-compose for now: SQL Server + local disk + in-memory cache).
# Safe to run again: it never overwrites an existing secrets file.
#   powershell -ExecutionPolicy Bypass -File infra/setup-local.ps1
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot

function New-Secret([int]$bytes = 32) {
    $b = New-Object byte[] $bytes
    $rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
    $rng.GetBytes($b); $rng.Dispose()
    return [Convert]::ToBase64String($b).TrimEnd('=').Replace('+', '-').Replace('/', '_')
}

$serviceKey = New-Secret
$apiSecrets = Join-Path $root 'services/api/src/Api/appsettings.Development.secrets.json'
$filesSecrets = Join-Path $root 'services/files/src/Files/appsettings.Development.secrets.json'

if (Test-Path $filesSecrets) {
    # Reuse the File Service's key so both sides match.
    $serviceKey = (Get-Content $filesSecrets -Raw | ConvertFrom-Json).InternalApi.ServiceKey
}

if (-not (Test-Path $apiSecrets)) {
    @{ Otp = @{ Pepper = (New-Secret 48) }; FileService = @{ ServiceKey = $serviceKey } } |
        ConvertTo-Json -Depth 5 | Set-Content -Encoding UTF8 $apiSecrets
    Write-Host "created $apiSecrets"
} else { Write-Host "kept    $apiSecrets" }

if (-not (Test-Path $filesSecrets)) {
    @{ InternalApi = @{ ServiceKey = $serviceKey }; Storage = @{ SigningKey = (New-Secret 48) } } |
        ConvertTo-Json -Depth 5 | Set-Content -Encoding UTF8 $filesSecrets
    Write-Host "created $filesSecrets"
} else { Write-Host "kept    $filesSecrets" }

# SQL Server check. Both databases are created by the services' migrations on first start.
try {
    $conn = New-Object System.Data.SqlClient.SqlConnection 'Server=localhost;Database=master;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True;Connect Timeout=5'
    $conn.Open(); $conn.Close()
    Write-Host 'SQL Server on localhost: OK (databases SikkhaMontri and SikkhaMontriFiles are created on first start)'
} catch {
    Write-Warning "Cannot reach SQL Server on localhost: $($_.Exception.Message)"
}
