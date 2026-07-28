import { Component, signal, OnInit } from '@angular/core';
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
  styles: [`
    :host { display: block; min-height: 100vh; }
    .bom-grid { display: grid; grid-template-columns: 1fr 1fr; min-height: 100vh; background: var(--app-bg); }
    @media (max-width: 880px) {
      .bom-grid { grid-template-columns: 1fr; }
      .bom-side-panel { display: none !important; }
    }
    @keyframes bomFadeUp { from { opacity: 0; transform: translateY(10px); } to { opacity: 1; transform: translateY(0); } }
    @keyframes bomSpin { to { transform: rotate(360deg); } }
    .bom-fade-up { animation: bomFadeUp 0.4s ease; }
    .bom-spin { animation: bomSpin 0.7s linear infinite; display: block; }
    .dark-toggle {
      display: flex; align-items: center; justify-content: center;
      width: 38px; height: 38px; border-radius: 9px;
      border: 1px solid var(--card-border); background: var(--card-bg);
      color: var(--text-secondary); cursor: pointer; font-size: 14px !important;
    }
    .dark-toggle:hover { background: var(--hover-bg); }
    .pw-toggle {
      position: absolute; right: 8px; top: 50%; transform: translateY(-50%);
      width: 30px; height: 30px; display: flex; align-items: center; justify-content: center;
      border: none; background: transparent; color: var(--text-faint);
      cursor: pointer; border-radius: 6px; font-size: 14px !important;
    }
    .pw-toggle:hover { background: var(--hover-bg); }
    .input-padl  { padding: 12px 14px 12px 40px !important; border-radius: 9px !important; }
    .input-padlr { padding: 12px 40px 12px 40px !important; border-radius: 9px !important; }
    .input-otp   { text-align: center !important; letter-spacing: 0.5em !important; border-radius: 9px !important; }
    .bom-submit {
      width: 100%; display: flex; align-items: center; justify-content: center; gap: 8px;
      padding: 13px !important; border-radius: 9px; border: none;
      background: var(--accent-primary) !important; color: white !important;
      font-size: 14.5px !important; font-weight: 700 !important; cursor: pointer;
      transition: background 0.15s;
    }
    .bom-submit:hover:not(:disabled) { background: var(--accent-primary-hover) !important; }
    .bom-submit:disabled { opacity: 0.6; cursor: not-allowed; }
    .bom-back {
      margin-top: 16px; width: 100%; text-align: center; background: transparent;
      border: none; color: var(--text-secondary); font-size: 13px; cursor: pointer;
      padding: 8px !important; font-size: 13px !important;
    }
    .bom-back:hover { color: var(--text-primary); }
  `],
  templateUrl: './login.page.html'
})
export class LoginPage implements OnInit {
  loginForm: FormGroup;
  otpForm: FormGroup;

  private loadingSignal = signal(false);
  private errorSignal = signal<string | null>(null);
  private stepSignal = signal<'credentials' | 'otp'>('credentials');
  private challengeSignal = signal<TwoFactorChallenge | null>(null);
  private darkModeSignal = signal(this.loadDarkModeSetting());
  private passwordVisibleSignal = signal(false);

  loading = this.loadingSignal.asReadonly();
  error = this.errorSignal.asReadonly();
  step = this.stepSignal.asReadonly();
  challenge = this.challengeSignal.asReadonly();
  darkMode = this.darkModeSignal.asReadonly();
  passwordVisible = this.passwordVisibleSignal.asReadonly();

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

  ngOnInit() {
    if (this.darkModeSignal()) {
      document.documentElement.classList.add('dark');
    } else {
      document.documentElement.classList.remove('dark');
    }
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

  togglePasswordVisible() {
    this.passwordVisibleSignal.update(v => !v);
  }

  login() {
    if (this.loginForm.invalid) return;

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
    if (this.otpForm.invalid) return;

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

  backToCredentials() {
    this.stepSignal.set('credentials');
    this.challengeSignal.set(null);
    this.errorSignal.set(null);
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

  private loadDarkModeSetting(): boolean {
    if (typeof window === 'undefined') return false;
    const saved = localStorage.getItem('darkMode');
    if (saved !== null) return saved === 'true';
    return window.matchMedia('(prefers-color-scheme: dark)').matches;
  }
}
