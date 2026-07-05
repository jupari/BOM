import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { firstValueFrom } from 'rxjs';
import { MatIconModule } from '@angular/material/icon';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { UserGroupsService, UserGroupDto } from './user-groups.service';
import { UsersService, User } from '../users/users.service';

@Component({
  selector: 'app-user-groups',
  standalone: true,
  imports: [
    CommonModule, FormsModule, ReactiveFormsModule, DatePipe,
    MatIconModule, MatSnackBarModule, MatProgressSpinnerModule,
  ],
  templateUrl: './user-groups.page.html',
})
export class UserGroupsPage implements OnInit {
  private svc = inject(UserGroupsService);
  private usersService = inject(UsersService);
  private snackBar = inject(MatSnackBar);
  private fb = inject(FormBuilder);

  groups = signal<UserGroupDto[]>([]);
  users = signal<User[]>([]);
  loading = signal(false);
  showForm = signal(false);
  editingGroupId: string | null = null;
  selectedUserIds = new Set<string>();

  form = this.fb.group({
    name: ['', Validators.required],
    description: [''],
  });

  async ngOnInit() {
    await Promise.all([this.load(), this.loadUsers()]);
  }

  async load() {
    this.loading.set(true);
    try {
      const result = await firstValueFrom(this.svc.getGroups());
      this.groups.set(result.items);
    } catch {
      this.snackBar.open('Error cargando grupos', 'Cerrar', { duration: 3000 });
    } finally {
      this.loading.set(false);
    }
  }

  async loadUsers() {
    try {
      const result = await firstValueFrom(this.usersService.getUsers(1, 200));
      this.users.set(result.items.filter(u => u.isActive));
    } catch {
      this.snackBar.open('Error cargando usuarios', 'Cerrar', { duration: 3000 });
    }
  }

  toggleUser(userId: string) {
    if (this.selectedUserIds.has(userId)) {
      this.selectedUserIds.delete(userId);
    } else {
      this.selectedUserIds.add(userId);
    }
  }

  openCreateForm() {
    this.editingGroupId = null;
    this.form.reset({ name: '', description: '' });
    this.selectedUserIds = new Set();
    this.showForm.set(true);
  }

  openEditForm(group: UserGroupDto) {
    this.editingGroupId = group.id;
    this.form.reset({ name: group.name, description: group.description ?? '' });
    this.selectedUserIds = new Set(group.members.map(m => m.userId));
    this.showForm.set(true);
  }

  cancelForm() {
    this.showForm.set(false);
    this.editingGroupId = null;
  }

  async saveGroup() {
    if (this.form.invalid) return;
    const v = this.form.value;
    const payload = {
      name: v.name!,
      description: v.description || undefined,
      userIds: Array.from(this.selectedUserIds),
    };

    this.loading.set(true);
    try {
      if (this.editingGroupId) {
        await firstValueFrom(this.svc.updateGroup(this.editingGroupId, payload));
        this.snackBar.open('Grupo actualizado', 'Cerrar', { duration: 3000 });
      } else {
        await firstValueFrom(this.svc.createGroup(payload));
        this.snackBar.open('Grupo creado', 'Cerrar', { duration: 3000 });
      }
      this.showForm.set(false);
      this.editingGroupId = null;
      await this.load();
    } catch {
      this.snackBar.open('Error guardando el grupo', 'Cerrar', { duration: 3000 });
    } finally {
      this.loading.set(false);
    }
  }

  async deleteGroup(group: UserGroupDto) {
    if (!confirm(`¿Eliminar el grupo "${group.name}"?`)) return;
    this.loading.set(true);
    try {
      await firstValueFrom(this.svc.deleteGroup(group.id));
      this.snackBar.open('Grupo eliminado', 'Cerrar', { duration: 3000 });
      await this.load();
    } catch {
      this.snackBar.open('Error eliminando el grupo', 'Cerrar', { duration: 3000 });
    } finally {
      this.loading.set(false);
    }
  }
}
