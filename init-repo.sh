#!/usr/bin/env bash
set -euo pipefail

: "${GIT_AUTHOR_NAME:=Your Name}"
: "${GIT_AUTHOR_EMAIL:=you@example.com}"
: "${GIT_COMMITTER_NAME:=$GIT_AUTHOR_NAME}"
: "${GIT_COMMITTER_EMAIL:=$GIT_AUTHOR_EMAIL}"

if [ -d .git ]; then
  echo ".git already exists, skipping init."
  exit 0
fi

git init
git add .
git commit -m "chore: scaffold  Currency Converter (.NET 8, AWS Lambda, DynamoDB TTL, OTEL)"
git tag -a v0.1.0 -m "v0.1.0: initial scaffold"

# Add CI + SAM deploy refinement commit
git add .
git commit -m "ci: add GitHub Actions and SAM template"

# Tag first stable
git tag -a v1.0.0 -m "v1.0.0: first stable release"

echo
echo "Repo initialized. To set origin:"
echo "  git remote add origin <your-repo-url>"
echo "  git push -u origin main --tags"
