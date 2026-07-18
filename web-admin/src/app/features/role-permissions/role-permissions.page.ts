import { Component, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { RolePermissionsService, RolePermissionDto } from './role-permissions.service';

interface SectionItem {
  key: string;
  label: string;
  icon: string;
}

interface SectionGroup {
  label: string;
  icon: string;
  items: SectionItem[];
}

const SECTION_GROUPS: SectionGroup[] = [
  {
    label: 'General',
    icon: 'grid_view',
    items: [
      { key: 'dashboard', label: 'Dashboard', icon: 'dashboard' },
    ]
  },
  {
    label: 'Legalización de Gastos',
    icon: 'receipt_long',
    items: [
      { key: 'approvals',      label: 'Aprobaciones',         icon: 'approval' },
      { key: 'expenses',       label: 'Gastos',               icon: 'receipt_long' },
      { key: 'manage-reports', label: 'Gestión de Reportes',  icon: 'folder_special' },
      { key: 'reports',        label: 'Reportes',             icon: 'assessment' },
      { key: 'categories',     label: 'Categorías',           icon: 'label' },
      { key: 'policies',       label: 'Políticas de Gastos',  icon: 'policy' },
    ]
  },
  {
    label: 'Seguridad',
    icon: 'security',
    items: [
      { key: 'users',             label: 'Usuarios',               icon: 'people' },
      { key: 'role-permissions',  label: 'Permisos de Roles',      icon: 'admin_panel_settings' },
      { key: 'security-policy',   label: 'Política de Seguridad',  icon: 'gpp_good' },
      { key: 'audit-logs',        label: 'Auditoría',              icon: 'history' },
    ]
  },
  {
    label: 'CRM',
    icon: 'contacts',
    items: [
      { key: 'customers', label: 'Clientes', icon: 'contacts' },
    ]
  },
  {
    label: 'Fuerza de Ventas',
    icon: 'storefront',
    items: [
      { key: 'products',  label: 'Productos', icon: 'inventory_2' },
      { key: 'orders',    label: 'Pedidos',   icon: 'shopping_bag' },
      { key: 'portfolio', label: 'Cartera',   icon: 'account_balance_wallet' },
    ]
  },
  {
    label: 'Seguimiento de Campo',
    icon: 'location_on',
    items: [
      { key: 'field-tracking',  label: 'Seguimiento de Campo',   icon: 'location_on' },
      { key: 'visit-projects',  label: 'Proyectos de Visita',    icon: 'assignment_turned_in' },
    ]
  },
  {
    label: 'Encuestas',
    icon: 'assignment',
    items: [
      { key: 'surveys',     label: 'Encuestas',          icon: 'assignment' },
      { key: 'user-groups', label: 'Grupos de Usuarios', icon: 'groups' },
    ]
  },
  {
    label: 'Otras Secciones',
    icon: 'more_horiz',
    items: [
      { key: 'insights', label: 'Insights IA', icon: 'psychology' },
    ]
  },
];

interface RoleConfig {
  key: string;
  label: string;
  color: string;
  bg: string;
  ring: string;
  dot: string;
}

const ROLE_CONFIG: RoleConfig[] = [
  { key: 'Admin',      label: 'Administrador',   color: 'text-violet-700', bg: 'bg-violet-50',  ring: 'ring-violet-200',  dot: 'bg-violet-500' },
  { key: 'Approver',   label: 'Aprobador',       color: 'text-blue-700',   bg: 'bg-blue-50',    ring: 'ring-blue-200',    dot: 'bg-blue-500'   },
  { key: 'Employee',   label: 'Empleado',        color: 'text-emerald-700',bg: 'bg-emerald-50', ring: 'ring-emerald-200', dot: 'bg-emerald-500'},
  { key: 'FieldAgent', label: 'Agente de Campo', color: 'text-amber-700',  bg: 'bg-amber-50',   ring: 'ring-amber-200',   dot: 'bg-amber-500'  },
];

const ALL_SECTIONS = SECTION_GROUPS.flatMap(g => g.items.map(i => i.key));

@Component({
  selector: 'app-role-permissions',
  standalone: true,
  imports: [CommonModule, MatSnackBarModule],
  templateUrl: './role-permissions.page.html'
})
export class RolePermissionsPage implements OnInit {
  readonly roles = ROLE_CONFIG;
  readonly groups = SECTION_GROUPS;

  private permissionsSignal = signal<RolePermissionDto[]>([]);
  private loadingSignal = signal(true);
  private savingSignal = signal<string | null>(null);

  loading = this.loadingSignal.asReadonly();
  saving  = this.savingSignal.asReadonly();

  constructor(private svc: RolePermissionsService, private snackBar: MatSnackBar) {}

  ngOnInit() {
    this.svc.getAll().subscribe({
      next: res => {
        this.permissionsSignal.set(res.permissions);
        this.loadingSignal.set(false);
      },
      error: () => {
        this.loadingSignal.set(false);
        this.snackBar.open('Error al cargar los permisos', 'Ok', { duration: 3000 });
      }
    });
  }

  isEnabled(role: string, section: string): boolean {
    return this.permissionsSignal().find(x => x.role === role && x.section === section)?.isEnabled ?? false;
  }

  isSaving(role: string, section: string): boolean {
    return this.saving() === `${role}_${section}`;
  }

  enabledCount(role: string): number {
    return this.permissionsSignal().filter(x => x.role === role && x.isEnabled).length;
  }

  totalSections(): number {
    return ALL_SECTIONS.length;
  }

  toggle(role: string, section: string) {
    if (this.saving() !== null) return;
    const current = this.isEnabled(role, section);
    const next = !current;

    this.permissionsSignal.update(list => {
      const idx = list.findIndex(x => x.role === role && x.section === section);
      if (idx >= 0) {
        const updated = [...list];
        updated[idx] = { ...updated[idx], isEnabled: next };
        return updated;
      }
      return [...list, { role, section, isEnabled: next }];
    });

    this.savingSignal.set(`${role}_${section}`);
    this.svc.update({ role, section, isEnabled: next }).subscribe({
      next: () => this.savingSignal.set(null),
      error: () => {
        this.permissionsSignal.update(list => {
          const idx = list.findIndex(x => x.role === role && x.section === section);
          if (idx >= 0) {
            const updated = [...list];
            updated[idx] = { ...updated[idx], isEnabled: current };
            return updated;
          }
          return list;
        });
        this.savingSignal.set(null);
        this.snackBar.open('Error al actualizar el permiso', 'Ok', { duration: 3000 });
      }
    });
  }
}
