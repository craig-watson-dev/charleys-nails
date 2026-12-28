#!/bin/bash
# Overwrites the published app's files while it runs, as a deploy does, and checks that it keeps
# answering. Usage: check-deploy.sh <publish folder>
#
# The database accepts connections but never answers, like a paused one, so pages answer with the
# waking page (503).

site="$1"
url=http://localhost:5400
log="$(mktemp)"

export ASPNETCORE_ENVIRONMENT=Production ASPNETCORE_URLS=$url AllowedHosts=localhost DemoMode=true
export SeedAccounts__Password='Check#Shared1' SeedAccounts__AdminPassword='Check#Owner1'
export ConnectionStrings__DefaultConnection='Server=127.0.0.1,14330;Database=None;User Id=none;Password=none;Connect Timeout=2'

status() { curl -s -m 15 -o /dev/null -w '%{http_code}' "$url$1"; }

fail() {
    echo "FAILED: $1"
    tail -n 40 "$log"
    kill -9 "$pid" 2>/dev/null
    exit 1
}

python3 -c 'import socket, time; s = socket.create_server(("127.0.0.1", 14330)); time.sleep(300)' &
database=$!
trap 'kill "$database"' EXIT

bash "$site/start.sh" > "$log" 2>&1 &
pid=$!

for _ in $(seq 60); do
    [ "$(status /healthz)" = 200 ] && break
    kill -0 "$pid" 2>/dev/null || fail "the app did not start."
    sleep 0.5
done

# Truncating the files is the worst case of what a deploy does to them.
for file in "$site"/*.dll; do
    : > "$file"
done

for path in /healthz:200 /:503 /Services:503 /css/site.min.css:200; do
    actual="$(status "${path%%:*}")"
    [ "$actual" = "${path##*:}" ] || fail "${path%%:*} answered $actual instead of ${path##*:} after the files were replaced."
done

kill -0 "$pid" 2>/dev/null || fail "the app stopped after the files were replaced."
kill "$pid"
echo "The app kept answering while its files were replaced."
