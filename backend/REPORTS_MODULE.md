# Módulo de Reportes de Gastos

## Descripción General

El módulo de reportes permite a los usuarios crear, actualizar, activar/desactivar y consultar reportes de gastos. Un reporte agrupa múltiples gastos y puede estar en diferentes estados (Draft, Submitted, Approved, Rejected).

## Características Implementadas

### 1. **Crear Reporte**
- Permite crear un nuevo reporte en estado DRAFT
- El reporte se asocia al usuario autenticado
- Cada reporte tiene un período específico

**Endpoint:** `POST /api/expenses/reports`

**Request:**
```json
{
  "title": "Gastos de Viaje - Junio 2026",
  "periodMonth": "2026-06-01T00:00:00Z"
}
```

**Response:**
```json
{
  "id": "550e8400-e29b-41d4-a716-446655440000",
  "title": "Gastos de Viaje - Junio 2026",
  "status": "Draft",
  "periodMonth": "2026-06-01T00:00:00Z",
  "expenseCount": 0,
  "totalAmount": 0,
  "createdAt": "2026-06-26T15:30:00Z",
  "submittedAt": null,
  "isActive": true,
  "expenses": []
}
```

### 2. **Obtener Reportes del Usuario**
- Retorna lista paginada de reportes del usuario autenticado
- Incluye detalles de cada gasto asociado
- Ordenados por fecha de creación descendente

**Endpoint:** `GET /api/expenses/reports?pageNumber=1&pageSize=10`

**Response:**
```json
[
  {
    "id": "550e8400-e29b-41d4-a716-446655440000",
    "title": "Gastos de Viaje - Junio 2026",
    "status": "Draft",
    "periodMonth": "2026-06-01T00:00:00Z",
    "expenseCount": 3,
    "totalAmount": 1500.00,
    "createdAt": "2026-06-26T15:30:00Z",
    "submittedAt": null,
    "isActive": true,
    "expenses": [...]
  }
]
```

### 3. **Obtener Reporte Específico**
- Retorna un reporte con todos sus detalles
- Solo permite acceso al propietario del reporte

**Endpoint:** `GET /api/expenses/reports/{id}`

**Response:** (Mismo formato que crear reporte)

### 4. **Actualizar Reporte**
- Permite actualizar título y período de un reporte en estado DRAFT
- Solo el propietario puede actualizar
- Solo reportes en estado Draft pueden ser editados

**Endpoint:** `PUT /api/expenses/reports/{id}`

**Request:**
```json
{
  "title": "Gastos de Viaje Actualizado - Junio 2026",
  "periodMonth": "2026-06-15T00:00:00Z"
}
```

**Response:** (Mismo formato que crear reporte)

**Restricciones:**
- El reporte debe estar en estado `Draft`
- El usuario debe ser el propietario
- El título debe tener entre 3-200 caracteres
- La fecha del período no puede ser futura

### 5. **Activar/Desactivar Reporte**
- Cambia el estado activo/inactivo del reporte
- Útil para marcar reportes como archivados o inactivos
- Permite gestionar el ciclo de vida del reporte

**Endpoint:** `PATCH /api/expenses/reports/{id}/status`

**Request:**
```json
{
  "isActive": false
}
```

**Response:** (Mismo formato que crear reporte, con `isActive` actualizado)

## Modelo de Datos

### ExpenseReport Entity

```csharp
public class ExpenseReport
{
    public Guid Id { get; set; }                          // ID único
    public Guid UserId { get; set; }                      // ID del usuario propietario
    public User? User { get; set; }                       // Relación con usuario
    public string Title { get; set; }                     // Título del reporte
    public ExpenseReportStatus Status { get; set; }       // Estado: Draft, Submitted, Approved, Rejected
    public DateTime PeriodMonth { get; set; }             // Período del reporte
    public DateTime SubmittedAt { get; set; }             // Fecha de envío
    public DateTime CreatedAt { get; set; }               // Fecha de creación
    public DateTime? UpdatedAt { get; set; }              // Fecha de última actualización
    public bool IsActive { get; set; }                    // Bandera de actividad (nuevo campo)
    public ICollection<Expense> Expenses { get; set; }    // Gastos asociados
    public ICollection<Approval> Approvals { get; set; }  // Aprobaciones
}

public enum ExpenseReportStatus
{
    Draft = 0,           // Borrador
    Submitted = 1,       // Enviado para aprobación
    Approved = 2,        // Aprobado
    Rejected = 3         // Rechazado
}
```

## DTOs (Data Transfer Objects)

### CreateExpenseReportRequest
```csharp
public class CreateExpenseReportRequest
{
    [Required]
    [StringLength(200, MinimumLength = 3)]
    public string Title { get; set; }
    
    [Required]
    public DateTime PeriodMonth { get; set; }
}
```

### UpdateExpenseReportRequest
```csharp
public class UpdateExpenseReportRequest
{
    [Required]
    [StringLength(200, MinimumLength = 3)]
    public string Title { get; set; }
    
    [Required]
    public DateTime PeriodMonth { get; set; }
}
```

### ToggleReportStatusRequest
```csharp
public class ToggleReportStatusRequest
{
    [Required]
    public bool IsActive { get; set; }
}
```

### ExpenseReportResponse
```csharp
public class ExpenseReportResponse
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Status { get; set; }
    public DateTime PeriodMonth { get; set; }
    public int ExpenseCount { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? SubmittedAt { get; set; }
    public bool IsActive { get; set; }
    public List<ExpenseResponse> Expenses { get; set; }
}
```

## Commandos y Handlers (CQRS)

