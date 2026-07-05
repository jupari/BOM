import { Component, Input, OnInit, OnChanges } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { NgChartsModule } from 'ng2-charts';
import { ChartConfiguration, ChartEvent } from 'chart.js';

@Component({
  selector: 'app-category-chart',
  standalone: true,
  imports: [CommonModule, MatCardModule, NgChartsModule],
  template: `
    <mat-card class="chart-card">
      <mat-card-header>
        <mat-card-title>Gastos por Categoría</mat-card-title>
        <p class="subtitle">Distribución de gastos del mes actual</p>
      </mat-card-header>

      <mat-card-content>
        <div class="chart-container" *ngIf="chartData">
          <canvas
            baseChart
            [data]="chartData"
            [type]="'doughnut'"
            [options]="chartOptions"
            [plugins]="[]"
          >
          </canvas>
        </div>

        <div class="legend" *ngIf="categories && categories.length > 0">
          <div class="legend-item" *ngFor="let category of categories; let i = index">
            <div class="legend-color" [style.background-color]="colors[i]"></div>
            <div class="legend-content">
              <p class="legend-label">{{ category.category }}</p>
              <p class="legend-value">{{ category.amount | currency }}</p>
            </div>
          </div>
        </div>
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
        display: grid;
        grid-template-columns: 1fr 1fr;
        gap: 24px;

        .chart-container {
          display: flex;
          align-items: center;
          justify-content: center;
        }

        .legend {
          display: flex;
          flex-direction: column;
          gap: 12px;

          .legend-item {
            display: flex;
            align-items: center;
            gap: 12px;

            .legend-color {
              width: 12px;
              height: 12px;
              border-radius: 2px;
              flex-shrink: 0;
            }

            .legend-content {
              flex: 1;

              .legend-label {
                margin: 0;
                font-size: 13px;
                color: #6b7280;
                font-weight: 500;
              }

              .legend-value {
                margin: 2px 0 0 0;
                font-size: 14px;
                color: #1f2937;
                font-weight: 600;
              }
            }
          }
        }
      }
    }

    @media (max-width: 768px) {
      .chart-card {
        mat-card-content {
          grid-template-columns: 1fr;
          gap: 16px;
        }
      }
    }
  `]
})
export class CategoryChartComponent implements OnInit, OnChanges {
  @Input() categories: any[] = [];

  chartData: ChartConfiguration['data'] | null = null;
  chartOptions: ChartConfiguration['options'] = {
    responsive: true,
    maintainAspectRatio: true,
    plugins: {
      legend: {
        display: false
      },
      tooltip: {
        backgroundColor: 'rgba(0, 0, 0, 0.8)',
        titleColor: '#fff',
        bodyColor: '#fff',
        borderColor: '#e5e7eb',
        borderWidth: 1,
        padding: 12,
        displayColors: true,
        callbacks: {
          label: (context) => {
            const label = context.label || '';
            const value = context.parsed.y || 0;
            return `${label}: $${value.toLocaleString()}`;
          }
        }
      }
    }
  };

  colors = [
    '#1e40af', // Azul primario
    '#16a34a', // Verde
    '#d97706', // Naranja
    '#0284c7', // Azul cielo
    '#7c3aed', // Púrpura
    '#db2777'  // Rosa
  ];

  ngOnInit() {
    this.updateChart();
  }

  ngOnChanges() {
    this.updateChart();
  }

  private updateChart() {
    if (!this.categories || this.categories.length === 0) {
      return;
    }

    const labels = this.categories.map(c => c.category);
    const data = this.categories.map(c => c.amount);
    const backgroundColors = this.colors.slice(0, labels.length);

    this.chartData = {
      labels,
      datasets: [
        {
          data,
          backgroundColor: backgroundColors,
          borderColor: '#fff',
          borderWidth: 2,
          hoverBorderColor: 'rgba(0, 0, 0, 0.1)',
          hoverOffset: 8
        }
      ]
    };
  }
}
