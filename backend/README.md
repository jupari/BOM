# Expense Manager API

Sistema de legalización de gastos empresariales con autenticación JWT, flujo de aprobación, OCR de recibos y generación de reportes.

## 🎯 Descripción

**Expense Manager** es una plataforma integral para gestionar, validar y aprobar gastos empresariales. Incluye:

- 📱 API REST con autenticación JWT
- 💰 CRUD completo de gastos y reportes
- 📸 OCR automático de recibos (Google Cloud Vision)
- ☁️ Almacenamiento en Google Cloud Storage
- 🔔 Notificaciones push en tiempo real (Firebase)
- 📊 Generación de reportes en PDF y Excel
- 🔄 Flujo de aprobación con comentarios
- 📊 Validación de políticas de gastos
- 🚀 Sincronización offline-first
- ✅ Tests E2E con cobertura

## 🏗️ Stack Técnico

### Backend
- **.NET 8.0** con C# 12
- **Entity Framework Core 8** + PostgreSQL 16
- **MediatR** para CQRS
- **FluentValidation** para validaciones
- **JWT** para autenticación
- **SignalR** para notificaciones en tiempo real
- **Docker** para containerización

### Servicios Externos
- **Google Cloud Storage** - Almacenamiento de recibos
- **Google Cloud Vision API** - OCR de documentos
- **Firebase Admin SDK** - Push notifications
- **SendGrid** - Email service
- **Redis** - Caching

### Testing
- **xUnit** + **Moq** para unit tests
- **WebApplicationFactory** para integration tests
- **Testcontainers** para tests con PostgreSQL

### DevOps
- **Docker** multi-stage builds
- **GitHub Actions** para CI/CD
- **Trivy** para security scanning

## 📋 Requisitos Previos

- **.NET 8.0 SDK** - [Descargar](https://dotnet.microsoft.com/download)
- **Docker & Docker Compose** - [Descargar](https://www.docker.com/products/docker-desktop)
- **PostgreSQL 16** (opcional si usas Docker)
- **Redis 7** (opcional si usas Docker)
- **Git** - [Descargar](https://git-scm.com)

## 🚀 Inicio Rápido

### Con Docker Compose (Recomendado)

```bash
# Clonar el repositorio
git clone https://github.com/yourrepo/expense-manager.git
cd expense-manager/backend

# Copiar variables de entorno
cp .env.example .env

# Iniciar servicios
docker-compose up -d

# La API estará disponible en http://localhost:8080
# Swagger UI: http://localhost:8080/swagger/index.html
```

### Instalación Local

```bash
# Clonar repositorio
git clone https://github.com/yourrepo/expense-manager.git
cd expense-manager/backend

# Restaurar dependencias
dotnet restore

# Crear base de datos
dotnet ef database update --project src/ExpenseManager.Infrastructure

# Ejecutar
dotnet run --project src/ExpenseManager.API
```

## 📝 Variables de Entorno

Copiar `.env.example` a `.env` y configurar con tus credenciales.

## 🔌 API Endpoints

### Autenticación
- `POST /api/auth/register` - Registrar usuario
- `POST /api/auth/login` - Login
- `POST /api/auth/refresh` - Renovar token

### Gastos
- `POST /api/expenses` - Crear gasto
- `GET /api/expenses/{id}` - Obtener gasto
- `PUT /api/expenses/{id}` - Actualizar
- `DELETE /api/expenses/{id}` - Eliminar
- `GET /api/expenses/reports` - Mis reportes

### Aprobaciones
- `POST /api/approvals/{reportId}/submit` - Enviar
- `POST /api/approvals/{reportId}/approve` - Aprobar
- `POST /api/approvals/{reportId}/reject` - Rechazar
- `GET /api/approvals/pending` - Pendientes

### Reportes
- `GET /api/admin/reports/monthly` - Generar reporte
- `GET /api/admin/stats/summary` - Estadísticas

Ver Swagger UI en `/swagger` para documentación completa.

## 🧪 Tests

```bash
# Todos los tests
dotnet test

# Unit tests
dotnet test tests/ExpenseManager.UnitTests

# Integration tests
dotnet test tests/ExpenseManager.IntegrationTests

# Con cobertura
dotnet test /p:CollectCoverage=true
```

## 🐳 Docker

```bash
# Build
docker build -t expense-manager:latest .

# Run
docker run -p 8080:8080 expense-manager:latest
```

## 📊 CI/CD

GitHub Actions ejecuta automáticamente:
1. **Build** - Compilar solución
2. **Test** - Ejecutar tests unitarios
3. **Docker Build** - Construir imagen
4. **Security Scan** - Analizar vulnerabilidades
5. **Deploy** - Desplegar a staging/production

## 📄 Licencia

MIT License - Ver LICENSE para detalles

---

**Simplificando la legalización de gastos empresariales** 💼
