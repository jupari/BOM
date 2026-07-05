import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, FormArray, Validators } from '@angular/forms';
import { firstValueFrom } from 'rxjs';
import { MatIconModule } from '@angular/material/icon';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { SurveysService, SurveyDto, SurveyResultsResponse } from './surveys.service';
import { UsersService, User } from '../users/users.service';
import { UserGroupsService, UserGroupDto } from '../user-groups/user-groups.service';

@Component({
  selector: 'app-surveys',
  standalone: true,
  imports: [
    CommonModule, FormsModule, ReactiveFormsModule, DatePipe,
    MatIconModule, MatSnackBarModule, MatProgressSpinnerModule,
  ],
  templateUrl: './surveys.page.html',
})
export class SurveysPage implements OnInit {
  private svc = inject(SurveysService);
  private usersService = inject(UsersService);
  private groupsService = inject(UserGroupsService);
  private snackBar = inject(MatSnackBar);
  private fb = inject(FormBuilder);

  surveys = signal<SurveyDto[]>([]);
  selectedSurvey = signal<SurveyDto | null>(null);
  surveyResults = signal<SurveyResultsResponse | null>(null);
  loading = signal(false);
  showBuilder = signal(false);

  fieldAgents = signal<User[]>([]);
  groups = signal<UserGroupDto[]>([]);
  selectedUserIds = new Set<string>();
  selectedGroupIds = new Set<string>();

  surveyColumns = ['title', 'questions', 'responses', 'isActive', 'createdAt', 'actions'];

  questionTypes = [
    { value: 'Text', label: 'Texto libre' },
    { value: 'SingleChoice', label: 'Opción única' },
    { value: 'MultipleChoice', label: 'Opción múltiple' },
    { value: 'Scale', label: 'Escala' },
    { value: 'YesNo', label: 'Sí / No' },
    { value: 'PhotoCapture', label: 'Captura de imágenes' },
    { value: 'VideoCapture', label: 'Captura de video' },
    { value: 'Email', label: 'Email' },
    { value: 'Signature', label: 'Firma' },
  ];

  form = this.fb.group({
    title: ['', Validators.required],
    description: [''],
    validFrom: [''],
    validTo: [''],
    questions: this.fb.array([]),
  });

  get questionsArray() {
    return this.form.get('questions') as FormArray;
  }

  async ngOnInit() {
    await Promise.all([this.load(), this.loadFieldAgents(), this.loadGroups()]);
  }

  async loadFieldAgents() {
    try {
      const agents = await firstValueFrom(this.usersService.getFieldAgents());
      this.fieldAgents.set(agents);
    } catch {
      this.snackBar.open('Error cargando usuarios', 'Cerrar', { duration: 3000 });
    }
  }

  async loadGroups() {
    try {
      const result = await firstValueFrom(this.groupsService.getGroups());
      this.groups.set(result.items);
    } catch {
      this.snackBar.open('Error cargando grupos', 'Cerrar', { duration: 3000 });
    }
  }

  toggleUser(userId: string) {
    if (this.selectedUserIds.has(userId)) {
      this.selectedUserIds.delete(userId);
    } else {
      this.selectedUserIds.add(userId);
    }
  }

  toggleGroup(groupId: string) {
    if (this.selectedGroupIds.has(groupId)) {
      this.selectedGroupIds.delete(groupId);
    } else {
      this.selectedGroupIds.add(groupId);
    }
  }

  async load() {
    this.loading.set(true);
    try {
      const result = await firstValueFrom(this.svc.getSurveys());
      this.surveys.set(result.items);
    } catch {
      this.snackBar.open('Error cargando encuestas', 'Cerrar', { duration: 3000 });
    } finally {
      this.loading.set(false);
    }
  }

  addQuestion() {
    this.questionsArray.push(this.fb.group({
      text: ['', Validators.required],
      type: ['Text', Validators.required],
      order: [this.questionsArray.length + 1],
      isRequired: [true],
      optionsText: [''],
      scaleMin: [1],
      scaleMax: [5],
    }));
  }

  removeQuestion(i: number) {
    this.questionsArray.removeAt(i);
  }

  async createSurvey() {
    if (this.form.invalid) return;
    const v = this.form.value;
    const questions = (v.questions as any[]).map((q, i) => ({
      text: q.text,
      type: q.type,
      order: i + 1,
      isRequired: q.isRequired,
      options: (q.type === 'SingleChoice' || q.type === 'MultipleChoice')
        ? (q.optionsText as string).split('\n').map((s: string) => s.trim()).filter(Boolean)
        : undefined,
      scaleMin: q.type === 'Scale' ? Number(q.scaleMin) : undefined,
      scaleMax: q.type === 'Scale' ? Number(q.scaleMax) : undefined,
    }));

    this.loading.set(true);
    try {
      await firstValueFrom(this.svc.createSurvey({
        title: v.title!,
        description: v.description || undefined,
        validFrom: v.validFrom || undefined,
        validTo: v.validTo || undefined,
        questions,
        assignedUserIds: Array.from(this.selectedUserIds),
        assignedGroupIds: Array.from(this.selectedGroupIds),
      }));
      this.snackBar.open('Encuesta creada', 'Cerrar', { duration: 3000 });
      this.showBuilder.set(false);
      this.form.reset();
      this.questionsArray.clear();
      this.selectedUserIds = new Set();
      this.selectedGroupIds = new Set();
      await this.load();
    } catch {
      this.snackBar.open('Error creando encuesta', 'Cerrar', { duration: 3000 });
    } finally {
      this.loading.set(false);
    }
  }

  async viewResults(survey: SurveyDto) {
    this.selectedSurvey.set(survey);
    this.surveyResults.set(null);
    this.loading.set(true);
    try {
      const results = await firstValueFrom(this.svc.getResults(survey.id));
      this.surveyResults.set(results);
    } catch {
      this.snackBar.open('Error cargando resultados', 'Cerrar', { duration: 3000 });
    } finally {
      this.loading.set(false);
    }
  }

  closeResults() {
    this.selectedSurvey.set(null);
    this.surveyResults.set(null);
  }

  typeLabel(type: string): string {
    return this.questionTypes.find(t => t.value === type)?.label ?? type;
  }

  barWidth(pct: number): string {
    return `${Math.min(pct, 100)}%`;
  }
}
