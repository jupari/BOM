# Handoff: Rediseño UX del Panel Administrativo (web-admin)

## Overview
Rediseño del panel administrativo Angular del repositorio `jupari/BOM` (`web-admin/`). Mantiene el stack y las rutas actuales pero moderniza layout, jerarquía visual, densidad y estados (incluye modo oscuro). **Cubre las 17 vistas del panel** (todas las rutas bajo `/dashboard/*`), incluyendo un constructor CRUD completo para Encuestas. No queda ninguna vista en estado placeholder.

## Important: no hay acceso de escritura al repo
Este agente no tiene permisos para crear ramas ni hacer push a `jupari/BOM`. Este paquete es la entrega de diseño para que tu equipo (o Claude Code con acceso al repo) cree la rama e implemente los cambios.

## About the Design Files
El archivo `Panel Administrativo.dc.html` es un **prototipo de referencia en HTML** (interactivo, con datos de ejemplo) — no es código para copiar tal cual. La tarea es **recrear este diseño dentro de la app Angular existente** (`web-admin/`), usando Angular Material + Tailwind ya presentes en el proyecto, sus componentes standalone, signals y el `ShellComponent`/`app.routes.ts` actuales — no introducir un framework nuevo.

## Fidelity
**Alta fidelidad (hifi)**: colores, tipografía, espaciado e interacciones están definidos y listos para recrear pixel a pixel.

## Screens / Views

### 1. Shell (header + sidebar) — reemplaza `layouts/shell/shell.component.*`
- **Layout**: columna flex 100vh. Header 64px fijo. Debajo, fila flex: sidebar (250px expandido / 68px colapsado, transición 0.18s) + `<main>` con scroll, padding 28px 32px 48px, contenido centrado `max-width:1320px`.
- **Header**: fondo blanco (`#fff` / `oklch(1 0 0)`), borde inferior `oklch(0.91 0.01 258)`. Izquierda: botón menú (36×36, icono hamburguesa 20px) + logotipo (34×34 rounded-9px con gradiente `linear-gradient(135deg, oklch(0.42 0.14 258), oklch(0.5 0.15 150))` + icono diamante) + texto "Business Operations Manager" (15px/700) y caption "Panel Administrativo" (11px, `oklch(0.55 0.02 258)`). Derecha: toggle modo oscuro (sol/luna 19px), notificaciones (icono campana + punto rojo `oklch(0.55 0.19 25)`), separador vertical, menú de usuario (avatar circular 30px iniciales "SM" sobre `oklch(0.94 0.03 258)`, nombre 13px/600, rol 11px, chevron rotable). Dropdown de usuario: tarjeta blanca 230px, header con datos de sesión, botón "Cerrar sesión" en rojo.
- **Sidebar**: fondo blanco, borde derecho `oklch(0.92 0.01 258)`. Ítem "Dashboard" simple. 3 grupos colapsables (chevron rota 180°, contenido con `max-height`/`opacity` animados): "Legalización de Gastos" (Aprobaciones, Gastos, Gestión de Reportes, Reportes, Categorías, Políticas), "Fuerza de Ventas" (Productos, Pedidos, Cartera), "Seguimiento de Campo" (Seguimiento Campo, Proyectos de Visita). Ítems sueltos: Usuarios, Clientes, Encuestas, Grupos de Usuarios, Insights IA. Estado activo: fondo `oklch(0.93 0.03 258)`, texto `oklch(0.38 0.13 258)`, peso 700. Inactivo: texto `oklch(0.4 0.02 258)`, peso 500. Iconos línea 19-20px, stroke-width 2.

### 2. Dashboard — reemplaza `features/dashboard/dashboard.page.*`
- Header: "Dashboard" (26px/800) + subtítulo saludo/fecha + botón "Actualizar" (azul `oklch(0.42 0.14 258)`, icono refresh que gira al refrescar).
- Grid de 4 KPI cards (`repeat(auto-fit, minmax(230px,1fr))`, gap 16px): icono en cuadro 46×46 rounded-11 con fondo pastel + valor grande 26px/800 + delta con color semántico (verde/rojo).
- Fila de 2 gráficos: "Gastos por categoría" (barras horizontales proporcionales con color por categoría) y "Tendencia mensual" (barras verticales, mes actual resaltado en azul, resto gris claro).
- Tabla "Reportes recientes": 5 filas, columnas Empleado/Fecha/Monto/Estado (badge).

### 3. Aprobaciones — reemplaza `features/approvals/approvals.page.*`
- Buscador (icono lupa) + 4 chips de filtro (Pendientes/Aprobados/Rechazados/Todos, activo = fondo azul sólido).
- Tabla con hover en fila, click abre **drawer lateral derecho** (420px, overlay oscuro `rgba(15,23,42,.35)`) con desglose de líneas de gasto y botones Aprobar/Rechazar (solo si está pendiente). Iconos check/x inline en la fila para aprobar/rechazar rápido.