### CreateExpenseReportCommand
- **Handler:** `CreateExpenseReportCommandHandler`
- **Validador:** `CreateExpenseCommandValidator` (existente)
- Crea un nuevo reporte en estado Draft

### UpdateExpenseReportCommand
- **Handler:** `UpdateExpenseReportCommandHandler`
- **Validador:** `UpdateExpenseReportCommandValidator`
- Actualiza título y período de reportes en Draft

### ToggleReportStatusCommand
- **Handler:** `ToggleReportStatusCommandHandler`
- **Validador:** `ToggleReportStatusCommandValidator`
- Cambia el estado activo/inactivo del reporte

### GetMyReportsQuery
- **Handler:** `GetMyReportsQueryHandler`
- Obtiene lista paginada de reportes del usuario

## Migraciones de Base de Datos

### Migración: AddIsActiveToExpenseReports
- **Archivo:** `20260626150000_AddIsActiveToExpenseReports.cs`
- **Cambio:** Agrega columna `IsActive` (tipo boolean, valor por defecto true)

**Para ejecutar la migración:**
```bash
cd backend/src/ExpenseManager.API
dotnet ef database update
```

## Casos de Uso Comunes

### 1. Crear un Nuevo Reporte
```bash
curl -X POST http://localhost:5000/api/expenses/reports \
  -H "Authorization: Bearer <token>" \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Viaje a Bogotá",
    "periodMonth": "2026-06-01T00:00:00Z"
  }'
```

### 2. Obtener Reporte Específico
```bash
curl -X GET http://localhost:5000/api/expenses/reports/550e8400-e29b-41d4-a716-446655440000 \
  -H "Authorization: Bearer <token>"
```

### 3. Actualizar Reporte
```bash
curl -X PUT http://localhost:5000/api/expenses/reports/550e8400-e29b-41d4-a716-446655440000 \
  -H "Authorization: Bearer <token>" \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Viaje a Bogotá - Actualizado",
    "periodMonth": "2026-06-15T00:00:00Z"
  }'
```

### 4. Desactivar Reporte
```bash
curl -X PATCH http://localhost:5000/api/expenses/reports/550e8400-e29b-41d4-a716-446655440000/status \
  -H "Authorization: Bearer <token>" \
  -H "Content-Type: application/json" \
  -d '{
    "isActive": false
  }'
```

## Códigos de Respuesta HTTP

| Código | Descripción |
|--------|-------------|
| 200 | OK - Operación exitosa |
| 201 | Created - Recurso creado exitosamente |
| 400 | Bad Request - Datos inválidos o validación fallida |
| 401 | Unauthorized - No autenticado o token inválido |
| 404 | Not Found - Reporte no encontrado |
| 500 | Internal Server Error - Error del servidor |

## Manejo de Errores

### Errores Comunes

**Reporte no encontrado:**
```json
{
  "error": "Report with id 550e8400-e29b-41d4-a716-446655440000 not found"
}
```

**Acceso denegado:**
```json
{
  "error": "Report does not belong to the current user"
}
```

**Solo reportes en Draft pueden actualizarse:**
```json
{
  "error": "Only draft reports can be updated"
}
```

**Validación fallida:**
```json
{
  "error": "One or more validation errors occurred."
}
```

## Integración con el Frontend

### Angular Example (web-admin)
```typescript
// Crear reporte
this.expensesService.createReport({
  title: 'Viaje a Bogotá',
  periodMonth: new Date()
}).subscribe(report => {
  console.log('Reporte creado:', report);
});

// Obtener reportes
this.expensesService.getMyReports(1, 10).subscribe(reports => {
  console.log('Reportes:', reports);
});

// Actualizar reporte
this.expensesService.updateReport(reportId, {
  title: 'Título actualizado',
  periodMonth: new Date()
}).subscribe(report => {
  console.log('Reporte actualizado:', report);
});

// Cambiar estado
this.expensesService.toggleReportStatus(reportId, {
  isActive: false
}).subscribe(report => {
  console.log('Estado actualizado:', report.isActive);
});
```

### Flutter Example (mobile)
```dart
// Crear reporte
final reportResponse = await ApiClient.post(
  '/expenses/reports',
  data: {
    'title': 'Viaje a Bogotá',
    'periodMonth': DateTime.now().toIso8601String(),
  },
);

// Obtener reportes
final reports = await ApiClient.get('/expenses/reports?pageNumber=1&pageSize=10');

// Actualizar reporte
final updatedReport = await ApiClient.put(
  '/expenses/reports/$reportId',
  data: {
    'title': 'Título actualizado',
    'periodMonth': DateTime.now().toIso8601String(),
  },
);

// Cambiar estado
final statusUpdated = await ApiClient.patch(
  '/expenses/reports/$reportId/status',
  data: {'isActive': false},
);
```

## Pruebas

### Unit Tests
```csharp
[Fact]
public async Task UpdateReport_WithValidData_ShouldSucceed()
{
    // Arrange
    var command = new UpdateExpenseReportCommand
    {
        ReportId = reportId,
        UserId = userId,
        Title = "Updated Title",
        PeriodMonth = DateTime.UtcNow.AddDays(-10)
    };

    // Act
    var result = await handler.Handle(command, CancellationToken.None);

    // Assert
    Assert.NotNull(result);
    Assert.Equal("Updated Title", result.Title);
}
```

## Roadmap Futuro

- [ ] Soft delete de reportes
- [ ] Historial de cambios en reportes
- [ ] Búsqueda avanzada de reportes
- [ ] Exportación de reportes (PDF, Excel)
- [ ] Notificaciones en tiempo real (SignalR)
- [ ] Reportes compartidos entre usuarios
