$ErrorActionPreference = 'Stop'

$repo = Split-Path -Parent $PSScriptRoot
Set-Location $repo

# Carga opcional de conexión y credenciales SMTP locales. El archivo está ignorado por
# Git para que nunca se publique una contraseña.
$smtpFile = Join-Path $repo '.env.local'
if (Test-Path $smtpFile) {
    Get-Content $smtpFile | ForEach-Object {
        $line = $_.Trim()
        if ($line -and -not $line.StartsWith('#') -and $line.Contains('=')) {
            $parts = $line.Split('=', 2)
            if ($parts[0].Trim() -eq 'ANIROK_DB_CONNECTION' -and
                -not [string]::IsNullOrWhiteSpace($env:ANIROK_DB_CONNECTION)) { return }
            [Environment]::SetEnvironmentVariable($parts[0].Trim(), $parts[1].Trim().Trim('"'), 'Process')
        }
    }
    Write-Host 'Configuración local cargada.' -ForegroundColor Green
}

Write-Host '== Anirok: iniciando base y entorno ==' -ForegroundColor Cyan

if (-not (Get-Command docker -ErrorAction SilentlyContinue)) {
    throw 'Docker no está instalado o no está disponible en PATH.'
}

docker info *> $null
if ($LASTEXITCODE -ne 0) {
    throw 'Docker Desktop no está iniciado. Abrilo y ejecutá nuevamente este script.'
}

docker compose up -d sqlserver
if ($LASTEXITCODE -ne 0) {
    throw 'No se pudo iniciar Docker Compose.'
}

$deadline = (Get-Date).AddMinutes(2)
do {
    $status = docker inspect --format '{{.State.Health.Status}}' anirok-sqlserver 2>$null
    if ($status -eq 'healthy') { break }
    if ((Get-Date) -gt $deadline) {
        docker compose ps
        throw 'SQL Server no llegó al estado healthy dentro del tiempo esperado.'
    }
    Start-Sleep -Seconds 3
} while ($true)

# db-init es un servicio de una sola ejecución. Se fuerza su recreación para
# que las migraciones nuevas también se apliquen cuando la base ya existe.
docker compose up --force-recreate --abort-on-container-exit db-init
if ($LASTEXITCODE -ne 0) {
    throw 'No se pudieron aplicar las migraciones de la base.'
}

# Verificación explícita de una migración crítica. Evita abrir Visual Studio si
# la base quedó desactualizada y luego la aplicación falla con "Invalid column".
$dbPassword = $env:MSSQL_SA_PASSWORD
if ([string]::IsNullOrWhiteSpace($dbPassword)) { $dbPassword = 'Anirok_dev_2026!' }
$columna = docker exec anirok-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P $dbPassword -C -d anirok2 -h -1 -W -Q "SET NOCOUNT ON; SELECT CASE WHEN COL_LENGTH(N'dbo.producto', N'esta_activo') IS NULL THEN 0 ELSE 1 END" 2>$null
if ($LASTEXITCODE -ne 0 -or ($columna -join '').Trim() -ne '1') {
    throw 'La base no tiene la migración de baja lógica aplicada (producto.esta_activo).'
}
Write-Host 'Migraciones verificadas (incluida baja lógica de productos).' -ForegroundColor Green

Write-Host 'SQL Server está listo en localhost:1433.' -ForegroundColor Green
docker compose ps

# Respeta una conexión personalizada. El valor predeterminado es para Docker local.
if ([string]::IsNullOrWhiteSpace($env:ANIROK_DB_CONNECTION) -or
    $env:ANIROK_DB_CONNECTION -notmatch '(?i)(Database|Initial Catalog)=anirok2' -or
    $env:ANIROK_DB_CONNECTION -notmatch '(?i)(User Id|UID)=sa' -or
    $env:ANIROK_DB_CONNECTION -notmatch '(?i)Password=Anirok_dev_2026!') {
    $env:ANIROK_DB_CONNECTION = 'Server=localhost,1433;Database=anirok2;User Id=sa;Password=Anirok_dev_2026!;TrustServerCertificate=True'
}

$solution = Join-Path $repo 'Anirok\EjemploABM.sln'
$devenv = 'C:\Program Files\Microsoft Visual Studio\2022\Community\Common7\IDE\devenv.exe'
if (-not (Test-Path $devenv)) {
    throw "No se encontró Visual Studio Community 2022 en: $devenv"
}

Write-Host 'Abriendo Visual Studio...' -ForegroundColor Cyan
Start-Process -FilePath $devenv -ArgumentList "`"$solution`""
Write-Host ''
Write-Host 'En Visual Studio: seleccioná AnirokWeb/IIS Express y presioná Ctrl+F5 para la Web.' -ForegroundColor Yellow
Write-Host 'Para Desktop: seleccioná EjemploABM como proyecto de inicio y presioná F5.' -ForegroundColor Yellow
Write-Host 'Web: http://localhost:64726/' -ForegroundColor Yellow
