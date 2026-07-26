---
name: web-admin-standards
description: Convenciones obligatorias para web-admin (Angular) y backend (ASP.NET Core) del proyecto BOM — tablas con filtros/paginación, validación de inputs, selects con búsqueda, registro en roles y permisos, y auditoría de tablas transaccionales. Úsalo siempre que se cree o modifique una página con tabla, un formulario, un select, o un módulo/opción nuevo en el panel de administración.
---

# Estándares de web-admin (BOM)

Reglas fijas del proyecto. Al crear o modificar cualquier página del panel de
administración (`web-admin/src/app/features/**`) o su backend correspondiente,
aplica lo siguiente. La implementación de referencia para tablas, filtros,
paginación, validaciones y selects con búsqueda es el módulo de **Clientes**:
[customers.page.ts](../../../web-admin/src/app/features/customers/customers.page.ts) /
[customers.page.html](../../../web-admin/src/app/features/customers/customers.page.html).
Cópiale el patrón en vez de reinventar uno nuevo.

## 1. Tablas: filtro por columna (case-insensitive, Enter o select)

- Cada columna filtrable declara `filterParam` y opcionalmente `filterType: 'select'`
  en un `ColumnDef[]` (ver `customers.page.ts:23-30`).
- Columnas de texto: filtran con `(keyup.enter)="applyTextFilter(col.filterParam, valor)"`.
  Nunca debounce por tiempo — el usuario de este proyecto pidió explícitamente que el
  filtro dispare solo con Enter, no mientras escribe.
- Columnas de estado/enum (activo/inactivo, tipo, rol, etc.): usar `<select filterType: 'select'>`
  con `selectOptions` y disparar con `(change)="setFilter(...)"` (sin Enter).
- El filtrado **siempre es case-insensitive en el backend**, nunca en el cliente:
  `query.Where(c => c.Campo.ToLower().Contains(valor.ToLower()))` (ver
  [CustomerRepository.cs:41-54](../../../backend/src/ExpenseManager.Infrastructure/Repositories/CustomerRepository.cs)).
  Un `.Contains()` sin `.ToLower()` en ambos lados solo funciona por casualidad con
  collation de Postgres — no confiar en eso.
- Botón "Limpiar filtros" cuando `hasActiveFilters`, y mensaje de "sin resultados"
  distinto al de "tabla vacía sin filtros" (ver `customers.page.html:145` y `:205-213`).

## 2. Tablas: paginación

- Todo listado backend expone `pageNumber`/`pageSize` y responde el envelope
  `{ items, totalCount, pageNumber, pageSize }` — nunca un array plano. Ya rompimos
  el frontend una vez por devolver un array plano desde `/admin/users` sin avisar a
  todos los consumidores; si cambias la forma de una respuesta de lista, greppea
  todos los `.service.ts` que llamen ese endpoint antes de dar el cambio por bueno.
- Frontend: `pageSignal`, `totalCountSignal`, `pageSize` fijo (ver `customers.page.ts:47-72`),
  con `goToPage`/`changePage`/`visiblePages`/`rangeStart`/`rangeEnd` tal como están en
  `customers.page.ts:278-309`. Reutiliza ese bloque tal cual en tablas nuevas.

## 3. Validación de inputs según el tipo de dato

No inventar regex nuevas para tipos de dato ya cubiertos — reutilizar:

- **Frontend**: [customer.validators.ts](../../../web-admin/src/app/shared/validators/customer.validators.ts)
  — `businessNameValidator`, `documentNumberValidator` (NIT con dígito de verificación
  módulo-11 DIAN, o cédula 6-10 dígitos), `phoneNumberValidator` (valida contra el
  control hermano `phoneCountryCode`), `strictEmailValidator`, `addressValidator` +
  `formatColombianAddress` (normaliza Cl/Cra/Av, "#", mayúsculas).
- **Backend**: [PersonFieldValidator.cs](../../../backend/src/ExpenseManager.Application/Common/PersonFieldValidator.cs)
  para Nombre/Teléfono/Email compartido entre features (Customers, FieldAgents).
  La validación de Documento y Dirección vive en `CustomerFieldValidator.cs` porque
  hoy es específica de Clientes.
- Si el campo nuevo no encaja en ninguno de estos (ej. un dato numérico con rango,
  una fecha), escribe el validador siguiendo el mismo patrón: `ValidatorFn` en
  frontend + validación equivalente en el handler del backend (frontend valida para
  UX, backend valida porque el frontend nunca es la única puerta de entrada).
- Teléfono siempre se captura como dos inputs separados: `phoneCountryCode`
  (`app-country-code-picker`) + `phoneNumber`, combinados con `combinePhone()` /
  separados con `splitPhone()` de `shared/utils/phone.util.ts` al guardar/editar.

## 4. Selects con muchas opciones → buscador

Si un `<select>` puede tener más de ~10-15 opciones (vendedores, clientes, tipos,
usuarios, etc.), usar `app-searchable-select`
([searchable-select.component.ts](../../../web-admin/src/app/shared/components/searchable-select/searchable-select.component.ts)),
no un `<select>` nativo:

