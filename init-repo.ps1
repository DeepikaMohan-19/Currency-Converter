Param(
  [string]$AuthorName = "Your Name",
  [string]$AuthorEmail = "you@example.com"
)

if (Test-Path .git) {
  Write-Host ".git already exists, skipping init."
  exit 0
}

$env:GIT_AUTHOR_NAME = $AuthorName
$env:GIT_AUTHOR_EMAIL = $AuthorEmail
$env:GIT_COMMITTER_NAME = $AuthorName
$env:GIT_COMMITTER_EMAIL = $AuthorEmail

git init
git add .
git commit -m "chore: scaffold  Currency Converter (.NET 8, AWS Lambda, DynamoDB TTL, OTEL)"
git tag -a v0.1.0 -m "v0.1.0: initial scaffold"
git add .
git commit -m "ci: add GitHub Actions and SAM template"
git tag -a v1.0.0 -m "v1.0.0: first stable release"

Write-Host "`nRepo initialized. To set origin:"
Write-Host "  git remote add origin <your-repo-url>"
Write-Host "  git push -u origin main --tags"
