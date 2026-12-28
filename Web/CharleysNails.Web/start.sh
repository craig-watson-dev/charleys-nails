#!/bin/bash
# The startup command on Azure (set in azure-pipelines.yml).
#
# A deploy overwrites the site's files while the old version is still running. .NET reads its
# code straight from those files, so the old version then failed every page, or crashed. This
# runs the app from its own copy of the code, which a deploy does not touch. The site folder
# stays the content root, so wwwroot, uploaded images and appsettings are still used from there.

site="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
cd "$site" || exit 1

app="$(mktemp -d)"
if ! find . -mindepth 1 -maxdepth 1 ! -name wwwroot -exec cp -r -t "$app" {} +; then
    echo "start.sh: could not copy the app, so it runs from $site." >&2
    app="$site"
fi

exec dotnet "$app/CharleysNails.Web.dll"
