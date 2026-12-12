#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
export ASPNETCORE_ENVIRONMENT=Development DOTNET_NOLOGO=1

make_token() {
  dotnet user-jwts create --name "$1" --audience booking-lab-local \
    --claim "lab_account=$1" --valid-for 10m --output token "${@:2}"
}
LAB_JWT_ALICE="$(make_token alice --scope bookings.read)"
LAB_JWT_BOB="$(make_token bob --scope bookings.read)"
LAB_JWT_UNSCOPED="$(make_token alice)"
LAB_JWT_WRONG_AUDIENCE="$(dotnet user-jwts create --name alice --audience another-local-api --claim lab_account=alice --scope bookings.read --valid-for 10m --output token)"
LAB_JWT_EXPIRED="$(dotnet user-jwts create --name alice --audience booking-lab-local --claim lab_account=alice --scope bookings.read --valid-for 1s --output token)"
export LAB_JWT_ALICE LAB_JWT_BOB LAB_JWT_UNSCOPED LAB_JWT_WRONG_AUDIENCE LAB_JWT_EXPIRED
# Give the one-second token time to expire even when the build is already warm.
sleep 2
dotnet build JwtBookingApi.csproj -c Release
log="$(mktemp)"
dotnet bin/Release/net10.0/JwtBookingApi.dll > "$log" 2>&1 &
pid=$!
cleanup() { kill "$pid" 2>/dev/null || true; rm -f "$log"; }
trap cleanup EXIT
if ! python3 smoke.py; then
  cat "$log"
  exit 1
fi
