import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { catchError, finalize, throwError } from 'rxjs';
import { AuthService, TwoFactorChallenge } from '../../../core/auth/auth.service';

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
  otpForm: FormGroup;
  private loadingSignal = signal(false);
  private errorSignal = signal<string | null>(null);
  private stepSignal = signal<'credentials' | 'otp'>('credentials');
  private challengeSignal = signal<TwoFactorChallenge | null>(null);

  loading = this.loadingSignal.asReadonly();
  error = this.errorSignal.asReadonly();
  step = this.stepSignal.asReadonly();
  challenge = this.challengeSignal.asReadonly();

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

    this.otpForm = this.fb.group({
      code: ['', [Validators.required, Validators.minLength(6), Validators.maxLength(6)]]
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
          const errorMessage =
            error.error?.error || 'Error al iniciar sesión. Verifique sus credenciales.';
          this.errorSignal.set(errorMessage);
          this.snackBar.open(errorMessage, 'Cerrar', {
            duration: 5000,
            panelClass: ['error-snackbar']
          });
          return throwError(() => error);
        })
      )
      .subscribe({
        next: (outcome) => {
          if (outcome.kind === 'twoFactorRequired') {
            this.challengeSignal.set(outcome.challenge);
            this.stepSignal.set('otp');
            return;
          }

          this.completeLogin(outcome.response.accessToken, outcome.response.mustChangePassword, outcome.response);
        },
        error: () => {}
      });
  }

  verifyCode() {
    if (this.otpForm.invalid) {
      return;
    }

    const challenge = this.challengeSignal();
    if (!challenge) return;

    this.loadingSignal.set(true);
    this.errorSignal.set(null);

    this.authService
      .verifyTwoFactor(challenge.challengeId, this.otpForm.value.code)
      .pipe(
        finalize(() => this.loadingSignal.set(false)),
        catchError(error => {
          const errorMessage = error.error?.error || 'Código inválido o expirado';
          this.errorSignal.set(errorMessage);
          this.snackBar.open(errorMessage, 'Cerrar', {
            duration: 5000,
            panelClass: ['error-snackbar']
          });
          return throwError(() => error);
        })
      )
      .subscribe({
        next: (outcome) => {
          if (outcome.kind === 'success') {
            this.completeLogin(outcome.response.accessToken, outcome.response.mustChangePassword, outcome.response);
          }
        },
        error: () => {}
      });
  }

  private completeLogin(_token: string, mustChangePassword: boolean, response: Parameters<AuthService['setAuthTokens']>[0]) {
    this.authService.setAuthTokens(response);
    this.snackBar.open('¡Bienvenido!', 'Ok', {
      duration: 2000,
      panelClass: ['success-snackbar']
    });

    setTimeout(() => {
      this.router.navigate([mustChangePassword ? '/auth/change-password' : '/dashboard']);
    }, 500);
  }

  backToCredentials() {
    this.stepSignal.set('credentials');
    this.challengeSignal.set(null);
    this.errorSignal.set(null);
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
