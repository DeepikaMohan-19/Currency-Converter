#!/usr/bin/env bash
set -euo pipefail
name="${1:-CurrencyConverter}"
dotnet new sln -n "$name"
dotnet sln add src/Api/CurrencyConverter.Api.csproj
dotnet sln add src/Application/CurrencyConverter.Application.csproj
dotnet sln add src/Infrastructure/CurrencyConverter.Infrastructure.csproj
dotnet sln add src/Contracts/CurrencyConverter.Contracts.csproj
dotnet sln add tests/CurrencyConverter.UnitTests/CurrencyConverter.UnitTests.csproj
echo "Solution created: $name.sln"
