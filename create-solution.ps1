Param(
  [string]$SlnName = "CurrencyConverter"
)

dotnet new sln -n $SlnName
dotnet sln add src/Api/CurrencyConverter.Api.csproj
dotnet sln add src/Application/CurrencyConverter.Application.csproj
dotnet sln add src/Infrastructure/CurrencyConverter.Infrastructure.csproj
dotnet sln add src/Contracts/CurrencyConverter.Contracts.csproj
dotnet sln add tests/CurrencyConverter.UnitTests/CurrencyConverter.UnitTests.csproj
Write-Host "Solution created: $SlnName.sln"