### 4. Gastos — reemplaza `features/expenses/expenses.page.*`
- Mismo patrón de buscador + chips (por categoría). Tabla: Fecha, Categoría, Descripción, Monto, Empleado, Estado.

### 5. Usuarios — reemplaza `features/users/users.page.*`
- Buscador + botón "Invitar usuario" (azul). Tabla: Nombre, Email, Rol (color por rol), Módulos, Estado (badge verde/gris).

### 6. Gestión de Reportes — reemplaza `features/expenses/manage-reports.page.*`
Filtro por estado (chips: Todos/Enviados/Aprobados/Borradores). Tabla: Empleado, Título, Período, Estado (badge), # Gastos, Total, Activo, Creado. (El modal de creación/rechazo del original se simplifica a la tabla por ahora; puede reincorporarse si se requiere el flujo completo de aprobar/rechazar/cerrar reporte del backend actual.)

### 7. Reportes (generador) — reemplaza `features/reports/reports.page.*`
Layout de 2 columnas: tarjeta de parámetros (mes, empleado, formato) a la izquierda + vista previa (total, # gastos, desglose por categoría) a la derecha.

### 8. Categorías — reemplaza `features/categories/categories.page.*`
Tabla simple: Código (monoespaciado), Nombre visible, Ícono, Estado (Activa/Inactiva).

### 9. Políticas — reemplaza `features/policies/policies.page.*`
Tabla por categoría: Límite diario, Máx. por gasto, Recibo obligatorio (o "Sin límite"/"No requerido" en itálica si la categoría no tiene política).

### 10. Clientes — reemplaza `features/customers/customers.page.*`
Botón "+ Nuevo Cliente". Tabla: Nombre, Documento, Teléfono, Zona, Agente asignado, Estado (Activo/Inactivo).

### 11. Productos — reemplaza `features/products/products.page.*`
Botón "+ Nuevo Producto". Tabla: SKU (monoespaciado), Nombre, Categoría, Precio, Stock ("Agotado" si es 0), Estado.

### 12. Pedidos — reemplaza `features/orders/orders.page.*`
Layout maestro-detalle: tabla de pedidos (Cliente, Agente, # Ítems, Total, Estado) a la izquierda; al hacer click, panel de detalle a la derecha con líneas de producto y total.

### 13. Cartera — reemplaza `features/portfolio/portfolio.page.*`
3 KPIs (saldo pendiente total, facturas vencidas, total facturas) + tabs "Facturas"/"Abonos", cada uno con su tabla (Factura, Cliente, Valor/Monto, Saldo, Estado, Vence / Método, Agente, Fecha).

### 14. Seguimiento de Campo — reemplaza `features/field-tracking/field-tracking.page.*`
2 KPIs (agentes en campo ahora, visitas totales) + tabs "Tabla"/"Cumplimiento". Tabla: Agente, Cliente, Proyecto, Estado, Cumplimiento (A tiempo/Tarde/No cumplida), Check-in, Check-out. Cumplimiento: barra segmentada (verde/ámbar/rojo) por agente. (El tab "Mapa en vivo" del original con Google Maps no se incluyó en el prototipo — mantener esa función tal cual está en el código actual, o pedir una iteración de diseño dedicada.)

### 15. Proyectos de Visita — reemplaza `features/visit-projects/visit-projects.page.*`
Botón "+ Nuevo Proyecto". Tabla: Nombre, Vigencia (rango de fechas), Creado por, Estado (Activo/Completado/Archivado).

### 16. Encuestas — reemplaza `features/surveys/surveys.page.*`
**Único con CRUD completo diseñado.** Botón "+ Nueva encuesta" abre un constructor: título, descripción, vigencia (desde/hasta), preguntas dinámicas (agregar/quitar, tipo texto/opción única/opción múltiple/escala, marcado de requerida, textarea de opciones o min/max de escala), asignación a usuarios y grupos (checkboxes), Guardar/Cancelar. Lista de encuestas con click-to-expand para ver resultados (barras de porcentaje por opción), botones editar (precarga el constructor) y eliminar.

### 17. Grupos de Usuarios — reemplaza `features/user-groups/user-groups.page.*`
Tabla: Nombre, Descripción, # Miembros, Creado.

### 18. Insights IA — reemplaza `features/insights/insights.page.*`
3 tabs: "Anomalías de gasto" (tabla con Z-score y razón), "Riesgo cartera" (tabla con badge de riesgo Crítico/Alto/Bajo), "Rutas sugeridas" (tabla con número de prioridad circular coloreado).

## Patrón general para todas las vistas nuevas
Todas siguen el mismo lenguaje visual del Dashboard/Aprobaciones original: tarjeta blanca (`--card-bg`) con borde sutil, tabla en grid CSS (encabezado `--table-header-bg` + filas con `border-top: 1px solid var(--row-border)`), badges de estado con las mismas variables de color semántico (`--badge-approved-*`, `--badge-pending-*`, `--badge-rejected-*`, `--badge-neutral-*`), chips de filtro con el mismo estilo pill, y soporte completo de modo oscuro vía custom properties (ver sección Design Tokens). Los formularios de creación/edición de Clientes, Productos, Categorías, Políticas, Proyectos de Visita y Gestión de Reportes se dejaron como tablas de solo lectura con botón de acción visible pero sin modal — si se necesita el CRUD completo de esas vistas (como el que ya se hizo para Encuestas), pedirlo como siguiente iteración.

## Interactions & Behavior
- Sidebar: toggle expandir/colapsar; grupos colapsables con animación de `max-height`+`opacity` (0.2-0.25s ease).
- Modo oscuro: toggle en header, recalcula toda la paleta (ver Design Tokens) — implementar como tema Angular Material + variables CSS custom properties o clase `.dark` en el shell.
- Aprobaciones: click en fila abre drawer; Aprobar/Rechazar actualiza el estado del reporte y muestra un toast (bottom-right, auto-dismiss ~2.8s) y cierra el drawer.
- Refrescar dashboard: estado de loading breve (icono gira) + toast "Datos actualizados".
- Todos los inputs de búsqueda filtran en cliente sobre las listas mostradas (usar los servicios/reactive forms existentes en su lugar).

## State Management
- `view` actual (ruta activa) — ya cubierto por Angular Router.
- Sidebar: `sidebarExpanded`, `expandedGroups` (por grupo).
- Modo oscuro: `darkMode` boolean, persistir en `localStorage` si se desea.
- Aprobaciones: `approvalFilter`, `approvalSearch`, `selectedApprovalId` (drawer).
- Gastos: `expenseFilter`, `expenseSearch`.
- Usuarios: `userSearch`.
- Toast: mensaje + timer de auto-dismiss.

## Design Tokens

### Modo claro
- Fondo app: `oklch(0.985 0.003 258)` · Superficie/tarjetas: `white` · Borde tarjetas: `oklch(0.92 0.01 258)`
- Texto principal: `oklch(0.25 0.02 258)` · Secundario: `oklch(0.5-0.55 0.02 258)` · Tenue: `oklch(0.6 0.02 258)`
- Acento primario (azul): `oklch(0.42 0.14 258)`, hover `oklch(0.37 0.14 258)`
- Éxito/aprobado: `oklch(0.38 0.13 150)` sobre `oklch(0.93 0.05 150)` · Pendiente (ámbar): `oklch(0.42 0.12 70)` sobre `oklch(0.94 0.05 70)` · Rechazado (rojo): `oklch(0.45 0.17 25)` sobre `oklch(0.93 0.04 25)`

### Modo oscuro
- Fondo app: `oklch(0.17 0.008 258)` · Superficie: `oklch(0.23 0.01 258)` · Borde: `oklch(0.32 0.012 258)`
- Texto principal: `oklch(0.93 0.005 258)` · Secundario: `oklch(0.72 0.008 258)`
- Acento primario: `oklch(0.55 0.15 258)` — el resto de tokens siguen el mismo patrón, ver el bloque `themeVars()` en el archivo fuente (`Panel Administrativo.dc.html`) para la lista completa de ~55 variables.

### Tipografía
- Familia: `Inter` (400/500/600/700/800), fallback `system-ui, sans-serif`.
- Tamaños: H1 26px/800 · texto tabla 13px · captions 11-12px · KPI valor 26px/800.

### Radios y sombras
- Tarjetas/tablas: `border-radius: 14px`, borde 1px, sin sombra (flat, bordes en vez de sombras).
- Botones/inputs/chips: `border-radius: 9-10px` (chips 20px pill).
- Drawer: `box-shadow: -16px 0 40px rgba(15,23,42,0.2)`.

## Assets
Sin imágenes externas. El logotipo es un icono SVG simple (diamante con "flecha ascendente") dibujado inline — recrear como componente Angular o SVG estático, no requiere archivo de imagen.

## Files
- `Panel Administrativo.dc.html` — prototipo HTML completo (markup + estilos inline + lógica de estado) de referencia para las 17 vistas, modo oscuro y el constructor CRUD de Encuestas. Abrir directamente en un navegador para verlo funcionar (es un solo archivo autocontenido).
- `screenshots/` — una captura por vista (modo claro): dashboard, approvals, expenses, users, manage-reports, reports, categories, policies, customers, products, orders, portfolio, field-tracking, visit-projects, surveys, user-groups, insights.