```html
<app-searchable-select
  formControlName="assignedAgentId"
  [options]="agentOptions()"
  placeholder="Sin asignar"
  emptyLabel="Sin asignar"
  searchPlaceholder="Buscar vendedor..."
/>
```

`options: SearchableSelectOption[]` = `{ value, label, sublabel? }`, es
`ControlValueAccessor` así que funciona con `formControlName` directo. Para
selects de país/indicativo usar `app-country-code-picker` en vez de este
genérico (ya tiene su propia búsqueda).

## 5. Todo módulo nuevo debe registrarse en Roles y Permisos

Cada vez que se agrega una sección/módulo nuevo al panel, tocar **estos 5 puntos**
(si falta alguno, el módulo queda invisible para roles no-Admin o sin poder
desactivarse por rol):

1. Backend — agregar la clave del módulo a `AllSections` en
   [GetRolePermissionsQueryHandler.cs:12-21](../../../backend/src/ExpenseManager.Application/Features/Admin/Handlers/GetRolePermissionsQueryHandler.cs)
   (el string debe coincidir con la ruta/key que usa el frontend).
2. Backend — decidir en qué roles viene habilitado por defecto, agregándolo al
   diccionario `Defaults` (líneas 23-39 del mismo archivo).
3. Frontend — agregar la misma clave a `SECTION_GROUPS` en
   `web-admin/src/app/features/role-permissions/role-permissions.page.ts` para que
   aparezca en la UI de administración de permisos.
4. Frontend — agregar el ítem de menú con su lista de `roles` en
   `web-admin/src/app/layouts/shell/shell.component.ts`
   (ej: `{ type: 'item', label: '...', route: '/dashboard/...', roles: ['ADMIN'] }`).
5. Frontend — proteger la ruta en `web-admin/src/app/app.routes.ts` con
   `roleGuard([...])` (de `core/auth/auth.guard.ts`), coherente con los roles del
   paso 4.

El check de `roleGuard` es una verificación gruesa de rol (¿puede entrar esta
ruta?); el toggle de Roles y Permisos es fino y por sección (¿ve este módulo en
el menú esta compañía?) — ambos deben existir, no son intercambiables.

## 6. Tablas transaccionales necesitan auditoría

Estado actual del proyecto: existe una tabla `AuditLog` genérica
([AuditLog.cs](../../../backend/src/ExpenseManager.Domain/Entities/AuditLog.cs)) y
un `IAuditService.LogAsync(companyId, userId, userEmail, action, entityType?, entityId?, details?, ct)`
usado hoy solo para eventos de seguridad/auth (Login, RoleChanged, PasswordChanged,
UserDeactivated, etc. — ver `features/Admin/Handlers/*CommandHandler.cs` y
`features/Auth/Handlers/*CommandHandler.cs`). **No existe todavía** un interceptor
genérico de EF Core ni campos `CreatedBy`/`UpdatedBy` — solo `CreatedAt`/`UpdatedAt`
manuales en entidades como `Customer` y `ExpenseReport`.

Hasta que se introduzca un interceptor genérico, para cualquier entidad
transaccional nueva (algo que representa dinero, aprobaciones, o cambios de estado
del negocio — reportes, gastos, pedidos, políticas, etc.):

- Mantener `CreatedAt` (default `DateTime.UtcNow`) y `UpdatedAt` (`DateTime?`) en la
  entidad, igual que `Customer`/`ExpenseReport`.
- En cada Command Handler que cree, edite, apruebe/rechace o desactive un registro
  transaccional, llamar `_auditService.LogAsync(companyId, userId, userEmail, "Accion",
  entityType: "NombreEntidad", entityId: entidad.Id, cancellationToken: ct)` — sigue
  el patrón exacto de `DeactivateUserCommandHandler.cs` o `CreateFieldAgentCommandHandler.cs`.
  El nombre de `action` va en PascalCase describiendo el evento (`ReportApproved`,
  `PolicyDeactivated`, etc.), consistente con los ya usados.
- No crear una tabla de auditoría nueva por módulo — reutilizar `AuditLog` /
  `IAuditService`, que ya tiene su propia UI en `/dashboard/audit-logs`
  (`features/audit-logs/audit-logs.page.ts`).

## Checklist rápido al agregar un módulo/tabla nueva

- [ ] Backend: endpoint de lista devuelve `{ items, totalCount, pageNumber, pageSize }`
- [ ] Backend: filtros con `.ToLower().Contains(...)` en ambos lados
- [ ] Frontend: `ColumnDef[]` con `filterParam`/`filterType`, fila de filtros con Enter (texto) o `change` (select)
- [ ] Frontend: paginación con el bloque de `customers.page.ts` (`goToPage`/`changePage`/`visiblePages`)
- [ ] Validaciones de formulario reutilizando `customer.validators.ts` / `PersonFieldValidator.cs`, o un `ValidatorFn` nuevo si el tipo de dato no está cubierto
- [ ] Selects con más de ~10-15 opciones usan `app-searchable-select`
- [ ] Módulo agregado a `AllSections` + `Defaults` (backend) y `SECTION_GROUPS` + nav `roles` + `roleGuard` (frontend)
- [ ] Si la entidad es transaccional: `CreatedAt`/`UpdatedAt` + llamadas a `IAuditService.LogAsync` en create/update/approve/reject/deactivate
