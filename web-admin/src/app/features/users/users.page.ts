import { Component, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { PageEvent } from '@angular/material/paginator';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatDialog } from '@angular/material/dialog';
import { UsersService, User, APP_MODULES } from './users.service';
import { InviteUserDialogComponent } from './invite-user-dialog.component';
import { EditModulesDialogComponent } from './edit-modules-dialog.component';

@Component({
  selector: 'app-users',
  standalone: true,
  imports: [
    CommonModule,
    InviteUserDialogComponent
  ],
  templateUrl: './users.page.html'
})
export class UsersPage {
  Math = Math;

  private usersService = inject(UsersService);
  private snackBar = inject(MatSnackBar);
  private dialog = inject(MatDialog);

  private usersSignal = signal<User[]>([]);
  private loadingSignal = signal(false);
  private showInviteDialogSignal = signal(false);

  users = this.usersSignal.asReadonly();
  loading = this.loadingSignal.asReadonly();
  showInviteDialog = this.showInviteDialogSignal.asReadonly();

  displayedColumns = ['name', 'email', 'role', 'isActive', 'createdAt', 'modules', 'actions'];

  appModules = APP_MODULES;

  pageIndex = signal(0);
  pageSize = signal(25);
  totalElements = signal(0);

  roles = [
    { value: 'Employee', label: 'Empleado' },
    { value: 'Approver', label: 'Aprobador' },
    { value: 'Admin', label: 'Administrador' },
    { value: 'FieldAgent', label: 'Vendedor / Asesor' }
  ];

  constructor() {
    this.loadUsers();
  }

  loadUsers() {
    this.loadingSignal.set(true);
    this.usersService.getUsers(this.pageIndex() + 1, this.pageSize()).subscribe({
      next: (response) => {
        this.usersSignal.set(response.items);
        this.totalElements.set(response.totalCount);
        this.loadingSignal.set(false);
      },
      error: (error) => {
        console.error('Error loading users:', error);
        this.snackBar.open('Error al cargar usuarios', 'Cerrar', { duration: 5000 });
        this.loadingSignal.set(false);
      }
    });
  }

  onPageChange(event: PageEvent) {
    this.pageIndex.set(event.pageIndex);
    this.pageSize.set(event.pageSize);
    this.loadUsers();
  }

  previousPage() {
    if (this.pageIndex() > 0) {
      this.pageIndex.update(i => i - 1);
      this.loadUsers();
    }
  }

  nextPage() {
    if ((this.pageIndex() + 1) * this.pageSize() < this.totalElements()) {
      this.pageIndex.update(i => i + 1);
      this.loadUsers();
    }
  }

  firstPage() {
    this.pageIndex.set(0);
    this.loadUsers();
  }

  lastPage() {
    const lastPageIndex = Math.ceil(this.totalElements() / this.pageSize()) - 1;
    this.pageIndex.set(lastPageIndex);
    this.loadUsers();
  }

  changePageSize(newPageSize: number) {
    this.pageSize.set(newPageSize);
    this.pageIndex.set(0);
    this.loadUsers();
  }

  updateRole(user: User, newRole: string) {
    this.usersService.updateUserRole(user.id, newRole).subscribe({
      next: (updated) => {
        const index = this.users().findIndex(u => u.id === updated.id);
        if (index >= 0) {
          const updated_users = [...this.users()];
          updated_users[index] = updated;
          this.usersSignal.set(updated_users);
        }
        this.snackBar.open('Rol actualizado', 'Ok', { duration: 3000 });
      },
      error: (error) => {
        console.error('Error updating role:', error);
        this.snackBar.open('Error al actualizar rol', 'Cerrar', { duration: 5000 });
      }
    });
  }

  toggleStatus(user: User) {
    const action = user.isActive ? 'deactivateUser' : 'activateUser';
    const service = user.isActive ? this.usersService.deactivateUser(user.id) : this.usersService.activateUser(user.id);

    service.subscribe({
      next: (updated) => {
        const index = this.users().findIndex(u => u.id === updated.id);
        if (index >= 0) {
          const updated_users = [...this.users()];
          updated_users[index] = updated;
          this.usersSignal.set(updated_users);
        }
        const msg = user.isActive ? 'Usuario desactivado' : 'Usuario activado';
        this.snackBar.open(msg, 'Ok', { duration: 3000 });
      },
      error: (error) => {
        console.error('Error toggling status:', error);
        this.snackBar.open('Error al cambiar estado', 'Cerrar', { duration: 5000 });
      }
    });
  }

  moduleLabels(user: User): string {
    if (!user.enabledModules || user.enabledModules.length === 0) {
      return 'Ninguno';
    }
    return user.enabledModules
      .map(value => this.appModules.find(m => m.value === value)?.label ?? value)
      .join(', ');
  }

  openEditModulesDialog(user: User) {
    this.dialog.open(EditModulesDialogComponent, {
      width: '400px',
      data: { user }
    }).afterClosed().subscribe((updated: User | null) => {
      if (updated) {
        const index = this.users().findIndex(u => u.id === updated.id);
        if (index >= 0) {
          const updated_users = [...this.users()];
          updated_users[index] = updated;
          this.usersSignal.set(updated_users);
        }
        this.snackBar.open('Módulos actualizados', 'Ok', { duration: 3000 });
      }
    });
  }

  resetDevice(user: User) {
    if (!confirm(`¿Desvincular el dispositivo móvil de ${user.name}? Deberá volver a verificarse por email en su próximo inicio de sesión.`)) {
      return;
    }

    this.usersService.resetDevice(user.id).subscribe({
      next: () => {
        this.snackBar.open('Dispositivo desvinculado', 'Ok', { duration: 3000 });
      },
      error: () => {
        this.snackBar.open('Error al desvincular el dispositivo', 'Cerrar', { duration: 5000 });
      }
    });
  }

  resetPassword(user: User) {
    if (!confirm(`¿Restablecer la contraseña de ${user.name}? Se le enviará una contraseña temporal por email.`)) {
      return;
    }

    this.usersService.resetPassword(user.id).subscribe({
      next: () => {
        this.snackBar.open('Contraseña restablecida y enviada por email', 'Ok', { duration: 3000 });
      },
      error: () => {
        this.snackBar.open('Error al restablecer la contraseña', 'Cerrar', { duration: 5000 });
      }
    });
  }

  openInviteDialog() {
    this.showInviteDialogSignal.set(true);
  }

  onInviteDialogClosed(sent: boolean) {
    this.showInviteDialogSignal.set(false);
    if (sent) {
      this.snackBar.open('Invitación enviada exitosamente', 'Ok', { duration: 3000 });
      this.pageIndex.set(0);
      this.loadUsers();
    }
  }
}
