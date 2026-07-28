import { Component, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatGridListModule } from '@angular/material/grid-list';
import { DashboardService, DashboardStats } from './dashboard.service';
import { AuthService } from '../../core/auth/auth.service';
import { KpiCardComponent } from '../../shared/components/kpi-card.component';
import { CategoryChartComponent } from '../../shared/components/category-chart.component';
import { MonthlyChartComponent } from '../../shared/components/monthly-chart.component';
import { RecentReportsTableComponent } from '../../shared/components/recent-reports-table.component';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    MatIconModule,
    MatButtonModule,
    MatProgressSpinnerModule,
    MatGridListModule,
    KpiCardComponent,
    CategoryChartComponent,
    MonthlyChartComponent,
    RecentReportsTableComponent
  ],
  templateUrl: './dashboard.page.html',
  styleUrl: './dashboard.page.scss'
})
export class DashboardPage {
  private dashboardService = inject(DashboardService);
  private authService = inject(AuthService);

  private statsSignal = signal<DashboardStats | null>(null);
  private categoryDataSignal = signal<any[]>([]);
  private monthlyDataSignal = signal<any[]>([]);
  private recentReportsSignal = signal<any[]>([]);
  private loadingSignal = signal(false);

  stats = this.statsSignal.asReadonly();
  categoryData = this.categoryDataSignal.asReadonly();
  monthlyData = this.monthlyDataSignal.asReadonly();
  recentReports = this.recentReportsSignal.asReadonly();
  loading = this.loadingSignal.asReadonly();
  currentUser = this.authService.currentUser;

  kpiCards: any[] = [];
  todayLabel: string = this.formatDate(new Date());

  constructor() {
    // This used to be wrapped in an effect() with no signal reads inside it —
    // it never had a reactive dependency, so it only ever ran once at startup
    // anyway. A plain call says that plainly instead of implying reactivity
    // that isn't there.
    this.loadDashboardData();
  }

  loadDashboardData() {
    this.loadingSignal.set(true);

    // Load all data in parallel
    Promise.all([
      this.loadStats(),
      this.loadCategoryData(),
      this.loadMonthlyData(),
      this.loadRecentReports()
    ]).finally(() => {
      this.loadingSignal.set(false);
    });
  }

  private loadStats() {
    return new Promise<void>((resolve) => {
      this.dashboardService.getStats().subscribe({
        next: (stats: any) => {
          this.statsSignal.set(stats);
          this.updateKpiCards(stats);
          resolve();
        },
        error: (error: any) => {
          console.error('Error loading stats:', error);
          resolve();
        }
      });
    });
  }

  private loadCategoryData() {
    return new Promise<void>((resolve) => {
      this.dashboardService.getCategoryBreakdown().subscribe({
        next: (data: any) => {
          this.categoryDataSignal.set(data);
          resolve();
        },
        error: (error: any) => {
          console.error('Error loading categories:', error);
          resolve();
        }
      });
    });
  }

  private loadMonthlyData() {
    return new Promise<void>((resolve) => {
      this.dashboardService.getMonthlyTrend().subscribe({
        next: (data: any) => {
          this.monthlyDataSignal.set(data);
          resolve();
        },
        error: (error: any) => {
          console.error('Error loading monthly data:', error);
          resolve();
        }
      });
    });
  }

  private loadRecentReports() {
    return new Promise<void>((resolve) => {
      this.dashboardService.getRecentReports(5).subscribe({
        next: (data: any) => {
          this.recentReportsSignal.set(data);
          resolve();
        },
        error: (error: any) => {
          console.error('Error loading recent reports:', error);
          resolve();
        }
      });
    });
  }

  private updateKpiCards(stats: any) {
    this.kpiCards = [
      {
        title: 'Pendientes de Aprobación',
        value: stats.pendingApprovals ?? 0,
        unit: 'reportes',
        delta: undefined,
        icon: 'pending_actions',
        colorClass: 'warn'
      },
      {
        title: 'Aprobados Este Mes',
        value: stats.approvedReports ?? 0,
        unit: 'reportes',
        delta: undefined,
        icon: 'verified_user',
        colorClass: 'green'
      },
      {
        title: 'Total Este Mes',
        value: stats.totalExpenses ?? 0,
        unit: 'COP',
        delta: undefined,
        icon: 'account_balance',
        colorClass: 'blue'
      },
      {
        title: 'Rechazados Este Mes',
        value: stats.rejectedReports ?? 0,
        unit: 'reportes',
        delta: undefined,
        icon: 'cancel',
        colorClass: 'warn'
      }
    ];
  }

  private formatDate(date: Date): string {
    const days = ['domingo', 'lunes', 'martes', 'miércoles', 'jueves', 'viernes', 'sábado'];
    const months = ['enero', 'febrero', 'marzo', 'abril', 'mayo', 'junio', 'julio', 'agosto', 'septiembre', 'octubre', 'noviembre', 'diciembre'];
    const dayName = days[date.getDay()];
    const day = date.getDate();
    const monthName = months[date.getMonth()];
    return `${dayName}, ${day} de ${monthName}`;
  }

  refreshData() {
    this.loadDashboardData();
  }
}
