
# Handoff: Kapital Control (KC) Rebrand — Mobile App

## Overview
Rebrand of the existing Flutter field-ops app ("BOM" / Business Operations Manager) to **Kapital Control (KC)**. New visual identity (forest green + cream, warm/editorial), new app icon, splash, login, main menu, home/reports, and an added "Registro de gasto" (add-expense) screen — each with a light and dark mode version. All existing field modules (Visitas, Clientes, Ruta, Pedidos, Cartera, Encuestas, Gastos, Productos) are preserved as-is, just restyled.

## About the Design Files
The file in this bundle (`kapital-control-redesign.html`) is a **design reference built in HTML** — a prototype showing the intended look, structure and copy. It is not production code to copy directly. The target codebase is a **Flutter app** (`mobile/lib/...`, Material 3, `flutter_bloc`/Cubit state management, `go_router`). The task is to **recreate these HTML designs as Flutter widgets** inside the existing app structure, reusing its patterns (Cubits, repositories, go_router routes, `ThemeData`/`ColorScheme`) rather than embedding HTML/web views.

## Fidelity
**High-fidelity.** Treat colors, typography, spacing, radii and copy below as final. Small platform-appropriate adjustments (e.g. Material ripple, native date pickers) are expected and fine.

## Design Tokens

### Colors
| Token | Light | Dark |
|---|---|---|
| Primary (forest green) | `#1F4D3A` | — (use as accent chip color only) |
| Primary container / header | `#1F4D3A` | `#1B3327` |
| Background | `#F3EEDF` (screens) / `#FAF6EE` (login/splash) | `#14201B` |
| Card / surface | `#FFFFFB` | `#1E2B24` |
| Card border | `#EFE8D8` | `#2C3D33` |
| Text primary | `#24312B` | `#F3EEDF` |
| Text muted | `#6B7660` / `#8A9384` | `#8FA396` |
| Accent gold | `#C99A3C` (light accent `#DBB65C`) | same, used as primary CTA color in dark mode |
| Info (teal) | `#4A7A8C` | `#7BAFC2` |
| Olive | `#7C8C4A` | `#A8BC7C` |
| Success/green | `#3D7A5C` | `#7FBE9E` |
| Error/terracotta | `#B3452F` | `#D98D74` |
| Ochre (route/surveys) | `#8A6A22` (bg `rgba(201,154,60,0.16)`) | `#DBB65C` (bg `rgba(201,154,60,0.22–0.24)`) |

### Typography
- Headings / UI labels: **Poppins** 600–800
- Body: **Work Sans** 400–600
- Font sizes used: 22px (screen titles), 20px (card titles), 15–16px (buttons/body emphasis), 13–14px (body), 11–12px (labels/meta)

### Radii & shape
- Cards: 16–18px
- Buttons: fully pill (100px / 9999)
- App icon: rounded-square 38px radius (168px tile) — scale proportionally for real icon sizes
- Header bottom curve: 24–32px

### Icon mark
Circular gold ring (2–3px stroke) containing a checkmark, forest bg behind it, "KC" wordmark in Poppins bold below/beside. Used identically on: app icon, splash, login avatar badge. No literal bar-chart/illustration — keep it to the ring+check+wordmark only.

## Screens

### 1. App Icon
Rounded-square (38px radius at 168px reference size), flat forest green `#1F4D3A` background, centered gold ring+check mark, "KC" wordmark below in Poppins 700, letter-spacing ~3px, cream `#FAF6EE`.

### 2. Splash
Full-bleed forest green (`#1F4D3A` light / `#14201B` dark) background. Centered: icon mark (ring+check), "KAPITAL" (Poppins 800, 26px, letter-spacing 4px) over "CONTROL" (Poppins 600, 14px, gold, letter-spacing 6px), tagline "Control total, en el campo" (muted cream), a thin progress bar (gold fill on translucent track), and "Verificando sesión…" caption. Drives from existing `AuthCubit.checkAuthStatus()` flow — same navigation logic as current `SplashPage`, only re-skinned.

