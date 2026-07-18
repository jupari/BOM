import { Component } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  selector: 'app-forbidden',
  standalone: true,
  template: `
    <div class="flex items-center justify-center min-h-screen bg-slate-900 text-white flex-col gap-4">
      <h1 class="text-2xl font-bold">Acceso denegado</h1>
      <p class="text-slate-400">No tienes permisos para acceder a esta sección.</p>
      <button (click)="goBack()" class="px-4 py-2 bg-blue-600 rounded hover:bg-blue-700">Volver</button>
    </div>
  `
})
export class ForbiddenPage {
  constructor(private router: Router) {}

  goBack() {
    this.router.navigate(['/auth/login']);
  }
}
