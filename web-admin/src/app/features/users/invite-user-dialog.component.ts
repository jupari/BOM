import { Component, inject, signal, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatSnackBar } from '@angular/material/snack-bar';
import { UsersService } from './users.service';

@Component({
  selector: 'app-invite-user-dialog',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './invite-user-dialog.component.html',
})
export class InviteUserDialogComponent {
  private usersService = inject(UsersService);
  private fb = inject(FormBuilder);
  private snackBar = inject(MatSnackBar);

  @Output() closed = new EventEmitter<boolean>();

  saving = signal(false);

  inviteForm: FormGroup = this.fb.group({
    name: ['', [Validators.required, Validators.minLength(3)]],
    email: ['', [Validators.required, Validators.email]],
    role: ['Employee', Validators.required],
  });

  invite() {
    if (this.inviteForm.invalid) return;
    this.saving.set(true);

    this.usersService.inviteUser(this.inviteForm.value).subscribe({
      next: () => {
        this.saving.set(false);
        this.closed.emit(true);
      },
      error: (error) => {
        this.saving.set(false);
        console.error('Error inviting user:', error);
        this.snackBar.open('Error al enviar invitación', 'Cerrar', { duration: 5000 });
      },
    });
  }

  cancel() {
    this.closed.emit(false);
  }
}
