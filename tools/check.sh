#!/usr/bin/env bash
set -euo pipefail
: "${GODOT:?defina GODOT com o caminho do Godot .NET 4.8}"
dotnet format Rescaldo.sln --verify-no-changes
dotnet build Rescaldo.sln -warnaserror
dotnet test tests/Core.Tests --no-build
"$GODOT" --headless --path game --import
"$GODOT" --headless --path game -- --scenario=all