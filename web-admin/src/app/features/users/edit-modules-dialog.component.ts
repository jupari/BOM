import { Component, inject, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatSnackBar } from '@angular/material/snack-bar';
import { APP_MODULES, User, UsersService } from './users.service';

@Component({
  selector: 'app-edit-modules-dialog',
  standalone: true,
  imports: [
    CommonModule,
    MatDialogModule,
    MatCheckboxModule,
    MatButtonModule,
    MatIconModule
  ],
  template: `
    <div class="dialog-container">
      <h2 mat-dialog-title>Módulos de {{ data.user.name }}</h2>

      <mat-dialog-content>
        <div class="modules-list">
          @for (module of modules; track module.value) {
            <mat-checkbox
              [checked]="selected.has(module.value)"
              (change)="toggle(module.value)"
            >
              {{ module.label }}
            </mat-checkbox>
          }
        </div>
      </mat-dialog-content>

      <mat-dialog-actions align="end">
        <button mat-button (click)="cancel()">Cancelar</button>
        <button
          mat-raised-button
          color="primary"
          (click)="save()"
          [disabled]="loading()"
        >
          <span *ngIf="!loading()">Guardar</span>
          <span *ngIf="loading()">Guardando...</span>
        </button>
      </mat-dialog-actions>
    </div>
  `,
  styles: [`
    .dialog-container {
      min-width: 360px;
    }

    .modules-list {
      display: flex;
      flex-direction: column;
      gap: 12px;
      margin-top: 16px;
    }

    mat-dialog-actions {
      padding: 16px 0 0 0;
      gap: 8px;
    }
  `]
})
export class EditModulesDialogComponent {
  private usersService = inject(UsersService);
  private snackBar = inject(MatSnackBar);
  private dialogRef = inject(MatDialogRef<EditModulesDialogComponent>);

  modules = APP_MODULES;
  selected: Set<string>;
  loading = () => this.loadingState;
  private loadingState = false;

  constructor(@Inject(MAT_DIALOG_DATA) public data: { user: User }) {
    this.selected = new Set(data.user.enabledModules ?? []);
  }

  toggle(value: string) {
    if (this.selected.has(value)) {
      this.selected.delete(value);
    } else {
      this.selected.add(value);
    }
  }

  save() {
    this.loadingState = true;
    this.usersService.updateUserModules(this.data.user.id, Array.from(this.selected)).subscribe({
      next: (updated) => {
        this.loadingState = false;
        this.dialogRef.close(updated);
      },
      error: (error) => {
        console.error('Error updating modules:', error);
        this.loadingState = false;
        this.snackBar.open('Error al actualizar módulos', 'Cerrar', { duration: 5000 });
      }
    });
  }

  cancel() {
    this.dialogRef.close(null);
  }
}
