@echo off
REM Dong goi game thanh thu muc chay duoc tren may khac (can cai .NET 8 Runtime)
dotnet publish src\ZooBattle.ConsoleUI -c Release -o publish
if errorlevel 1 exit /b 1
echo Xong! Chay bang: dotnet publish\ZooBattle.dll
