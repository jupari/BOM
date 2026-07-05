import { Component, signal, computed, effect, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar } from '@angular/material/snack-bar';
import { ActivatedRoute } from '@angular/router';
import { FieldTrackingService, VisitResponse, VisitComplianceSummary, BulkCreateVisitsResponse } from './field-tracking.service';
import { SignalRService } from '../../core/signalr/signalr.service';
import { ScheduleVisitsDialogComponent } from './schedule-visits-dialog.component';
import { VisitProjectsService, VisitProject } from '../visit-projects/visit-projects.service';
import { LocationService, FieldSession, LocationTrackPoint } from './location.service';
import { FieldMapComponent } from './field-map.component';

@Component({
  selector: 'app-field-tracking',
  standalone: true,
  imports: [
    CommonModule,
    MatIconModule,
    MatProgressSpinnerModule,
    FieldMapComponent,
    ScheduleVisitsDialogComponent,
  ],
  templateUrl: './field-tracking.page.html',
})
export class FieldTrackingPage implements OnInit {
  private service = inject(FieldTrackingService);
  private visitProjectsService = inject(VisitProjectsService);
  private locationService = inject(LocationService);
  private snackBar = inject(MatSnackBar);
  private route = inject(ActivatedRoute);
  signalr = inject(SignalRService);

  visitsSignal = signal<VisitResponse[]>([]);
  liveVisitsSignal = signal<VisitResponse[]>([]);
  projectsSignal = signal<VisitProject[]>([]);
  activeSessionsSignal = signal<FieldSession[]>([]);
  trackSignal = signal<LocationTrackPoint[] | null>(null);
  complianceSignal = signal<VisitComplianceSummary | null>(null);
  complianceLoadingSignal = signal(false);
  loadingSignal = signal(false);
  selectedStatus = signal<string>('');
  selectedProjectId = signal<string>('');
  activeTab = signal<'table' | 'map' | 'compliance'>('table');
  showScheduleDialog = signal(false);

  plannedVisitsForMap = computed(() =>
    this.visitsSignal().filter(v => v.status === 'Planned' || v.status === 'InProgress')
  );

  displayedColumns = ['agent', 'customer', 'status', 'checkIn', 'checkOut', 'location'];

  statusOptions = [
    { value: '', label: 'Todos' },
    { value: 'Planned', label: 'Planificadas' },
    { value: 'InProgress', label: 'En curso' },
    { value: 'Completed', label: 'Completadas' },
    { value: 'Cancelled', label: 'Canceladas' },
  ];

  filteredVisits = computed(() => {
    const status = this.selectedStatus();
    const all = this.visitsSignal();
    return status ? all.filter(v => v.status === status) : all;
  });

  liveCount = computed(() => this.liveVisitsSignal().length);

  constructor() {
    effect(() => {
      const checkIn = this.signalr.lastVisitCheckedIn();
      if (checkIn) {
        this.liveVisitsSignal.update(visits => {
          const existing = visits.find(v => v.id === checkIn.visitId);
          if (existing) return visits;
          this.loadLiveVisits();
          return visits;
        });
      }
    });

    effect(() => {
      const checkOut = this.signalr.lastVisitCheckedOut();
      if (checkOut) {
        this.liveVisitsSignal.update(visits =>
          visits.filter(v => v.id !== checkOut.visitId)
        );
        this.loadVisits();
      }
    });

    effect(() => {
      const scheduled = this.signalr.lastVisitScheduled();
      if (scheduled) this.loadVisits();
    });

    effect(() => {
      const location = this.signalr.lastAgentLocation();
      if (location) {
        this.activeSessionsSignal.update(sessions =>
          sessions.map(s => s.fieldAgentId === location.agentId
            ? { ...s, lastLatitude: location.latitude, lastLongitude: location.longitude, lastLocationAt: location.recordedAt }
            : s)
        );
      }
    });

    effect(() => {
      const started = this.signalr.lastSessionStarted();
      if (started) this.loadActiveSessions();
    });

    effect(() => {
      const ended = this.signalr.lastSessionEnded();
      if (ended) {
        this.activeSessionsSignal.update(sessions => sessions.filter(s => s.id !== ended.sessionId));
      }
    });
  }

  ngOnInit() {
    const projectId = this.route.snapshot.queryParamMap.get('projectId');
    if (projectId) this.selectedProjectId.set(projectId);

    this.loadVisits();
    this.loadLiveVisits();
    this.loadProjects();
    this.loadActiveSessions();
  }

