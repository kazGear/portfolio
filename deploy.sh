#!/bin/bash

set -e

cd "$(dirname "$0")"

COMPOSE_CMD="docker compose \
  --env-file .env.prod \
  -f compose.base.yaml \
  -f compose.prod.yaml"

echo "=== Pull latest main ==="
git pull origin main

echo "=== Carry over API settings ==="
for settings in appsettings.json appsettings.Production.json; do
    previous="backend/PrivateApi/$settings"
    current="backend/WebApi/$settings"
    if [[ -f "$previous" && ! -e "$current" ]]; then
        cp -p -- "$previous" "$current"
    fi
done

echo "=== Start DB ==="
$COMPOSE_CMD up -d db

echo "=== Generate sitemap ==="
$COMPOSE_CMD run --rm sitemap-generator sh -c "npm ci && npm run sitemap"

echo "=== Build images ==="
$COMPOSE_CMD build

echo "=== Retire old batch scheduler ==="
old_batch=$(docker ps -aq \
    --filter 'label=com.docker.compose.project=portfolio' \
    --filter 'label=com.docker.compose.service=batch-auto-battle')
if [ -n "$old_batch" ]; then
    while IFS= read -r container; do
        docker stop "$container"
        docker rm "$container"
    done <<< "$old_batch"
fi

echo "=== Deploy ==="
$COMPOSE_CMD up --no-build --detach

echo "=== Container status ==="

echo "=== Wait for containers to start ==="
sleep 10

$COMPOSE_CMD ps -a

echo "=== Check container status ==="

CONTAINERS=$($COMPOSE_CMD ps -aq)

ERROR=0

for CONTAINER in $CONTAINERS; do
    NAME=$(docker inspect -f '{{.Name}}' "$CONTAINER" | sed 's|^/||')

    if [[ "$NAME" == "portfolio-sitemap-generator-1" ]]; then
        echo "$NAME: skip (one-shot container)"
        continue
    fi

    STATUS=$(docker inspect -f '{{.State.Status}}' "$CONTAINER")

    echo "$NAME: $STATUS"

    if [ "$STATUS" != "running" ]; then
        echo "ERROR: $NAME is not running."
        ERROR=1
    fi
done

if [ "$ERROR" -ne 0 ]; then
    echo "=== Deploy failed: container error detected ==="
    exit 1
fi

echo "=== Check WebApi and remove retired API containers ==="
$COMPOSE_CMD exec -T nginx wget -q -O /dev/null http://web-api:5000/health
for service in public-api private-api; do
    old_containers=$(docker ps -aq \
        --filter "label=com.docker.compose.project=portfolio" \
        --filter "label=com.docker.compose.service=$service")
    if [ -n "$old_containers" ]; then
        while IFS= read -r container; do
            docker rm -f "$container"
        done <<< "$old_containers"
    fi
done

echo "=== All containers are running ==="
echo "=== Deploy completed ==="
