# Deployment Guide

Guía completa para desplegar Expense Manager en diferentes entornos.

## 📋 Tabla de Contenidos

1. [Local Development](#local-development)
2. [Docker](#docker)
3. [Kubernetes](#kubernetes)
4. [Cloud Platforms](#cloud-platforms)
5. [CI/CD Pipeline](#cicd-pipeline)
6. [Database Migration](#database-migration)
7. [Monitoreo](#monitoreo)

## Local Development

### Requisitos

- .NET 8.0 SDK
- PostgreSQL 16
- Redis 7
- Docker & Docker Compose (opcional)

### Setup

```bash
# Clonar repositorio
git clone <repo-url>
cd backend

# Restaurar dependencias
dotnet restore

# Copiar variables de entorno
cp .env.example .env

# Editar .env con configuración local
nano .env

# Crear base de datos
dotnet ef database update --project src/ExpenseManager.Infrastructure

# Ejecutar la API
dotnet run --project src/ExpenseManager.API

# La API estará en http://localhost:5000
```

### Con Docker Compose

```bash
cd backend

# Iniciar todos los servicios
docker-compose up -d

# Ver logs
docker-compose logs -f api

# Detener servicios
docker-compose down
```

## Docker

### Build

```bash
# Build imagen
docker build -t expense-manager:latest .

# Build con argumentos
docker build -t expense-manager:v1.0.0 \
  --build-arg VERSION=1.0.0 .
```

### Run

```bash
# Ejecutar contenedor
docker run -p 8080:8080 \
  -e ASPNETCORE_ENVIRONMENT=Production \
  -e ConnectionStrings__DefaultConnection="Host=postgres;..." \
  expense-manager:latest

# Con archivo .env
docker run --env-file .env \
  -p 8080:8080 \
  expense-manager:latest
```

### Push a Registry

```bash
# GitHub Container Registry
docker tag expense-manager:latest ghcr.io/user/expense-manager:latest
docker push ghcr.io/user/expense-manager:latest

# Docker Hub
docker tag expense-manager:latest user/expense-manager:latest
docker push user/expense-manager:latest

# AWS ECR
aws ecr get-login-password --region us-east-1 | \
  docker login --username AWS --password-stdin <account>.dkr.ecr.us-east-1.amazonaws.com
docker tag expense-manager:latest <account>.dkr.ecr.us-east-1.amazonaws.com/expense-manager:latest
docker push <account>.dkr.ecr.us-east-1.amazonaws.com/expense-manager:latest
```

## Kubernetes

### Prepare

```bash
# Crear namespace
kubectl create namespace expense-manager

# Crear secrets para credenciales
kubectl create secret generic db-credentials \
  --from-literal=connection-string='Host=postgres;...' \
  -n expense-manager

kubectl create secret generic gcp-credentials \
  --from-file=gcp-credentials.json \
  -n expense-manager

kubectl create secret generic firebase-credentials \
  --from-file=firebase-credentials.json \
  -n expense-manager
```

### Deploy

```bash
# Aplicar manifests
kubectl apply -f k8s/namespace.yaml
kubectl apply -f k8s/configmap.yaml
kubectl apply -f k8s/secrets.yaml
kubectl apply -f k8s/postgres.yaml
kubectl apply -f k8s/redis.yaml
kubectl apply -f k8s/api-deployment.yaml
kubectl apply -f k8s/api-service.yaml

# Ver estado
kubectl get pods -n expense-manager
kubectl get svc -n expense-manager

# Ver logs
kubectl logs -f deployment/expense-api -n expense-manager

# Port forward
kubectl port-forward svc/expense-api 8080:8080 -n expense-manager
```

### Scale

```bash
# Escalar a 3 réplicas
kubectl scale deployment expense-api --replicas=3 -n expense-manager

# Rollout status
kubectl rollout status deployment/expense-api -n expense-manager

# Rollback
kubectl rollout undo deployment/expense-api -n expense-manager
```

## Cloud Platforms

### Google Cloud Run

```bash
# Build image
gcloud builds submit --tag gcr.io/PROJECT-ID/expense-manager

# Deploy
gcloud run deploy expense-manager \
  --image gcr.io/PROJECT-ID/expense-manager \
  --platform managed \
  --region us-central1 \
  --set-env-vars ASPNETCORE_ENVIRONMENT=Production \
  --set-env-vars ConnectionStrings__DefaultConnection=...
```

### AWS ECS

```bash
# Build y push a ECR
aws ecr get-login-password | docker login --username AWS --password-stdin <account>.dkr.ecr.us-east-1.amazonaws.com
docker build -t expense-manager .
docker tag expense-manager:latest <account>.dkr.ecr.us-east-1.amazonaws.com/expense-manager:latest
docker push <account>.dkr.ecr.us-east-1.amazonaws.com/expense-manager:latest

# Crear task definition
aws ecs register-task-definition --cli-input-json file://task-definition.json

# Crear service
aws ecs create-service --cluster expense-cluster \
  --service-name expense-api \
  --task-definition expense-manager:1 \
  --desired-count 3
```

### Azure Container Instances

```bash
# Build y push
az acr build --registry myregistry --image expense-manager:latest .

# Deploy
az container create --resource-group mygroup \
  --name expense-api \
  --image myregistry.azurecr.io/expense-manager:latest \
  --environment-variables \
    ASPNETCORE_ENVIRONMENT=Production \
    ConnectionStrings__DefaultConnection=... \
  --ports 8080
```

## CI/CD Pipeline

### GitHub Actions

El pipeline automático ejecuta:

1. **Build & Test** - En cada push/PR
2. **Docker Build** - En push a main/develop
3. **Security Scan** - Trivy vulnerability scanning
4. **Deploy Staging** - En push a develop
5. **Deploy Production** - En push a main

Ver `.github/workflows/ci-cd.yml` para detalles.

### Variables de GitHub Secrets

Requeridas para deploy:

```
REGISTRY_USERNAME       - Docker registry username
REGISTRY_PASSWORD       - Docker registry password
STAGING_DEPLOY_KEY      - SSH key para staging
STAGING_DEPLOY_HOST     - Staging server hostname
STAGING_DEPLOY_USER     - Staging user
PROD_DEPLOY_KEY         - SSH key para production
PROD_DEPLOY_HOST        - Production server hostname
PROD_DEPLOY_USER        - Production user
```

## Database Migration

### EF Core Migrations

```bash
# Crear migración
dotnet ef migrations add AddExpenses \
  --project src/ExpenseManager.Infrastructure \
  --startup-project src/ExpenseManager.API

# Aplicar migración
dotnet ef database update \
  --project src/ExpenseManager.Infrastructure

# Ver SQL
dotnet ef migrations script \
  --project src/ExpenseManager.Infrastructure

# Revertir última migración
dotnet ef migrations remove \
  --project src/ExpenseManager.Infrastructure
```

### En Production

```bash
# Aplicar migraciones en startup
# En Program.cs (ejecutar automáticamente):

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ExpenseManagerDbContext>();
    db.Database.Migrate();
}
```

## Monitoreo

### Health Check

```bash
curl http://localhost:8080/api/health
```

Respuesta exitosa:
```json
{
  "status": "Healthy",
  "checks": {
    "database": "Healthy",
    "redis": "Healthy"
  }
}
```

### Logs

```bash
# Docker
docker logs expense-api

# Kubernetes
kubectl logs -f pod/expense-api-xxxxx

# Application Insights
# Ver en Azure Portal para diagnostics
```

### Métricas

Configurar Application Insights o New Relic para:
- Request latency
- Error rates
- CPU & Memory usage
- Database connection pool
- Redis cache hits

### Alertas

Configurar alertas para:
- Health check failures
- Error rates > 1%
- Response time > 1s
- Database connection failures
- Disk space < 10%

---

**Versión: 1.0.0**
**Última actualización: 2024**