### 3. Login
Content is **vertically centered** in the screen (not top-anchored). Order top-to-bottom: icon badge (64px rounded-square, ring+check mark) → "Bienvenido de nuevo" (Poppins 700, 22px) → subhead "Ingresa a tu cuenta de Kapital Control" → Email field (label + pill-cornered input, 14px radius) → Password field (with show/hide eye icon) → primary CTA pill button "Iniciar sesión" (forest bg light / gold bg dark, full width) → divider "O INGRESA CON" → circular biometric button (Face ID / Huella) below the divider.
**Important:** the old "Credenciales de prueba" demo box has been **removed** — replace with real login only, plus the biometric (Face ID / fingerprint) entry point, which should call the platform's local_auth biometric API when available and fall back gracefully when the device has no biometric hardware enrolled.

### 4. Menú principal (Fuerza de Campo)
Header: forest green rounded-bottom panel (32px radius) with "FUERZA DE CAMPO" eyebrow, "Hola, {nombre}" greeting, role subtitle, logout icon button top-right.
Body, **in this exact section order**:
1. **GASTOS** (moved first) — single full-width card: "Legalización de Gastos" tappable row, icon = receipt.
2. **GESTIÓN DE VISITAS** — 2-column grid: Mis Visitas (teal), Clientes (olive), Ruta del día (gold, spans 2 cols).
3. **OPERACIONES DE CAMPO** — 2-column grid: Toma de Pedidos (green), Pago de Cartera (terracotta), Encuestas (ochre, spans 2 cols).
Each module card: white/dark surface, rounded 16px, icon in a tinted 38px rounded-square chip, bold title (13.5px), muted subtitle (11.5px). This maps 1:1 onto the existing `FieldMenuPage` module list and `enabledModules` conditionals — only the visual treatment and the Gastos-first ordering change.

### 5. Inicio / Reportes
Header: forest rounded-bottom panel with "Inicio" title, user name, sync + logout icon buttons.
Body: "REPORTES ACTIVOS" section then "HISTÓRICO" section, each report as a card: title + period, status pill (Enviado=teal, Aprobado=green, top-right), then a 3-column row (Total / Gastos count / Creado date). Floating action pill bottom-right: "+ Nuevo Gasto" (forest bg light / gold bg dark). Maps onto existing `HomePage` + `ReportCard`/`StatusChip` widgets — restyle only, same data shape (`ReportModel`).

### 6. Registro de gasto (new — add-expense "amount/details" step)
Header: forest panel with back arrow, centered title "Nuevo Gasto" + category eyebrow ("🍽 Alimentación"), step pill "Paso 3/4" top-right, thin gold progress bar underneath (75% fill).
Body: receipt thumbnail card (extracted-via-OCR confirmation row with a checkmark), "Monto" field (large bold value + currency chip "COP"), a two-column row for "Fecha" and "Comercio", a "Descripción" textarea-style block, and a policy-compliance notice (dashed gold border, warning icon, muted note). Footer: full-width CTA pill "Continuar".
This corresponds to the existing multi-step `AddExpensePage` flow (`fork → review → category → amount → confirm` in `AddExpenseCubit`/`AddExpenseState`) — specifically restyles the **amount/details** step; the other steps (receipt source picker, OCR review, category grid, confirm) should follow the same visual language (cards, pill CTA, progress header) but were not individually mocked here.

## Dark Mode
Every screen above has a full dark-mode counterpart using the tokens table. Implement via Flutter's existing `AppTheme.darkTheme` / `ColorScheme` (already scaffolded in `app_theme.dart`) rather than manual per-widget branching — swap `AppColors` values to the dark tokens listed above and drive both from `ThemeMode.system` (already wired in `main.dart`).

## Interactions & Behavior
- Login → biometric button triggers device Face ID/Touch ID/fingerprint prompt (e.g. via `local_auth` package) when available; hide/disable the button if the device reports no enrolled biometrics.
- Menu module cards navigate via existing named routes (`visits`, `customers`, `route-suggestion`, `orders`, `portfolio`, `surveys`, home for expenses, `products`).
- Home pull-to-refresh and FAB behavior unchanged from current `HomePage` (report selection bottom sheet when multiple Draft reports exist).
- Add-expense step screen: "Continuar" advances `AddExpenseCubit` to the next step; back arrow calls `cubit.previousStep()` / pops.

## Assets
No external image assets used — the app icon and marks are built from simple vector shapes (circle, ring, checkmark) and can be exported as an actual icon asset (e.g. via Flutter's `flutter_launcher_icons` from an SVG/PNG built to this same 168×168 spec) plus splash via `flutter_native_splash`.

## Files
- `kapital-control-redesign.html` — the full HTML design reference (open in a browser) covering all screens described above, light and dark.
