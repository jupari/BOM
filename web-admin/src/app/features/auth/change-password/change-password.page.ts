import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { catchError, finalize, throwError } from 'rxjs';
import { AuthService } from '../../../core/auth/auth.service';

@Component({
  selector: 'app-change-password',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, MatSnackBarModule],
  templateUrl: './change-password.page.html'
})
export class ChangePasswordPage {
  form: FormGroup;
  private loadingSignal = signal(false);
  private errorSignal = signal<string | null>(null);

  loading = this.loadingSignal.asReadonly();
  error = this.errorSignal.asReadonly();

  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private router: Router,
    private snackBar: MatSnackBar
  ) {
    this.form = this.fb.group({
      currentPassword: ['', [Validators.required]],
      newPassword: ['', [Validators.required, Validators.minLength(8)]],
      confirmPassword: ['', [Validators.required]]
    });
  }

  submit() {
    if (this.form.invalid || this.loading()) return;

    const { currentPassword, newPassword, confirmPassword } = this.form.value;
    if (newPassword !== confirmPassword) {
      this.errorSignal.set('Las contraseñas no coinciden');
      return;
    }

    this.loadingSignal.set(true);
    this.errorSignal.set(null);

    this.authService
      .changePassword(currentPassword, newPassword)
      .pipe(
        finalize(() => this.loadingSignal.set(false)),
        catchError(error => {
          const errorMessage = error.error?.error || 'No se pudo cambiar la contraseña';
          this.errorSignal.set(errorMessage);
          return throwError(() => error);
        })
      )
      .subscribe({
        next: (outcome) => {
          try {
            if (outcome.kind === 'success') {
              this.authService.setAuthTokens(outcome.response);
            }
            const role = this.authService.userRole();
            console.log('[ChangePassword] success, role:', role, 'outcome.kind:', outcome.kind);
            this.snackBar.open('Contraseña actualizada', 'Ok', { duration: 3000 });
            if (role === 'ADMIN' || role === 'APPROVER') {
              this.router.navigate(['/dashboard']).then(ok => {
                console.log('[ChangePassword] navigate result:', ok);
                if (!ok) {
                  this.errorSignal.set('No se pudo redirigir al panel. Recarga la página.');
                }
              });
            } else {
              this.authService.logout();
            }
          } catch (err) {
            console.error('[ChangePassword] error in next handler:', err);
            this.errorSignal.set('Error inesperado al procesar la respuesta.');
          }
        },
        error: (err) => {
          console.error('[ChangePassword] observable error:', err);
        }
      });
  }
}
