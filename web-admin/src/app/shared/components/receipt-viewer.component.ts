import { Component, Input, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatDividerModule } from '@angular/material/divider';

@Component({
  selector: 'app-receipt-viewer',
  standalone: true,
  imports: [CommonModule, MatDialogModule, MatIconModule, MatButtonModule, MatProgressSpinnerModule, MatDividerModule],
  template: `
    <div class="receipt-viewer-container">
      <!-- Header -->
      <div class="viewer-header">
        <h2>Visor de Recibo</h2>
        <button mat-icon-button (click)="closeDialog()">
          <mat-icon>close</mat-icon>
        </button>
      </div>

      <!-- Controls -->
      <div class="viewer-controls">
        <button mat-icon-button (click)="zoomOut()" [disabled]="currentZoom() <= 50">
          <mat-icon>zoom_out</mat-icon>
        </button>
        <span class="zoom-level">{{ currentZoom() }}%</span>
        <button mat-icon-button (click)="zoomIn()" [disabled]="currentZoom() >= 300">
          <mat-icon>zoom_in</mat-icon>
        </button>
        <mat-divider></mat-divider>
        <button mat-icon-button (click)="downloadImage()">
          <mat-icon>download</mat-icon>
        </button>
      </div>

      <!-- Image Viewer -->
      <div class="viewer-content">
        <div class="image-wrapper" [style.transform]="'scale(' + (currentZoom() / 100) + ')'">
          <img
            [src]="imageUrl"
            alt="Receipt"
            (load)="imageLoaded = true"
            (error)="imageLoadError = true"
            class="receipt-image"
          />
          <div *ngIf="!imageLoaded && !imageLoadError" class="loading-state">
            <mat-spinner diameter="48"></mat-spinner>
          </div>
          <div *ngIf="imageLoadError" class="error-state">
            <mat-icon>image_not_supported</mat-icon>
            <p>No se pudo cargar la imagen</p>
          </div>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .receipt-viewer-container {
      display: flex;
      flex-direction: column;
      height: 100vh;
      background-color: #1f2937;

      .viewer-header {
        display: flex;
        align-items: center;
        justify-content: space-between;
        padding: 16px 24px;
        background-color: #111827;
        border-bottom: 1px solid #374151;
        color: white;

        h2 {
          margin: 0;
          font-size: 18px;
        }
      }

      .viewer-controls {
        display: flex;
        align-items: center;
        gap: 8px;
        padding: 12px 24px;
        background-color: #111827;
        border-bottom: 1px solid #374151;

        .zoom-level {
          min-width: 60px;
          text-align: center;
          color: #9ca3af;
          font-size: 14px;
          font-weight: 500;
        }

        mat-divider {
          margin: 0 12px;
        }

        button {
          color: white;

          &:disabled {
            opacity: 0.5;
            cursor: not-allowed;
          }
        }
      }

      .viewer-content {
        flex: 1;
        overflow: auto;
        display: flex;
        align-items: center;
        justify-content: center;
        padding: 24px;

        .image-wrapper {
          display: flex;
          align-items: center;
          justify-content: center;
          transform-origin: center center;
          transition: transform 0.2s ease-out;

          .receipt-image {
            max-width: 100%;
            max-height: 100%;
            box-shadow: 0 20px 25px rgba(0, 0, 0, 0.5);
            border-radius: 8px;
          }

          .loading-state,
          .error-state {
            display: flex;
            flex-direction: column;
            align-items: center;
            gap: 16px;
            color: #9ca3af;

            mat-icon {
              font-size: 48px;
              width: 48px;
              height: 48px;
            }

            p {
              margin: 0;
              font-size: 16px;
            }
          }
        }
      }
    }
  `]
})
export class ReceiptViewerComponent {
  @Input() imageUrl: string = '';

  currentZoom = signal(100);
  imageLoaded = false;
  imageLoadError = false;

  constructor(private dialogRef: MatDialogRef<ReceiptViewerComponent>) {}

  zoomIn() {
    const newZoom = Math.min(this.currentZoom() + 25, 300);
    this.currentZoom.set(newZoom);
  }

  zoomOut() {
    const newZoom = Math.max(this.currentZoom() - 25, 50);
    this.currentZoom.set(newZoom);
  }

  downloadImage() {
    const link = document.createElement('a');
    link.href = this.imageUrl;
    link.download = `receipt-${Date.now()}.jpg`;
    link.click();
  }

  closeDialog() {
    this.dialogRef.close();
  }
}
