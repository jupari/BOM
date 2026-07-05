import { Component, OnInit, signal, computed, inject } from '@angular/core';
import { CommonModule, CurrencyPipe, DatePipe, DecimalPipe } from '@angular/common';
import { firstValueFrom } from 'rxjs';
import { MatIconModule } from '@angular/material/icon';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { InsightsService, ExpenseAnomaly, PortfolioRiskItem, RouteStop } from './insights.service';

type TabView = 'anomalies' | 'portfolio' | 'routes';

@Component({
  selector: 'app-insights',
  standalone: true,
  imports: [
    CommonModule, CurrencyPipe, DatePipe, DecimalPipe,
    MatIconModule, MatSnackBarModule, MatProgressSpinnerModule,
  ],
  templateUrl: './insights.page.html',
})
export class InsightsPage implements OnInit {
  private svc = inject(InsightsService);
  private snackBar = inject(MatSnackBar);

  activeTab = signal<TabView>('anomalies');
  anomalies = signal<ExpenseAnomaly[]>([]);
  portfolioRisk = signal<PortfolioRiskItem[]>([]);
  routeStops = signal<RouteStop[]>([]);
  loading = signal(false);

  criticalCount = computed(() =>
    this.portfolioRisk().filter(r => r.riskLevel === 'Critical').length
  );
  highCount = computed(() =>
    this.portfolioRisk().filter(r => r.riskLevel === 'High').length
  );
  totalOverdue = computed(() =>
    this.portfolioRisk().reduce((s, r) => s + r.overdueBalance, 0)
  );

  anomalyColumns = ['userName', 'category', 'amount', 'categoryAverage', 'zScore', 'reason', 'occurredAt'];
  riskColumns = ['customerName', 'totalBalance', 'overdueBalance', 'overdueDays', 'riskLevel'];
  routeColumns = ['order', 'customerName', 'priorityReason', 'overdueBalance'];

  async ngOnInit() {
    await this.loadAnomalies();
  }

  async switchTab(tab: TabView) {
    this.activeTab.set(tab);
    if (tab === 'anomalies') await this.loadAnomalies();
    else if (tab === 'portfolio') await this.loadPortfolioRisk();
    else await this.loadRoutes();
  }

  async loadAnomalies() {
    this.loading.set(true);
    try {
      const result = await firstValueFrom(this.svc.getExpenseAnomalies());
      this.anomalies.set(result);
    } catch {
      this.snackBar.open('Error cargando anomalías', 'Cerrar', { duration: 3000 });
    } finally {
      this.loading.set(false);
    }
  }

  async loadPortfolioRisk() {
    this.loading.set(true);
    try {
      const result = await firstValueFrom(this.svc.getPortfolioRisk());
      this.portfolioRisk.set(result);
    } catch {
      this.snackBar.open('Error cargando riesgo de cartera', 'Cerrar', { duration: 3000 });
    } finally {
      this.loading.set(false);
    }
  }

  async loadRoutes() {
    this.loading.set(true);
    try {
      const result = await firstValueFrom(this.svc.getRouteSuggestion());
      this.routeStops.set(result.stops);
    } catch {
      this.snackBar.open('Error cargando rutas', 'Cerrar', { duration: 3000 });
    } finally {
      this.loading.set(false);
    }
  }

  riskColor(level: string): string {
    return ({ Critical: 'red', High: 'orange', Medium: 'goldenrod', Low: 'green' } as Record<string, string>)[level] ?? 'gray';
  }

  riskLabel(level: string): string {
    return ({ Critical: 'Crítico', High: 'Alto', Medium: 'Medio', Low: 'Bajo' } as Record<string, string>)[level] ?? level;
  }

  mapsLink(stop: RouteStop): string {
    return `https://www.google.com/maps/search/?api=1&query=${stop.latitude},${stop.longitude}`;
  }
}
