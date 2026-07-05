import { Component, inject, signal, OnInit, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormArray, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatSnackBar } from '@angular/material/snack-bar';
import { FieldTrackingService, BulkCreateVisitsResponse } from './field-tracking.service';
import { VisitProjectsService, VisitProject } from '../visit-projects/visit-projects.service';
import { UsersService, User } from '../users/users.service';
import { CustomersService, Customer } from '../customers/customers.service';

@Component({
  selector: 'app-schedule-visits-dialog',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './schedule-visits-dialog.component.html',
})
export class ScheduleVisitsDialogComponent implements OnInit {
  private fb = inject(FormBuilder);
  private fieldTrackingService = inject(FieldTrackingService);
  private visitProjectsService = inject(VisitProjectsService);
  private usersService = inject(UsersService);
  private customersService = inject(CustomersService);
  private snackBar = inject(MatSnackBar);

  @Output() closed = new EventEmitter<BulkCreateVisitsResponse | null>();

  projects = signal<VisitProject[]>([]);
  agents = signal<User[]>([]);
  customers = signal<Customer[]>([]);
  saving = signal(false);

  form: FormGroup = this.fb.group({
    visitProjectId: [''],
    visits: this.fb.array([this.buildVisitRow()]),
  });

  get visitsArray(): FormArray {
    return this.form.get('visits') as FormArray;
  }

  ngOnInit() {
    this.visitProjectsService.getProjects(1, 100, 'Active').subscribe(res => this.projects.set(res.items));
    this.usersService.getFieldAgents().subscribe(agents => this.agents.set(agents));
    this.customersService.getCustomers(1, 200, true).subscribe(res => this.customers.set(res.items));
  }

  buildVisitRow(): FormGroup {
    return this.fb.group({
      fieldAgentId: ['', Validators.required],
      customerId: ['', Validators.required],
      scheduledStart: [''],
      scheduledEnd: [''],
      notes: [''],
    });
  }

  addRow() {
    this.visitsArray.push(this.buildVisitRow());
  }

  removeRow(index: number) {
    if (this.visitsArray.length > 1) {
      this.visitsArray.removeAt(index);
    }
  }

  save() {
    if (this.form.invalid) return;
    this.saving.set(true);

    const value = this.form.value;
    this.fieldTrackingService.bulkCreateVisits({
      visitProjectId: value.visitProjectId || undefined,
      visits: value.visits.map((v: any) => ({
        fieldAgentId: v.fieldAgentId,
        customerId: v.customerId,
        notes: v.notes || undefined,
        scheduledStart: v.scheduledStart ? new Date(v.scheduledStart).toISOString() : undefined,
        scheduledEnd: v.scheduledEnd ? new Date(v.scheduledEnd).toISOString() : undefined,
      })),
    }).subscribe({
      next: (res) => {
        this.saving.set(false);
        this.closed.emit(res);
      },
      error: (err) => {
        this.saving.set(false);
        const msg = err?.error?.error ?? 'Error al programar las visitas';
        this.snackBar.open(msg, 'Cerrar', { duration: 5000 });
      },
    });
  }

  cancel() {
    this.closed.emit(null);
  }
}
