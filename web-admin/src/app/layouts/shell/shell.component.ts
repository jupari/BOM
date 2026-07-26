import { Component, signal, computed, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterOutlet, RouterModule, Router, NavigationEnd } from '@angular/router';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatListModule } from '@angular/material/list';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatBadgeModule } from '@angular/material/badge';
import { MatDividerModule } from '@angular/material/divider';
import { toSignal } from '@angular/core/rxjs-interop';
import { filter, map, startWith } from 'rxjs';
import { AuthService } from '../../core/auth/auth.service';
import { SignalRService } from '../../core/signalr/signalr.service';

interface NavItem {
  type: 'item';
  label: string;
  route: string;
  icon: string;
  roles: string[];
  exact?: boolean;
}

interface NavGroup {
  type: 'group';
  label: string;
  icon: string;
  roles: string[];
  children: NavItem[];
}

type NavEntry = NavItem | NavGroup;

@Component({
  selector: 'app-shell',
  standalone: true,
  imports: [
    CommonModule,
    RouterOutlet,
    RouterModule,
    MatToolbarModule,
    MatListModule,
    MatIconModule,
    MatButtonModule,
    MatBadgeModule,
    MatDividerModule
  ],
  templateUrl: './shell.component.html'
})
export class ShellComponent {
  private sidenavOpenSignal = signal(true);
  private pendingCountSignal = signal(0);
  private userMenuOpenSignal = signal(false);
  private expandedGroupsSignal = signal<Record<string, boolean>>({ 'Gastos': false });
  private darkModeSignal = signal(this.loadDarkModeSetting());

  sidenavOpen = this.sidenavOpenSignal.asReadonly();
  pendingCount = this.pendingCountSignal.asReadonly();
  userMenuOpen = this.userMenuOpenSignal.asReadonly();
  expandedGroups = this.expandedGroupsSignal.asReadonly();
  darkMode = this.darkModeSignal.asReadonly();

  private router = inject(Router);

  private currentUrl = toSignal(
    this.router.events.pipe(
      filter(e => e instanceof NavigationEnd),
      map(() => this.router.url),
      startWith(this.router.url)
    )
  );

  navEntries: NavEntry[] = [
    {
      type: 'group',
      label: 'Clientes',
      icon: 'contacts',
      roles: ['ADMIN', 'APPROVER'],
      children: [
        { type: 'item', label: 'Clientes',        route: '/dashboard/customers',      icon: 'contacts',    roles: ['ADMIN', 'APPROVER'] },
        { type: 'item', label: 'Tipos de Cliente', route: '/dashboard/customer-types', icon: 'sell',        roles: ['ADMIN'] },
      ]
    },
    {
      type: 'group',
      label: 'Fuerza de Ventas',
      icon: 'storefront',
      roles: ['ADMIN', 'APPROVER'],
      children: [
        { type: 'item', label: 'Vendedores', route: '/dashboard/field-agents', icon: 'badge',                  roles: ['ADMIN', 'APPROVER'] },
        { type: 'item', label: 'Productos', route: '/dashboard/products', icon: 'inventory_2',            roles: ['ADMIN'] },
        { type: 'item', label: 'Pedidos',   route: '/dashboard/orders',   icon: 'shopping_bag',           roles: ['ADMIN', 'APPROVER'] },
        { type: 'item', label: 'Cartera',   route: '/dashboard/portfolio', icon: 'account_balance_wallet', roles: ['ADMIN', 'APPROVER'] },
      ]
    },
    {
      type: 'group',
      label: 'Gastos',
      icon: 'receipt_long',
      roles: ['EMPLOYEE', 'APPROVER', 'ADMIN'],
      children: [
        { type: 'item', label: 'Aprobaciones',        route: '/dashboard/approvals',      icon: 'approval',        roles: ['APPROVER', 'ADMIN'] },
        { type: 'item', label: 'Gastos',              route: '/dashboard/expenses',       icon: 'receipt_long',    roles: ['EMPLOYEE', 'APPROVER', 'ADMIN'] },
        { type: 'item', label: 'Gestión de Reportes', route: '/dashboard/manage-reports', icon: 'folder_special',  roles: ['APPROVER', 'ADMIN'] },
        { type: 'item', label: 'Reportes',            route: '/dashboard/reports',        icon: 'assessment',      roles: ['APPROVER', 'ADMIN'] },
        { type: 'item', label: 'Categorías',          route: '/dashboard/categories',     icon: 'label',           roles: ['ADMIN'] },
        { type: 'item', label: 'Políticas',           route: '/dashboard/policies',       icon: 'policy',          roles: ['ADMIN'] },
      ]
    },
    {
      type: 'group',
      label: 'Seguimiento',
      icon: 'location_on',
      roles: ['ADMIN', 'APPROVER'],
      children: [
        { type: 'item', label: 'Seguimiento Campo',   route: '/dashboard/field-tracking', icon: 'location_on',           roles: ['ADMIN', 'APPROVER'] },
        { type: 'item', label: 'Proyectos de Visita', route: '/dashboard/visit-projects', icon: 'assignment_turned_in', roles: ['ADMIN', 'APPROVER'] },
      ]
    },
    {
      type: 'group',
      label: 'Encuestas',
      icon: 'assignment',
      roles: ['ADMIN', 'APPROVER'],
      children: [
        { type: 'item', label: 'Encuestas',          route: '/dashboard/surveys',     icon: 'assignment', roles: ['ADMIN', 'APPROVER'] },
        { type: 'item', label: 'Grupos de Usuarios', route: '/dashboard/user-groups', icon: 'groups',     roles: ['ADMIN', 'APPROVER'] },
      ]
    },
    { type: 'item', label: 'Insights IA', route: '/dashboard/insights', icon: 'psychology', roles: ['ADMIN', 'APPROVER'] },
    {
      type: 'group',
      label: 'Seguridad',
      icon: 'security',
      roles: ['ADMIN'],
      children: [
        { type: 'item', label: 'Usuarios',               route: '/dashboard/users',             icon: 'people',               roles: ['ADMIN'] },
        { type: 'item', label: 'Permisos de Roles',      route: '/dashboard/role-permissions',  icon: 'admin_panel_settings', roles: ['ADMIN'] },
        { type: 'item', label: 'Política de Seguridad',  route: '/dashboard/security-policy',   icon: 'gpp_good',             roles: ['ADMIN'] },
        { type: 'item', label: 'Auditoría',              route: '/dashboard/audit-logs',        icon: 'history',              roles: ['ADMIN'] },
      ]
    },
  ];

