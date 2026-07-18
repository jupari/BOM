import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatSnackBar } from '@angular/material/snack-bar';
import { SecurityPolicyService } from './security-policy.service';

@Component({
  selector: 'app-security-policy',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './security-policy.page.html'
})
export class SecurityPolicyPage {
  private securityPolicyService = inject(SecurityPolicyService);
  private fb = inject(FormBuilder);
  private snackBar = inject(MatSnackBar);

  private loadingSignal = signal(false);
  private savingSignal = signal(false);

  loading = this.loadingSignal.asReadonly();
  saving = this.savingSignal.asReadonly();

  twoFactorOptions = [
    { value: 'Disabled', label: 'Desactivado' },
    { value: 'NewDeviceOnly', label: 'Solo en dispositivo nuevo' },
    { value: 'AlwaysOn', label: 'Siempre' }
  ];

  form: FormGroup = this.fb.group({
    passwordMinLength: [8, [Validators.required, Validators.min(6), Validators.max(64)]],
    requireUppercase: [true],
    requireLowercase: [true],
    requireDigit: [true],
    requireSpecialChar: [false],
    passwordExpirationDays: [0, [Validators.required, Validators.min(0)]],
    accessTokenMinutes: [15, [Validators.required, Validators.min(1), Validators.max(1440)]],
    refreshTokenDays: [7, [Validators.required, Validators.min(1), Validators.max(90)]],
    twoFactorMode: ['NewDeviceOnly', Validators.required],
    otpExpirationMinutes: [10, [Validators.required, Validators.min(1), Validators.max(60)]],
    singleDeviceEnforced: [true]
  });

  constructor() {
    this.loadPolicy();
  }

  loadPolicy() {
    this.loadingSignal.set(true);
    this.securityPolicyService.getPolicy().subscribe({
      next: (policy) => {
        this.form.patchValue(policy);
        this.loadingSignal.set(false);
      },
      error: () => {
        this.snackBar.open('Error al cargar la política de seguridad', 'Cerrar', { duration: 5000 });
        this.loadingSignal.set(false);
      }
    });
  }

  save() {
    if (this.form.invalid) return;

    this.savingSignal.set(true);
    this.securityPolicyService.updatePolicy(this.form.value).subscribe({
      next: (policy) => {
        this.form.patchValue(policy);
        this.savingSignal.set(false);
        this.snackBar.open('Política de seguridad actualizada', 'Ok', { duration: 3000 });
      },
      error: (error) => {
        this.savingSignal.set(false);
        const message = error.error?.error || 'Error al guardar la política de seguridad';
        this.snackBar.open(message, 'Cerrar', { duration: 5000 });
      }
    });
  }
}
