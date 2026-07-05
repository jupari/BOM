import { Component, signal, effect, inject } from '@angular/core';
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

  constructor() {
    effect(() => {
      this.loadDashboardData();
    }, { allowSignalWrites: true });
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
        color: '#0284c7'
      },
      {
        title: 'Aprobados Este Mes',
        value: stats.approvedReports ?? 0,
        unit: 'reportes',
        delta: undefined,
        icon: 'verified_user',
        color: '#16a34a'
      },
      {
        title: 'Total Este Mes',
        value: stats.totalExpenses ?? 0,
        unit: 'COP',
        delta: undefined,
        icon: 'account_balance',
        color: '#1e40af'
      },
      {
        title: 'Rechazados Este Mes',
        value: stats.rejectedReports ?? 0,
        unit: 'reportes',
        delta: undefined,
        icon: 'cancel',
        color: '#dc2626'
      }
    ];
  }

  refreshData() {
    this.loadDashboardData();
  }
}
