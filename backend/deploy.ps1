# $secretsSpec = "JWT__Secret=jwt-secret:latest,ConnectionStrings__DefaultConnection=db-connection-string:latest,Smtp__Password=smtp-password:latest"
# $envVarsSpec = "ASPNETCORE_ENVIRONMENT=Production,GoogleCloud__ProjectId=kontrolcapital,GoogleCloud__StorageBucket=kontrolcapital-receipts,Storage__Provider=GoogleCloud,Ocr__Provider=GoogleVision"

# gcloud run deploy kontrolcapital-api `
#   --image us-central1-docker.pkg.dev/kontrolcapital/kontrolcapital/api:v3 `
#   --region us-central1 `
#   --platform managed `
#   --service-account kontrolcapital-api-runtime@kontrolcapital.iam.gserviceaccount.com `
#   --add-cloudsql-instances kontrolcapital:us-central1:kontrol-postgres `
#   --min-instances=0 `
#   --max-instances=3 `
#   --allow-unauthenticated `
#   --set-env-vars $envVarsSpec `
#   --set-secrets $secretsSpec

# gcloud run deploy kontrolcapital-api `
#   --image us-central1-docker.pkg.dev/kontrolcapital/kontrolcapital/api:v3 `
#   --region us-central1 `
#   --platform managed `
#   --service-account kontrolcapital-api-runtime@kontrolcapital.iam.gserviceaccount.com `
#   --add-cloudsql-instances kontrolcapital:us-central1:kontrol-postgres `
#   --min-instances=0 `
#   --max-instances=3 `
#   --allow-unauthenticated `
#   --set-env-vars "ASPNETCORE_ENVIRONMENT=Production" `
#   --set-env-vars "GoogleCloud__ProjectId=kontrolcapital" `
#   --set-env-vars "GoogleCloud__StorageBucket=kontrolcapital-receipts" `
#   --set-env-vars "Storage__Provider=GoogleCloud" `
#   --set-env-vars "Ocr__Provider=GoogleVision" `
#   --set-secrets "JWT__Secret=jwt-secret:latest" `
#   --set-secrets "ConnectionStrings__DefaultConnection=db-connection-string:latest" `
#   --set-secrets "Smtp__Password=smtp-password:latest"

gcloud run deploy kontrolcapital-api `
  --image us-central1-docker.pkg.dev/kontrolcapital/kontrolcapital/api:v3 `
  --region us-central1 `
  --platform managed `
  --service-account kontrolcapital-api-runtime@kontrolcapital.iam.gserviceaccount.com `
  --add-cloudsql-instances kontrolcapital:us-central1:kontrolcapital `
  --min-instances=0 `
  --max-instances=3 `
  --allow-unauthenticated `
  --cpu-boost `
  --max-instances=10 `
  --set-env-vars "ASPNETCORE_ENVIRONMENT=Production" `
  --set-env-vars "GoogleCloud__ProjectId=kontrolcapital" `
  --set-env-vars "GoogleCloud__StorageBucket=kontrolcapital-receipts" `
  --set-env-vars "Storage__Provider=GoogleCloud" `
  --set-env-vars "Ocr__Provider=GoogleVision" `
  --set-secrets "JWT__Secret=jwt-secret:latest" `
  --set-secrets "ConnectionStrings__DefaultConnection=db-connection-string:latest" `
  --set-secrets "Smtp__Password=smtp-password:latest"