import { Component, effect } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { AuthService } from '../../../core/auth/auth.service';

@Component({
  selector: 'app-splash',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="splash-container">
      <div class="splash-content">
        <div class="logo">
          <svg width="120" height="120" viewBox="0 0 120 120" fill="none" xmlns="http://www.w3.org/2000/svg">
            <!-- Outer glow -->
            <circle cx="60" cy="60" r="56" fill="rgba(255,255,255,0.04)"/>
            <!-- Hexagon badge outer -->
            <path d="M60 12 L102 36 L102 84 L60 108 L18 84 L18 36 Z"
                  fill="rgba(255,255,255,0.12)" stroke="rgba(255,255,255,0.35)" stroke-width="2" stroke-linejoin="round"/>
            <!-- Hexagon badge inner -->
            <path d="M60 22 L95 41 L95 79 L60 98 L25 79 L25 41 Z"
                  fill="rgba(255,255,255,0.06)" stroke="rgba(255,255,255,0.18)" stroke-width="1"/>
            <!-- Rising bar chart -->
            <rect x="30" y="66" width="14" height="18" rx="3" fill="white" opacity="0.45"/>
            <rect x="53" y="54" width="14" height="30" rx="3" fill="white" opacity="0.70"/>
            <rect x="76" y="40" width="14" height="44" rx="3" fill="white" opacity="0.95"/>
            <!-- Trend line -->
            <path d="M37 74 L60 62 L83 48" stroke="#93c5fd" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"/>
            <!-- Trend endpoint -->
            <circle cx="83" cy="48" r="4.5" fill="#93c5fd"/>
            <circle cx="83" cy="48" r="2" fill="white"/>
            <!-- Base line -->
            <line x1="26" y1="84" x2="94" y2="84" stroke="rgba(255,255,255,0.35)" stroke-width="1.5"/>
          </svg>
        </div>
        <h1>Business Operations Manager</h1>
        <p>Cargando...</p>
        <div class="spinner"></div>
      </div>
    </div>
  `,
  styles: [`
    .splash-container {
      display: flex;
      align-items: center;
      justify-content: center;
      min-height: 100vh;
      background: linear-gradient(135deg, #1e40af 0%, #1832a8 100%);

      .splash-content {
        text-align: center;
        color: white;

        .logo {
          margin-bottom: 24px;
          animation: bounce 1s infinite;
        }

        h1 {
          margin: 0 0 16px 0;
          font-size: 32px;
          font-weight: 600;
        }

        p {
          margin: 0 0 24px 0;
          font-size: 16px;
          opacity: 0.9;
        }

        .spinner {
          width: 40px;
          height: 40px;
          margin: 0 auto;
          border: 4px solid rgba(255, 255, 255, 0.3);
          border-top-color: white;
          border-radius: 50%;
          animation: spin 0.8s linear infinite;
        }
      }
    }

    @keyframes bounce {
      0%, 100% { transform: translateY(0); }
      50% { transform: translateY(-10px); }
    }

    @keyframes spin {
      to { transform: rotate(360deg); }
    }
  `]
})
export class SplashPage {
  constructor(private authService: AuthService, private router: Router) {
    effect(() => {
      // Pequeña pausa para que se vea el splash
      setTimeout(() => {
        if (this.authService.isAuthenticated()) {
          this.router.navigate(['/dashboard']);
        } else {
          this.router.navigate(['/auth/login']);
        }
      }, 1500);
    });
  }
}