  signalrService = inject(SignalRService);
  signalrConnected = computed(() => this.signalrService.connected());

  constructor(public authService: AuthService) {
    // Apply dark mode on init
    if (this.darkModeSignal()) {
      document.documentElement.classList.add('dark');
    }
  }

  filteredNavEntries = computed(() =>
    this.navEntries
      .filter(entry => {
        if (entry.type === 'item') return this.authService.hasRole(entry.roles);
        return entry.children.some(child => this.authService.hasRole(child.roles));
      })
      .map(entry => {
        if (entry.type === 'group') {
          return { ...entry, children: entry.children.filter(c => this.authService.hasRole(c.roles)) };
        }
        return entry;
      })
  );

  isGroupExpanded(label: string): boolean {
    return this.expandedGroups()[label] ?? false;
  }

  isGroupActive(entry: NavEntry): boolean {
    if (entry.type !== 'group') return false;
    const url = this.currentUrl() ?? '';
    return entry.children.some(child => url.startsWith(child.route));
  }

  toggleGroup(label: string) {
    this.expandedGroupsSignal.update(g => {
      const willOpen = !g[label];
      // Accordion behavior: only one group open at a time to avoid clutter
      if (!willOpen) return { ...g, [label]: false };
      return { [label]: true };
    });
  }

  toggleSidenav() {
    this.sidenavOpenSignal.update(val => !val);
  }

  toggleUserMenu() {
    this.userMenuOpenSignal.update(val => !val);
  }

  closeUserMenu() {
    this.userMenuOpenSignal.set(false);
  }

  logout() {
    this.authService.logout();
  }

  toggleDarkMode() {
    this.darkModeSignal.update(val => !val);
    const isDark = this.darkModeSignal();
    if (isDark) {
      document.documentElement.classList.add('dark');
    } else {
      document.documentElement.classList.remove('dark');
    }
    localStorage.setItem('darkMode', isDark ? 'true' : 'false');
  }

  private loadDarkModeSetting(): boolean {
    if (typeof window === 'undefined') return false;
    const saved = localStorage.getItem('darkMode');
    if (saved !== null) return saved === 'true';
    // Check system preference
    return window.matchMedia('(prefers-color-scheme: dark)').matches;
  }
}
