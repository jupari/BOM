import { Component, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { Router } from '@angular/router';
import {
  VisitProjectsService,
  VisitProject,
  CreateVisitProjectRequest,
  UpdateVisitProjectRequest,
  VisitProjectSummary,
} from './visit-projects.service';

@Component({
  selector: 'app-visit-projects',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, MatIconModule, MatProgressSpinnerModule],
  templateUrl: './visit-projects.page.html',
})
export class VisitProjectsPage {
  private service = inject(VisitProjectsService);
  private fb = inject(FormBuilder);
  private snackBar = inject(MatSnackBar);
  private router = inject(Router);

  private projectsSignal = signal<VisitProject[]>([]);
  private loadingSignal = signal(false);
  private showFormSignal = signal(false);
  private editingSignal = signal<VisitProject | null>(null);
  private summarySignal = signal<VisitProjectSummary | null>(null);
  private summaryLoadingSignal = signal(false);

  projects = this.projectsSignal.asReadonly();
  loading = this.loadingSignal.asReadonly();
  showForm = this.showFormSignal.asReadonly();
  editing = this.editingSignal.asReadonly();
  summary = this.summarySignal.asReadonly();
  summaryLoading = this.summaryLoadingSignal.asReadonly();

  form: FormGroup = this.fb.group({
    name: ['', [Validators.required, Validators.minLength(2)]],
    description: [''],
    startDate: [''],
    endDate: [''],
    status: ['Active'],
  });

  statusLabels: Record<string, string> = {
    Active: 'Activo',
    Completed: 'Completado',
    Archived: 'Archivado',
  };

  constructor() {
    this.loadProjects();
  }

  loadProjects() {
    this.loadingSignal.set(true);
    this.service.getProjects().subscribe({
      next: res => {
        this.projectsSignal.set(res.items);
        this.loadingSignal.set(false);
      },
      error: () => {
        this.snackBar.open('Error al cargar proyectos', 'Cerrar', { duration: 5000 });
        this.loadingSignal.set(false);
      },
    });
  }

  openCreate() {
    this.editingSignal.set(null);
    this.form.reset({ status: 'Active' });
    this.showFormSignal.set(true);
  }

  openEdit(project: VisitProject) {
    this.editingSignal.set(project);
    this.form.patchValue({
      ...project,
      startDate: project.startDate?.substring(0, 10) ?? '',
      endDate: project.endDate?.substring(0, 10) ?? '',
    });
    this.showFormSignal.set(true);
  }

  closeForm() {
    this.showFormSignal.set(false);
    this.editingSignal.set(null);
  }

  save() {
    if (this.form.invalid) return;
    const value = this.form.value;
    const editing = this.editing();

    if (editing) {
      const request: UpdateVisitProjectRequest = value;
      this.service.updateProject(editing.id, request).subscribe({
        next: updated => {
          this.projectsSignal.update(list => list.map(p => (p.id === updated.id ? updated : p)));
          this.closeForm();
          this.snackBar.open('Proyecto actualizado', 'Ok', { duration: 3000 });
        },
        error: () => this.snackBar.open('Error al actualizar proyecto', 'Cerrar', { duration: 5000 }),
      });
    } else {
      const request: CreateVisitProjectRequest = value;
      this.service.createProject(request).subscribe({
        next: created => {
          this.projectsSignal.update(list => [created, ...list]);
          this.closeForm();
          this.snackBar.open('Proyecto creado', 'Ok', { duration: 3000 });
        },
        error: () => this.snackBar.open('Error al crear proyecto', 'Cerrar', { duration: 5000 }),
      });
    }
  }

  deleteProject(project: VisitProject) {
    if (!confirm(`¿Eliminar proyecto "${project.name}"?`)) return;
    this.service.deleteProject(project.id).subscribe({
      next: () => {
        this.projectsSignal.update(list => list.filter(p => p.id !== project.id));
        this.snackBar.open('Proyecto eliminado', 'Ok', { duration: 3000 });
      },
      error: (err) => {
        const msg = err?.error?.error ?? 'Error al eliminar proyecto';
        this.snackBar.open(msg, 'Cerrar', { duration: 5000 });
      },
    });
  }

  viewSummary(project: VisitProject) {
    this.summaryLoadingSignal.set(true);
    this.summarySignal.set(null);
    this.service.getSummary(project.id).subscribe({
      next: summary => {
        this.summarySignal.set(summary);
        this.summaryLoadingSignal.set(false);
      },
      error: () => {
        this.snackBar.open('Error al cargar el resumen', 'Cerrar', { duration: 5000 });
        this.summaryLoadingSignal.set(false);
      },
    });
  }

  closeSummary() {
    this.summarySignal.set(null);
  }

  goToVisits(project: VisitProject) {
    this.router.navigate(['/dashboard/field-tracking'], { queryParams: { projectId: project.id } });
  }
}
