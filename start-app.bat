@echo off
echo Starting MySQL...
tasklist /FI "IMAGENAME eq mysqld.exe" 2>NUL | find /I /N "mysqld.exe">NUL
if "%ERRORLEVEL%"=="0" (
    echo MySQL already running.
) else (
    start /B "" "C:\Program Files\MySQL\MySQL Server 8.4\bin\mysqld.exe" --defaults-file="C:\ProgramData\MySQL\my.ini" --console
    timeout /t 3 /nobreak >NUL
    echo MySQL started.
)

echo Starting API...
cd /d "D:\MyFirstOfficialApp\src\API"
start /B dotnet run --no-build
timeout /t 2 /nobreak >NUL

echo Done! Starting Desktop app...
cd /d "D:\MyFirstOfficialApp\src\Desktop"
dotnet run --no-build
