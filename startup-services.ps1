# Start MySQL if not running
$mysql = Get-Process mysqld -ErrorAction SilentlyContinue
if (-not $mysql) {
    $mysqld = "C:\Program Files\MySQL\MySQL Server 8.4\bin\mysqld.exe"
    $args = '--defaults-file=C:\ProgramData\MySQL\my.ini'
    Start-Process $mysqld -ArgumentList $args -WindowStyle Hidden
    Start-Sleep -Seconds 3
}
# Start API
$apiDir = "D:\MyFirstOfficialApp\src\API"
Start-Process "dotnet" -ArgumentList "run --no-build" -WorkingDirectory $apiDir -WindowStyle Hidden
