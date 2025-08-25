# Contributing

## Dev quickstart
- .NET 8 SDK
- (Optional) AWS SAM CLI for deploy

```bash
dotnet build
cd src/Api
dotnet run
```

## Tests
```bash
dotnet test --collect:"XPlat Code Coverage"
```

## Conventional commits
Use [Conventional Commits](https://www.conventionalcommits.org/) for messages.

## Branching
- `main`: release-ready
- `dev`: ongoing work
