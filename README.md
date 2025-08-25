# Currency Converter API

---

## ⚙️ Setup Instructions

1. **Clone & Restore**
   ```bash
   git clone https://github.com/DeepikaMohan-19/Currency-Converter.git
   cd CurrencyConverter
   dotnet restore
   ```

2. **Configuration**
   - Base settings in `appsettings.json`
   - Environment overrides:
     - `appsettings.Development.json`
     - `appsettings.Test.json`
     - `appsettings.Production.json`
   - Secrets:
     ```bash
     cd src/Api
     dotnet user-secrets init
     dotnet user-secrets set "Jwt:Key" "<BASE64-SECRET-32B+>"
     ```

3. **Run Locally**
   ```bash
   dotnet run --project src/Api
   # Swagger: https://localhost:57531/swagger
   # Swagger: http://localhost:57532/swagger
   ```

4. **Testing**
   ```bash
   dotnet test tests/CurrencyConverter.UnitTests      /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura
   ```

5. **Docker (optional)**
   ```bash
   docker build -t currency-api .
   docker run -p 5000:8080 -e ASPNETCORE_ENVIRONMENT=Development      -e Jwt__Key="<BASE64-SECRET>" currency-api
   ```

---

## ✅ Assumptions Made

- Currency codes follow **ISO 4217** (`^[A-Z]{3}$`).
- Excluded currencies (policy): `TRY`, `PLN`, `THB`, `MXN`.
- Amount must be **greater than zero**.
- Pagination rules:
  - `page >= 1`
  - `1 <= pageSize <= 31`
- JWT uses **HS256** with a **base64-encoded 32+ byte key**.
- In Development → IMemoryCache + console logging.
- In Test/Prod → DynamoDB cache + stricter rate limiting.
- API versioning starts at **v1**.
- Dev-only token generator is available only in `Development` environment.

---

## 🚀 Possible Future Enhancements

- **Authentication**
  - Migrate to OIDC (Cognito / Auth0 / Entra ID) with RS256 + JWKS rotation.
  - API keys & quotas for B2B integrations.

- **Features**
  - Bulk conversions (array payload).
  - Currency symbol filters (`symbols=USD,AED`).
  - Fee/margin rules for partner pricing.
  - Idempotency keys for `POST /convert`.

- **Infrastructure**
  - Redis for distributed caching (instead of/in addition to DynamoDB).
  - Feature flags (via `Microsoft.FeatureManagement`) for gradual rollouts.
  - CI/CD pipelines with blue/green or canary deployments.
  - Terraform/IaC modules for multi-env (Dev/Test/Prod).
  - Observability dashboards (Prometheus/Grafana, OpenTelemetry tracing).
