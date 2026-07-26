import { Routes } from '@angular/router';
import { authGuard, noAuthGuard, roleGuard } from './core/auth/auth.guard';

export const routes: Routes = [
  {
    path: 'auth/change-password',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/auth/change-password/change-password.page').then(m => m.ChangePasswordPage)
  },
  {
    path: 'splash',
    loadComponent: () =>
      import('./features/auth/splash/splash.page').then(m => m.SplashPage)
  },
  {
    path: 'auth',
    canActivate: [noAuthGuard],
    children: [
      {
        path: 'login',
        loadComponent: () =>
          import('./features/auth/login/login.page').then(m => m.LoginPage)
      },
      {
        path: '',
        redirectTo: 'login',
        pathMatch: 'full'
      }
    ]
  },
  {
    path: 'dashboard',
    canActivate: [authGuard, roleGuard(['APPROVER', 'ADMIN'])],
    loadComponent: () =>
      import('./layouts/shell/shell.component').then(m => m.ShellComponent),
    children: [
      {
        path: '',
        loadComponent: () =>
          import('./features/dashboard/dashboard.page').then(m => m.DashboardPage)
      },
      {
        path: 'approvals',
        loadComponent: () =>
          import('./features/approvals/approvals.page').then(m => m.ApprovalsPage)
      },
      {
        path: 'expenses',
        loadComponent: () =>
          import('./features/expenses/expenses.page').then(m => m.ExpensesPage)
      },
      {
        path: 'reports',
        loadComponent: () =>
          import('./features/reports/reports.page').then(m => m.ReportsPage)
      },
      {
        path: 'manage-reports',
        canActivate: [roleGuard(['ADMIN', 'APPROVER'])],
        loadComponent: () =>
          import('./features/expenses/manage-reports.page').then(m => m.ManageReportsPage)
      },
      {
        path: 'policies',
        canActivate: [roleGuard(['ADMIN'])],
        loadComponent: () =>
          import('./features/policies/policies.page').then(m => m.PoliciesPage)
      },
      {
        path: 'categories',
        canActivate: [roleGuard(['ADMIN'])],
        loadComponent: () =>
          import('./features/categories/categories.page').then(m => m.CategoriesPage)
      },
      {
        path: 'field-agents',
        canActivate: [roleGuard(['ADMIN', 'APPROVER'])],
        loadComponent: () =>
          import('./features/field-agents/field-agents.page').then(m => m.FieldAgentsPage)
      },
      {
        path: 'customer-types',
        canActivate: [roleGuard(['ADMIN'])],
        loadComponent: () =>
          import('./features/customer-types/customer-types.page').then(m => m.CustomerTypesPage)
      },
      {
        path: 'users',
        canActivate: [roleGuard(['ADMIN'])],
        loadComponent: () =>
          import('./features/users/users.page').then(m => m.UsersPage)
      },
      {
        path: 'security-policy',
        canActivate: [roleGuard(['ADMIN'])],
        loadComponent: () =>
          import('./features/security-policy/security-policy.page').then(m => m.SecurityPolicyPage)
      },
      {
        path: 'audit-logs',
        canActivate: [roleGuard(['ADMIN'])],
        loadComponent: () =>
          import('./features/audit-logs/audit-logs.page').then(m => m.AuditLogsPage)
      },
      {
        path: 'role-permissions',
        canActivate: [roleGuard(['ADMIN'])],
        loadComponent: () =>
          import('./features/role-permissions/role-permissions.page').then(m => m.RolePermissionsPage)
      },
      {
        path: 'customers',
        canActivate: [roleGuard(['ADMIN', 'APPROVER'])],
        loadComponent: () =>
          import('./features/customers/customers.page').then(m => m.CustomersPage)
      },
      {
        path: 'products',
        canActivate: [roleGuard(['ADMIN'])],
        loadComponent: () =>
          import('./features/products/products.page').then(m => m.ProductsPage)
      },
      {
        path: 'field-tracking',
        canActivate: [roleGuard(['ADMIN', 'APPROVER'])],
        loadComponent: () =>
          import('./features/field-tracking/field-tracking.page').then(m => m.FieldTrackingPage)
      },
      {
        path: 'visit-projects',
        canActivate: [roleGuard(['ADMIN', 'APPROVER'])],
        loadComponent: () =>
          import('./features/visit-projects/visit-projects.page').then(m => m.VisitProjectsPage)
      },
      {
        path: 'orders',
        canActivate: [roleGuard(['ADMIN', 'APPROVER'])],
        loadComponent: () =>
          import('./features/orders/orders.page').then(m => m.OrdersPage)
      },
      {
        path: 'portfolio',
        canActivate: [roleGuard(['ADMIN', 'APPROVER'])],
        loadComponent: () =>
          import('./features/portfolio/portfolio.page').then(m => m.PortfolioPage)
      },
      {
        path: 'surveys',
        canActivate: [roleGuard(['ADMIN', 'APPROVER'])],
        loadComponent: () =>
          import('./features/surveys/surveys.page').then(m => m.SurveysPage)
      },
      {
        path: 'user-groups',
        canActivate: [roleGuard(['ADMIN', 'APPROVER'])],
        loadComponent: () =>
          import('./features/user-groups/user-groups.page').then(m => m.UserGroupsPage)
      },
      {
        path: 'insights',
        canActivate: [roleGuard(['ADMIN', 'APPROVER'])],
        loadComponent: () =>
          import('./features/insights/insights.page').then(m => m.InsightsPage)
      }
    ]
  },
  {
    path: 'auth/forbidden',
    loadComponent: () =>
      import('./features/auth/forbidden/forbidden.page').then(m => m.ForbiddenPage)
  },
  {
    path: '',
    redirectTo: 'splash',
    pathMatch: 'full'
  },
  {
    path: '**',
    redirectTo: 'dashboard'
  }
];
