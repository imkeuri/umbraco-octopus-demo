#!/bin/bash
# Starts (or replaces) the Umbraco container for one environment.
# Octopus runs this as the post-deploy script; it can also be run by hand:
#   run-site.sh <env> <release> <port> <app-dir> <admin-email> <admin-password>
set -euo pipefail

if command -v get_octopusvariable >/dev/null 2>&1; then
  ENV_NAME=$(get_octopusvariable "Octopus.Environment.Name")
  RELEASE=$(get_octopusvariable "Octopus.Release.Number")
  PORT=$(get_octopusvariable "Site.Port")
  APP_DIR=$(get_octopusvariable "Octopus.Action.Package.InstallationDirectoryPath")
  ADMIN_EMAIL=$(get_octopusvariable "Umbraco.AdminEmail")
  ADMIN_PASSWORD=$(get_octopusvariable "Umbraco.AdminPassword")
else
  ENV_NAME=$1; RELEASE=$2; PORT=$3; APP_DIR=$4; ADMIN_EMAIL=$5; ADMIN_PASSWORD=$6
fi

NAME="umbraco-$(echo "$ENV_NAME" | tr '[:upper:]' '[:lower:]')"
echo "Deploying release $RELEASE to $ENV_NAME as container $NAME on port $PORT"

docker rm -f "$NAME" >/dev/null 2>&1 || true
docker run -d --name "$NAME" --restart unless-stopped \
  -p "127.0.0.1:${PORT}:8080" \
  -v "$APP_DIR":/app \
  -v "${NAME}-data":/data \
  -v "${NAME}-media":/app/wwwroot/media \
  -v "${NAME}-keys":/root/.aspnet/DataProtection-Keys \
  -w /app \
  -e ConnectionStrings__umbracoDbDSN="Data Source=/data/Umbraco.sqlite.db;Foreign Keys=True;Pooling=True" \
  -e ConnectionStrings__umbracoDbDSN_ProviderName="Microsoft.Data.Sqlite" \
  -e Umbraco__CMS__Unattended__InstallUnattended=true \
  -e Umbraco__CMS__Unattended__UnattendedUserName="Admin" \
  -e Umbraco__CMS__Unattended__UnattendedUserEmail="$ADMIN_EMAIL" \
  -e Umbraco__CMS__Unattended__UnattendedUserPassword="$ADMIN_PASSWORD" \
  -e Deploy__Environment="$ENV_NAME" \
  -e Deploy__Release="$RELEASE" \
  mcr.microsoft.com/dotnet/aspnet:10.0 dotnet UmbracoDemo.dll >/dev/null

# Wait until the site answers
for i in $(seq 1 60); do
  if curl -fsS "http://127.0.0.1:${PORT}/deploy-info" >/dev/null 2>&1; then
    echo "Site is up: http://localhost:${PORT}"
    curl -fsS "http://127.0.0.1:${PORT}/deploy-info"; echo
    exit 0
  fi
  sleep 3
done
echo "Site did not start in time. Last log lines:"
docker logs --tail 40 "$NAME"
exit 1
