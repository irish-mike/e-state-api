#!/bin/sh
set -eu

cd "$(dirname "$0")/.."

if [ -f .env ]; then
    . ./.env
fi

docker compose --file compose.yaml up --detach --wait --wait-timeout 60 postgres
docker compose --file compose.yaml exec -T --env PGCLIENTENCODING=UTF8 postgres \
    psql --username e_state --dbname e_state_dev --set ON_ERROR_STOP=1 \
    --set michael_identity_id="${MICHAEL_IDENTITY_ID:-michael-grinnell}" --single-transaction --file - < scripts/dev-seed.sql

printf '%s\n' 'Local development data added. Existing seed rows were left unchanged.'
