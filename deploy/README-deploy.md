# Deploy with AWS SAM

```bash
sam build --use-container
sam deploy --stack-name currency-converter-api-dev   --capabilities CAPABILITY_IAM   --parameter-overrides Environment=dev
```
