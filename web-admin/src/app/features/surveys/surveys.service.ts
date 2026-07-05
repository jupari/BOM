import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiClientService } from '../../core/api/api-client.service';

export interface SurveyQuestionDto {
  id: string;
  text: string;
  type: string;
  order: number;
  isRequired: boolean;
  options?: string[];
  scaleMin?: number;
  scaleMax?: number;
}

export interface SurveyDto {
  id: string;
  companyId: string;
  title: string;
  description?: string;
  isActive: boolean;
  validFrom?: string;
  validTo?: string;
  createdAt: string;
  questions: SurveyQuestionDto[];
  responseCount: number;
  assignedUserIds: string[];
  assignedGroupIds: string[];
}

export interface SurveyListResponse {
  items: SurveyDto[];
  totalCount: number;
}

export interface AnswerAggregateDto {
  value: string;
  count: number;
  percentage: number;
}

export interface QuestionResultDto {
  questionId: string;
  text: string;
  type: string;
  aggregates: AnswerAggregateDto[];
}

export interface SurveyResultsResponse {
  surveyId: string;
  title: string;
  totalResponses: number;
  questionResults: QuestionResultDto[];
}

export interface CreateSurveyRequest {
  title: string;
  description?: string;
  validFrom?: string;
  validTo?: string;
  questions: {
    text: string;
    type: string;
    order: number;
    isRequired: boolean;
    options?: string[];
    scaleMin?: number;
    scaleMax?: number;
  }[];
  assignedUserIds: string[];
  assignedGroupIds: string[];
}

export interface UpdateSurveyAssignmentsRequest {
  assignedUserIds: string[];
  assignedGroupIds: string[];
}

@Injectable({ providedIn: 'root' })
export class SurveysService {
  private api = inject(ApiClientService);

  getSurveys(isActive?: boolean): Observable<SurveyListResponse> {
    const params: Record<string, any> = {};
    if (isActive !== undefined) params['isActive'] = isActive;
    return this.api.get<SurveyListResponse>('/surveys', params);
  }

  getSurvey(id: string): Observable<SurveyDto> {
    return this.api.get<SurveyDto>(`/surveys/${id}`);
  }

  createSurvey(request: CreateSurveyRequest): Observable<SurveyDto> {
    return this.api.post<SurveyDto>('/surveys', request);
  }

  updateAssignments(id: string, request: UpdateSurveyAssignmentsRequest): Observable<SurveyDto> {
    return this.api.put<SurveyDto>(`/surveys/${id}/assignments`, request);
  }

  getResults(id: string): Observable<SurveyResultsResponse> {
    return this.api.get<SurveyResultsResponse>(`/surveys/${id}/results`);
  }
}
