import { Component, ElementRef, ViewChild, AfterViewInit, OnChanges, SimpleChanges, Input, Output, EventEmitter, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { GoogleMapsLoaderService } from '../../core/maps/google-maps-loader.service';
import { VisitResponse } from './field-tracking.service';
import { FieldSession, LocationTrackPoint } from './location.service';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-field-map',
  standalone: true,
  imports: [CommonModule],
  template: `
    @if (!apiKeyConfigured) {
      <div class="flex items-center justify-center h-full bg-slate-50 border border-dashed border-slate-300 rounded-xl text-slate-500 text-sm p-6 text-center">
        Configura <code>googleMapsApiKey</code> en environment.ts para ver el mapa en vivo.
      </div>
    }
    <div #mapContainer class="w-full h-full rounded-xl" [class.hidden]="!apiKeyConfigured"></div>
  `,
})
export class FieldMapComponent implements AfterViewInit, OnChanges {
  @ViewChild('mapContainer', { static: false }) mapContainer!: ElementRef<HTMLDivElement>;

  @Input() plannedVisits: VisitResponse[] = [];
  @Input() liveAgents: FieldSession[] = [];
  @Input() track: LocationTrackPoint[] | null = null;
  @Output() agentSelected = new EventEmitter<string>();

  private loader = inject(GoogleMapsLoaderService);
  private map: google.maps.Map | null = null;
  private markers: google.maps.Marker[] = [];
  private polyline: google.maps.Polyline | null = null;
  private ready = false;

  apiKeyConfigured = !!environment.googleMapsApiKey;

  async ngAfterViewInit() {
    if (!this.apiKeyConfigured) return;

    try {
      await this.loader.load();
    } catch {
      return;
    }
    if (!this.mapContainer) return;

    this.map = new google.maps.Map(this.mapContainer.nativeElement, {
      center: this.initialCenter(),
      zoom: 12,
      mapTypeControl: false,
      streetViewControl: false,
    });
    this.ready = true;
    this.redraw();
  }

  ngOnChanges(_changes: SimpleChanges) {
    if (this.ready) this.redraw();
  }

  private initialCenter(): google.maps.LatLngLiteral {
    const withCoords = this.plannedVisits.find(v => v.customerLatitude && v.customerLongitude);
    if (withCoords) {
      return { lat: withCoords.customerLatitude!, lng: withCoords.customerLongitude! };
    }
    const agent = this.liveAgents.find(a => a.lastLatitude && a.lastLongitude);
    if (agent) {
      return { lat: agent.lastLatitude!, lng: agent.lastLongitude! };
    }
    return { lat: 4.6097, lng: -74.0817 }; // Bogotá as fallback
  }

  private redraw() {
    if (!this.map) return;

    this.markers.forEach(m => m.setMap(null));
    this.markers = [];

    for (const visit of this.plannedVisits) {
      if (!visit.customerLatitude || !visit.customerLongitude) continue;
      const marker = new google.maps.Marker({
        position: { lat: visit.customerLatitude, lng: visit.customerLongitude },
        map: this.map,
        title: `${visit.customerName} — ${visit.fieldAgentName}`,
        icon: {
          path: google.maps.SymbolPath.CIRCLE,
          scale: 7,
          fillColor: this.colorForStatus(visit.status),
          fillOpacity: 1,
          strokeColor: '#ffffff',
          strokeWeight: 2,
        },
      });
      const info = new google.maps.InfoWindow({
        content: `<strong>${visit.customerName}</strong><br>${visit.fieldAgentName}<br>${visit.status}`,
      });
      marker.addListener('click', () => info.open(this.map, marker));
      this.markers.push(marker);
    }

    for (const agent of this.liveAgents) {
      if (!agent.lastLatitude || !agent.lastLongitude) continue;
      const marker = new google.maps.Marker({
        position: { lat: agent.lastLatitude, lng: agent.lastLongitude },
        map: this.map,
        title: agent.fieldAgentName,
        icon: {
          path: google.maps.SymbolPath.FORWARD_CLOSED_ARROW,
          scale: 5,
          fillColor: '#2563eb',
          fillOpacity: 1,
          strokeColor: '#ffffff',
          strokeWeight: 2,
        },
      });
      marker.addListener('click', () => this.agentSelected.emit(agent.fieldAgentId));
      this.markers.push(marker);
    }

    if (this.polyline) {
      this.polyline.setMap(null);
      this.polyline = null;
    }
    if (this.track && this.track.length > 1) {
      this.polyline = new google.maps.Polyline({
        path: this.track.map(p => ({ lat: p.latitude, lng: p.longitude })),
        map: this.map,
        strokeColor: '#2563eb',
        strokeOpacity: 0.8,
        strokeWeight: 3,
      });
    }
  }

  private colorForStatus(status: string): string {
    const map: Record<string, string> = {
      Planned: '#9ca3af',
      InProgress: '#2563eb',
      Completed: '#16a34a',
      Cancelled: '#dc2626',
    };
    return map[status] ?? '#9ca3af';
  }
}
