#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
dotnet build LinkShortener.csproj -c Release --nologo
python3 verify.py bin/Release/net10.0/LinkShortener.dll
