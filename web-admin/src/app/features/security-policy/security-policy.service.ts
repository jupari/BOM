import { Injectable } from '@angular/core';
import { ApiClientService } from '../../core/api/api-client.service';

export type TwoFactorMode = 'Disabled' | 'NewDeviceOnly' | 'AlwaysOn';

export interface SecurityPolicy {
  id: string;
  companyId: string;
  passwordMinLength: number;
  requireUppercase: boolean;
  requireLowercase: boolean;
  requireDigit: boolean;
  requireSpecialChar: boolean;
  passwordExpirationDays: number;
  accessTokenMinutes: number;
  refreshTokenDays: number;
  twoFactorMode: TwoFactorMode;
  otpExpirationMinutes: number;
  singleDeviceEnforced: boolean;
  createdAt: string;
  updatedAt: string | null;
}

export type UpdateSecurityPolicyRequest = Omit<SecurityPolicy, 'id' | 'companyId' | 'createdAt' | 'updatedAt'>;

@Injectable({
  providedIn: 'root'
})
export class SecurityPolicyService {
  constructor(private api: ApiClientService) {}

  getPolicy() {
    return this.api.get<SecurityPolicy>('/admin/security-policy');
  }

  updatePolicy(request: UpdateSecurityPolicyRequest) {
    return this.api.put<SecurityPolicy>('/admin/security-policy', request);
  }
}
