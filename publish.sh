#!/bin/bash
# Đóng gói game thành thư mục chạy được trên máy khác (cần cài .NET 8 Runtime).
# Chạy game: dotnet publish/ZooBattle.dll
set -e
dotnet publish src/ZooBattle.ConsoleUI -c Release -o publish
echo "Xong! Chạy bằng: dotnet publish/ZooBattle.dll"
