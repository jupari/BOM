# Guía de Despliegue a Producción (GCP)

## 📋 Contenido
- [Backend (API)](#backend-api---aspnet-core)
- [Web-Admin (Panel)](#web-admin---angular)
- [App Móvil](#app-móvil---flutter)
- [Checklist rápido](#checklist-rápido)

---

## Backend (API) - ASP.NET Core

### Paso 1: Preparar cambios localmente

```bash
cd c:\proyecto-personal\BOM\backend

# Asegúrate de estar en la rama feature/lg o main
git status

# Hacer cambios en el código
# ... editar archivos ...

# Compilar localmente para verificar que todo funciona
dotnet build -c Release

# Opcional: ejecutar tests si existen
dotnet test
```

### Paso 2: Verificar migraciones de BD (si es aplicable)

Si modificaste el modelo de datos (agregaste tablas, columnas, etc.):

```bash
# Desde la carpeta del proyecto API
cd src\ExpenseManager.API

# Crear una nueva migración
dotnet ef migrations add MigracionDescriptiva

# Verificar que se creó el archivo en: src/ExpenseManager.Infrastructure/Persistence/Migrations/
# Revisar que la migración está correcta

# Deshacer si necesitas corregir
# dotnet ef migrations remove
```

### Paso 3: Hacer commit de cambios

```bash
# Desde c:\proyecto-personal\BOM
git add .

# Verificar qué va a commiterse
git status

# Commit con mensaje descriptivo
git commit -m "Descripción clara del cambio"

# Ejemplo: "Fix: corregir cálculo de impuestos en reportes"
# Ejemplo: "Feature: agregar validación de NIT en clientes"
```

### Paso 4: Build del Docker image

```bash
cd c:\proyecto-personal\BOM\backend

# Compilar backend localmente primero (opcional pero recomendado)
dotnet build -c Release

# Build del Docker image (reemplaza v4 con v5, v6, etc.)
gcloud builds submit --tag us-central1-docker.pkg.dev/kontrolcapital/kontrolcapital/api:v5 .

# Esperar a que termine (típicamente 2-3 minutos)
```

### Paso 5: Redeploy en Cloud Run

```powershell
# Copiar este bloque completo y ejecutar en PowerShell

gcloud run deploy kontrolcapital-api `
  --image us-central1-docker.pkg.dev/kontrolcapital/kontrolcapital/api:v5 `
  --region us-central1 `
  --platform managed `
  --service-account kontrolcapital-api-runtime@kontrolcapital.iam.gserviceaccount.com `
  --add-cloudsql-instances kontrolcapital:us-central1:kontrolcapital `
  --min-instances=0 `
  --max-instances=10 `
  --allow-unauthenticated `
  --cpu-boost `
  --set-env-vars "ASPNETCORE_ENVIRONMENT=Production" `
  --set-env-vars "GoogleCloud__ProjectId=kontrolcapital" `
  --set-env-vars "GoogleCloud__StorageBucket=kontrolcapital-receipts" `
  --set-env-vars "Storage__Provider=GoogleCloud" `
  --set-env-vars "Ocr__Provider=GoogleVision" `
  --set-secrets "JWT__Secret=jwt-secret:latest" `
  --set-secrets "ConnectionStrings__DefaultConnection=db-connection-string:latest" `
  --set-secrets "Smtp__Password=smtp-password:latest"

# Esperar a que termine (típicamente 1-2 minutos)
# Cuando veas "Done." significa que completó exitosamente
```

### Paso 6: Verificar que funciona

```bash
# Probar que la API responde
curl https://kontrolcapital-api-649417167549.us-central1.run.app/api/health

# Deberías ver:
# {"status":"healthy"}

# O desde el navegador:
# https://kontrolcapital-api-649417167549.us-central1.run.app/api/health

# Ver logs si hay error
gcloud run logs read kontrolcapital-api --limit=50 --region=us-central1
```

### Nota sobre versiones de imagen

Cada cambio debe usar una versión nueva:
- Primer cambio: `v5`
- Segundo cambio: `v6`
- Tercero: `v7`
- etc.

Esto permite hacer rollback si algo falla.

---

## Web-Admin - Angular

### Paso 1: Preparar cambios localmente

```bash
cd c:\proyecto-personal\BOM\web-admin

# Asegúrate de estar en main o feature/lg
git status

# Hacer cambios en el código
# ... editar archivos en src/app ...

# Compilar en modo desarrollo y probar
ng serve

# En navegador: http://localhost:4200
# Verifica que todo funciona correctamente
```

### Paso 2: Build de producción

```bash
cd c:\proyecto-personal\BOM\web-admin

# Build para producción
ng build --configuration production

# Esto crea la carpeta: dist/web-admin/browser/
# Si ves errores de compilación, corrígelos y reintenta
```

### Paso 3: Hacer commit de cambios

```bash
# Desde c:\proyecto-personal\BOM
git add web-admin/

# Verificar cambios
git status

# Commit
git commit -m "Cambio descriptivo en web-admin"
```

### Paso 4: Deploy a Firebase Hosting

```bash
cd c:\proyecto-personal\BOM\web-admin

# Deploy
firebase deploy --only hosting

# Esperar a que termine (típicamente 1-2 minutos)
# Verás un mensaje con la URL: https://kontrolcapital-fb0d9.web.app
```

### Paso 5: Verificar

Abre en el navegador: **https://kontrolcapital-fb0d9.web.app**

Prueba la funcionalidad que modificaste.

---

## App Móvil - Flutter

### Paso 1: Preparar cambios localmente

```bash
cd c:\proyecto-personal\BOM\mobile

# Hacer cambios en lib/
# ... editar archivos ...

# Probar en emulador o dispositivo físico
flutter run

# O especificar dispositivo
flutter run -d <device-id>
```

### Paso 2: Build para distribución

**Android (APK/AAB):**
```bash
cd c:\proyecto-personal\BOM\mobile

# Build APK (para testing)
flutter build apk --release

# O Build App Bundle (para Play Store)
flutter build appbundle --release

# Archivos generados en:
# build/app/outputs/apk/release/app-release.apk
# build/app/outputs/bundle/release/app-release.aab
```

**iOS (si aplica):**
```bash
# Requiere Mac
flutter build ios --release
```

### Paso 3: Hacer commit

```bash
git add mobile/

git commit -m "Cambio descriptivo en app móvil"
```

### Paso 4: Distribuir

**Opción A: Distribución interna (10 usuarios)**
- Enviar APK vía email a los usuarios
- Usuarios: Habilitar "Instalar de fuentes desconocidas" en Android
- Descargar e instalar APK

**Opción B: Play Store (si la app está publicada)**
- Subir AAB a Google Play Console
- Seguir el proceso de review
- Publish

---

## Checklist Rápido

Usa esto como referencia rápida antes de cada deploy:

### Backend (API)
- [ ] Cambios compilados localmente (`dotnet build -c Release`)
- [ ] Commit realizado (`git commit`)
- [ ] Build Docker exitoso (`gcloud builds submit`)
- [ ] Cloud Run redeploy exitoso
- [ ] `/api/health` retorna 200
- [ ] Logs sin errores (`gcloud run logs read`)

### Web-Admin
- [ ] Cambios compilados localmente (`ng serve` funciona)
- [ ] Build de producción exitoso (`ng build --configuration production`)
- [ ] Commit realizado
- [ ] Firebase deploy exitoso (`firebase deploy --only hosting`)
- [ ] https://kontrolcapital-fb0d9.web.app carga correctamente
- [ ] Funcionalidad modificada funciona

### App Móvil
- [ ] Cambios probados en emulador (`flutter run`)
- [ ] Build exitoso (`flutter build apk --release`)
- [ ] Commit realizado
- [ ] APK distribuido a usuarios
- [ ] Usuarios confirman que funciona

---

## 🔴 Troubleshooting

### Backend no responde después de deploy

```bash
# Ver logs
gcloud run logs read kontrolcapital-api --limit=100 --region=us-central1

# Si ves "connection refused" a Cloud SQL:
# - Verificar que la instancia de SQL está UP
# - Verificar que kmanager-db existe
# - Verificar credenciales en Secret Manager

# Si ves "migration error":
# - Posible que la migración sea inválida
# - Revisar el archivo de migración en src/ExpenseManager.Infrastructure/Persistence/Migrations/
```

### Firebase Hosting no actualiza

```bash
# Forzar rebuild
rm -r dist/

# Reconstruir
ng build --configuration production

# Redeploy
firebase deploy --only hosting
```

### Cambios no aparecen en producción

```bash
# Verificar que el build es de la rama correcta
git status
git branch

# Verificar que el build tiene los cambios
grep "tu-cambio" src/app/features/tu-modulo/*
```

---

## 📌 Notas importantes

1. **Versionado de imágenes Docker**: Siempre incrementa (v4 → v5 → v6)
2. **Testing**: Antes de hacer build, prueba localmente
3. **Commits descriptivos**: Usa mensajes claros para saber qué cambió
4. **Rollback rápido**: Si algo falla, puedes redeploy la versión anterior en Cloud Run
5. **Monitoreo**: Los primeros 5 minutos después de deploy, verifica que todo funciona
6. **Backups**: GCP hace backups automáticos de Cloud SQL cada 24 horas