  loadVisits() {
    this.loadingSignal.set(true);
    this.service.getVisits({ pageSize: 100, projectId: this.selectedProjectId() || undefined }).subscribe({
      next: res => {
        this.visitsSignal.set(res.items);
        this.loadingSignal.set(false);
      },
      error: () => this.loadingSignal.set(false),
    });
  }

  loadLiveVisits() {
    this.service.getLiveVisits().subscribe({
      next: visits => this.liveVisitsSignal.set(visits),
    });
  }

  loadProjects() {
    this.visitProjectsService.getProjects(1, 100).subscribe({
      next: res => this.projectsSignal.set(res.items),
    });
  }

  loadActiveSessions() {
    this.locationService.getActiveSessions().subscribe({
      next: sessions => this.activeSessionsSignal.set(sessions),
    });
  }

  onAgentSelected(agentId: string) {
    this.locationService.getTrack(agentId).subscribe({
      next: track => this.trackSignal.set(track.points),
    });
  }

  onProjectFilterChange(projectId: string) {
    this.selectedProjectId.set(projectId);
    this.loadVisits();
    if (this.activeTab() === 'compliance') this.loadCompliance();
  }

  selectTab(tab: 'table' | 'map' | 'compliance') {
    this.activeTab.set(tab);
    if (tab === 'compliance' && !this.complianceSignal()) this.loadCompliance();
  }

  loadCompliance() {
    this.complianceLoadingSignal.set(true);
    this.service.getCompliance({ projectId: this.selectedProjectId() || undefined }).subscribe({
      next: summary => {
        this.complianceSignal.set(summary);
        this.complianceLoadingSignal.set(false);
      },
      error: () => this.complianceLoadingSignal.set(false),
    });
  }

  openScheduleDialog() {
    this.showScheduleDialog.set(true);
  }

  onScheduleDialogClosed(result: BulkCreateVisitsResponse | null) {
    this.showScheduleDialog.set(false);
    if (result) {
      this.snackBar.open(`${result.createdCount} visita(s) programada(s)`, 'Ok', { duration: 3000 });
      this.loadVisits();
    }
  }

  cancelVisit(visit: VisitResponse) {
    if (!confirm(`¿Cancelar la visita de ${visit.fieldAgentName} a ${visit.customerName}?`)) return;
    this.service.cancelVisit(visit.id).subscribe({
      next: updated => {
        this.visitsSignal.update(list => list.map(v => (v.id === updated.id ? updated : v)));
        this.snackBar.open('Visita cancelada', 'Ok', { duration: 3000 });
      },
      error: () => this.snackBar.open('Error al cancelar la visita', 'Cerrar', { duration: 5000 }),
    });
  }

  statusLabel(status: string): string {
    const map: Record<string, string> = {
      Planned: 'Planificada',
      InProgress: 'En curso',
      Completed: 'Completada',
      Cancelled: 'Cancelada',
    };
    return map[status] ?? status;
  }

  statusColor(status: string): string {
    const map: Record<string, string> = {
      Planned: 'accent',
      InProgress: 'primary',
      Completed: '',
      Cancelled: 'warn',
    };
    return map[status] ?? '';
  }

  statusBadgeClass(status: string): string {
    const base = 'px-2 py-0.5 rounded-full text-xs font-medium ';
    const map: Record<string, string> = {
      Planned: 'bg-gray-100 text-gray-600',
      InProgress: 'bg-blue-100 text-blue-700',
      Completed: 'bg-green-100 text-green-700',
      Cancelled: 'bg-red-100 text-red-600',
    };
    return base + (map[status] ?? 'bg-gray-100 text-gray-600');
  }

  complianceLabel(status: string): string {
    const map: Record<string, string> = {
      Pending: 'Pendiente',
      OnTime: 'A tiempo',
      Late: 'Tarde',
      Missed: 'No cumplida',
    };
    return map[status] ?? status;
  }

  complianceBadgeClass(status: string): string {
    const base = 'px-2 py-0.5 rounded-full text-xs font-medium ';
    const map: Record<string, string> = {
      Pending: 'bg-gray-100 text-gray-600',
      OnTime: 'bg-green-100 text-green-700',
      Late: 'bg-amber-100 text-amber-700',
      Missed: 'bg-red-100 text-red-600',
    };
    return base + (map[status] ?? 'bg-gray-100 text-gray-600');
  }

  mapsLink(lat?: number, lng?: number): string | null {
    if (!lat || !lng) return null;
    return `https://www.google.com/maps?q=${lat},${lng}`;
  }
}
