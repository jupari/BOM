import { Injectable, signal, effect } from '@angular/core';
import { HubConnection, HubConnectionBuilder, HubConnectionState } from '@microsoft/signalr';
import { AuthService } from '../auth/auth.service';
import { environment } from '../../../environments/environment';

export interface ReportStatusUpdate {
  reportId: string;
  status: 'DRAFT' | 'SUBMITTED' | 'APPROVED' | 'REJECTED';
  approverName?: string;
  comment?: string;
}

export interface VisitEvent {
  visitId: string;
  agentId: string;
  latitude: number;
  longitude: number;
  timestamp: string;
}

export interface AgentLocationEvent {
  agentId: string;
  latitude: number;
  longitude: number;
  recordedAt: string;
}

export interface SessionEvent {
  sessionId: string;
  agentId: string;
  latitude?: number;
  longitude?: number;
  timestamp: string;
}

@Injectable({
  providedIn: 'root'
})
export class SignalRService {
  private hubConnection: HubConnection | null = null;
  private fieldHubConnection: HubConnection | null = null;
  private connectedSignal = signal(false);
  private lastReportUpdateSignal = signal<ReportStatusUpdate | null>(null);
  private lastVisitCheckedInSignal = signal<VisitEvent | null>(null);
  private lastVisitCheckedOutSignal = signal<VisitEvent | null>(null);
  private lastVisitScheduledSignal = signal<string | null>(null);
  private lastAgentLocationSignal = signal<AgentLocationEvent | null>(null);
  private lastSessionStartedSignal = signal<SessionEvent | null>(null);
  private lastSessionEndedSignal = signal<SessionEvent | null>(null);

  connected = this.connectedSignal.asReadonly();
  lastReportUpdate = this.lastReportUpdateSignal.asReadonly();
  lastVisitCheckedIn = this.lastVisitCheckedInSignal.asReadonly();
  lastVisitCheckedOut = this.lastVisitCheckedOutSignal.asReadonly();
  lastVisitScheduled = this.lastVisitScheduledSignal.asReadonly();
  lastAgentLocation = this.lastAgentLocationSignal.asReadonly();
  lastSessionStarted = this.lastSessionStartedSignal.asReadonly();
  lastSessionEnded = this.lastSessionEndedSignal.asReadonly();

  constructor(private authService: AuthService) {
    effect(() => {
      if (this.authService.isAuthenticated()) {
        this.connect();
        this.connectFieldHub();
      } else {
        this.disconnect();
        this.disconnectFieldHub();
      }
    });
  }

  private connect() {
    if (this.hubConnection?.state === HubConnectionState.Connected) {
      return;
    }

    const token = this.authService.getAccessToken();
    if (!token) {
      console.warn('No access token available for SignalR connection');
      return;
    }

    this.hubConnection = new HubConnectionBuilder()
      .withUrl(`${environment.signalrUrl}/api/hubs/expenses`, {
        accessTokenFactory: () => token
      })
      .withAutomaticReconnect([0, 2000, 5000, 10000, 30000])
      .build();

    this.hubConnection.on('ReportStatusChanged', (update: ReportStatusUpdate) => {
      this.lastReportUpdateSignal.set(update);
    });

    this.hubConnection.on('NotificationReceived', (message: string) => {
      console.log('Notification:', message);
    });

    this.hubConnection
      .start()
      .then(() => {
        this.connectedSignal.set(true);
      })
      .catch(err => {
        console.error('SignalR connection error:', err);
        this.connectedSignal.set(false);
      });
  }

  private connectFieldHub() {
    if (this.fieldHubConnection?.state === HubConnectionState.Connected) {
      return;
    }

    const token = this.authService.getAccessToken();
    if (!token) {
      return;
    }

    this.fieldHubConnection = new HubConnectionBuilder()
      .withUrl(`${environment.signalrUrl}/api/hubs/field`, {
        accessTokenFactory: () => token
      })
      .withAutomaticReconnect([0, 2000, 5000, 10000, 30000])
      .build();

    this.fieldHubConnection.on('VisitCheckedIn', (visitId: string, agentId: string, latitude: number, longitude: number, timestamp: string) => {
      this.lastVisitCheckedInSignal.set({ visitId, agentId, latitude, longitude, timestamp });
    });

    this.fieldHubConnection.on('VisitCheckedOut', (visitId: string, agentId: string, latitude: number, longitude: number, timestamp: string) => {
      this.lastVisitCheckedOutSignal.set({ visitId, agentId, latitude, longitude, timestamp });
    });

    this.fieldHubConnection.on('VisitScheduled', (visitId: string) => {
      this.lastVisitScheduledSignal.set(visitId);
    });

    this.fieldHubConnection.on('AgentLocationUpdated', (agentId: string, latitude: number, longitude: number, recordedAt: string) => {
      this.lastAgentLocationSignal.set({ agentId, latitude, longitude, recordedAt });
    });

    this.fieldHubConnection.on('SessionStarted', (sessionId: string, agentId: string, latitude: number, longitude: number, timestamp: string) => {
      this.lastSessionStartedSignal.set({ sessionId, agentId, latitude, longitude, timestamp });
    });

    this.fieldHubConnection.on('SessionEnded', (sessionId: string, agentId: string, timestamp: string) => {
      this.lastSessionEndedSignal.set({ sessionId, agentId, timestamp });
    });

    this.fieldHubConnection
      .start()
      .catch(err => console.error('Field hub connection error:', err));
  }

  private disconnect() {
    if (this.hubConnection?.state === HubConnectionState.Connected) {
      this.hubConnection.stop().then(() => {
        this.connectedSignal.set(false);
      });
    }
  }

  private disconnectFieldHub() {
    if (this.fieldHubConnection?.state === HubConnectionState.Connected) {
      this.fieldHubConnection.stop();
    }
  }

  markReportAsViewed(reportId: string) {
    if (this.hubConnection?.state === HubConnectionState.Connected) {
      return this.hubConnection.invoke('MarkReportAsViewed', reportId);
    }
    return Promise.resolve();
  }
}
