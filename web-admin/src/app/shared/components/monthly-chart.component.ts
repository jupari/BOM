import { Component, Input, OnInit, OnChanges } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { NgChartsModule } from 'ng2-charts';
import { ChartConfiguration } from 'chart.js';

@Component({
  selector: 'app-monthly-chart',
  standalone: true,
  imports: [CommonModule, MatCardModule, NgChartsModule],
  template: `
    <mat-card class="chart-card">
      <mat-card-header>
        <mat-card-title>Tendencia Mensual</mat-card-title>
        <p class="subtitle">Últimos 6 meses</p>
      </mat-card-header>

      <mat-card-content *ngIf="chartData">
        <canvas
          baseChart
          [data]="chartData"
          [type]="'bar'"
          [options]="chartOptions"
        >
        </canvas>
      </mat-card-content>
    </mat-card>
  `,
  styles: [`
    .chart-card {
      border-radius: 12px;

      mat-card-header {
        display: flex;
        flex-direction: column;
        margin-bottom: 0;
        padding-bottom: 16px;
        border-bottom: 1px solid #e5e7eb;

        mat-card-title {
          margin: 0 0 4px 0;
          font-size: 18px;
        }

        .subtitle {
          margin: 0;
          font-size: 13px;
          color: #9ca3af;
        }
      }

      mat-card-content {
        padding: 24px;
        min-height: 350px;
      }
    }
  `]
})
export class MonthlyChartComponent implements OnInit, OnChanges {
  @Input() monthlyData: any[] = [];

  chartData: ChartConfiguration['data'] | null = null;
  chartOptions: ChartConfiguration['options'] = {
    responsive: true,
    maintainAspectRatio: false,
    indexAxis: undefined,
    scales: {
      y: {
        beginAtZero: true,
        ticks: {
          callback: (value) => {
            return '$' + (value as number).toLocaleString();
          }
        },
        grid: {
          color: 'rgba(0, 0, 0, 0.05)'
        }
      },
      x: {
        grid: {
          display: false
        }
      }
    },
    plugins: {
      legend: {
        position: 'top',
        labels: {
          usePointStyle: true,
          padding: 16,
          font: {
            size: 13,
            weight: 'bold' as any
          }
        }
      },
      tooltip: {
        backgroundColor: 'rgba(0, 0, 0, 0.8)',
        titleColor: '#fff',
        bodyColor: '#fff',
        borderColor: '#e5e7eb',
        borderWidth: 1,
        padding: 12,
        callbacks: {
          label: (context) => {
            const label = context.dataset.label || '';
            const value = context.parsed.y || 0;
            return `${label}: $${value.toLocaleString()}`;
          }
        }
      }
    }
  };

  ngOnInit() {
    this.updateChart();
  }

  ngOnChanges() {
    this.updateChart();
  }

  private updateChart() {
    if (!this.monthlyData || this.monthlyData.length === 0) {
      return;
    }

    const months = this.monthlyData.map(m => m.month);
    const approved = this.monthlyData.map(m => m.approved || 0);
    const pending = this.monthlyData.map(m => m.pending || 0);
    const rejected = this.monthlyData.map(m => m.rejected || 0);

    this.chartData = {
      labels: months,
      datasets: [
        {
          label: 'Aprobados',
          data: approved,
          backgroundColor: '#16a34a',
          borderColor: '#16a34a',
          borderRadius: 4,
          borderSkipped: false,
          hoverBackgroundColor: '#15803d'
        },
        {
          label: 'Pendientes',
          data: pending,
          backgroundColor: '#0284c7',
          borderColor: '#0284c7',
          borderRadius: 4,
          borderSkipped: false,
          hoverBackgroundColor: '#0369a1'
        },
        {
          label: 'Rechazados',
          data: rejected,
          backgroundColor: '#dc2626',
          borderColor: '#dc2626',
          borderRadius: 4,
          borderSkipped: false,
          hoverBackgroundColor: '#b91c1c'
        }
      ]
    };
  }
}
