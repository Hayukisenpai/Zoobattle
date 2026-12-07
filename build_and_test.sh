#!/bin/bash
# Biên dịch toàn bộ solution và chạy bộ kiểm thử.
set -e
dotnet build ZooBattle.sln -c Release
dotnet run --project tests/ZooBattle.Tests -c Release
