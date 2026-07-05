import { Injectable, inject } from '@angular/core';
import { ApiClientService } from '../../core/api/api-client.service';

export interface FieldSession {
  id: string;
  fieldAgentId: string;
  fieldAgentName: string;
  startedAt: string;
  startLatitude: number;
  startLongitude: number;
  endedAt?: string;
  endLatitude?: number;
  endLongitude?: number;
  status: 'Open' | 'Closed';
  lastLatitude?: number;
  lastLongitude?: number;
  lastLocationAt?: string;
}

export interface LocationTrackPoint {
  latitude: number;
  longitude: number;
  recordedAt: string;
}

export interface LocationTrack {
  agentId: string;
  agentName: string;
  points: LocationTrackPoint[];
}

@Injectable({ providedIn: 'root' })
export class LocationService {
  private api = inject(ApiClientService);

  getActiveSessions() {
    return this.api.get<FieldSession[]>('/fieldsessions/active');
  }

  getTrack(agentId: string, sessionId?: string, from?: string, to?: string) {
    return this.api.get<LocationTrack>('/location/track', {
      agentId,
      ...(sessionId && { sessionId }),
      ...(from && { from }),
      ...(to && { to }),
    });
  }
}
