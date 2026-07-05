import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { AuthService } from '../../../core/auth/auth.service';
import { catchError, finalize, throwError } from 'rxjs';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatSnackBarModule
  ],
  templateUrl: './login.page.html'
})
export class LoginPage {
  loginForm: FormGroup;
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
    this.loginForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(8)]]
    });
  }

  login() {
    if (this.loginForm.invalid) {
      return;
    }

    this.loadingSignal.set(true);
    this.errorSignal.set(null);

    const { email, password } = this.loginForm.value;

    this.authService
      .login({ email, password })
      .pipe(
        finalize(() => this.loadingSignal.set(false)),
        catchError(error => {
          console.error('Login error:', error);
          const errorMessage =
            error.error?.message || 'Error al iniciar sesión. Verifique sus credenciales.';
          this.errorSignal.set(errorMessage);
          this.snackBar.open(errorMessage, 'Cerrar', {
            duration: 5000,
            panelClass: ['error-snackbar']
          });
          return throwError(() => error);
        })
      )
      .subscribe({
        next: (response) => {
          console.log('Login successful:', response);
          this.authService.setAuthTokens(response);
          this.snackBar.open('¡Bienvenido!', 'Ok', {
            duration: 2000,
            panelClass: ['success-snackbar']
          });
          // Navega después de un pequeño delay para que el snackbar se vea
          setTimeout(() => {
            this.router.navigate(['/dashboard']);
          }, 500);
        },
        error: (err) => {
          console.error('Unexpected error:', err);
        }
      });
  }

  getEmailError(): string {
    const control = this.loginForm.get('email');
    if (control?.hasError('required')) {
      return 'El email es requerido';
    }
    if (control?.hasError('email')) {
      return 'El email no es válido';
    }
    return '';
  }

  getPasswordError(): string {
    const control = this.loginForm.get('password');
    if (control?.hasError('required')) {
      return 'La contraseña es requerida';
    }
    if (control?.hasError('minlength')) {
      return 'La contraseña debe tener al menos 8 caracteres';
    }
    return '';
  }
}
