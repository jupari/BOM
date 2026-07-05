import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:equatable/equatable.dart';
import '../data/surveys_repository.dart';
import '../../../core/models/survey_model.dart';

// States
abstract class SurveysState extends Equatable {
  const SurveysState();
  @override
  List<Object?> get props => [];
}

class SurveysInitial extends SurveysState {
  const SurveysInitial();
}

class SurveysLoading extends SurveysState {
  const SurveysLoading();
}

class SurveysLoaded extends SurveysState {
  final List<SurveyModel> surveys;
  const SurveysLoaded(this.surveys);
  @override
  List<Object?> get props => [surveys];
}

class SurveyDetailLoading extends SurveysState {
  const SurveyDetailLoading();
}

class SurveyDetailLoaded extends SurveysState {
  final SurveyModel survey;
  final Map<String, String?> answers;
  const SurveyDetailLoaded({required this.survey, required this.answers});
  @override
  List<Object?> get props => [survey, answers];
}

class SurveySubmitting extends SurveysState {
  const SurveySubmitting();
}

class SurveySubmitted extends SurveysState {
  final String responseId;
  const SurveySubmitted(this.responseId);
  @override
  List<Object?> get props => [responseId];
}

class SurveysError extends SurveysState {
  final String message;
  const SurveysError(this.message);
  @override
  List<Object?> get props => [message];
}

// Cubit
class SurveysCubit extends Cubit<SurveysState> {
  final SurveysRepository _repository;

  SurveysCubit(this._repository) : super(const SurveysInitial());

  Future<void> loadSurveys() async {
    emit(const SurveysLoading());
    try {
      final surveys = await _repository.getSurveys(isActive: true);
      emit(SurveysLoaded(surveys));
    } catch (e) {
      emit(SurveysError(e.toString()));
    }
  }

  Future<void> loadSurvey(String id) async {
    emit(const SurveyDetailLoading());
    try {
      final survey = await _repository.getSurvey(id);
      final answers = <String, String?>{
        for (final q in survey.questions) q.id: null,
      };
      emit(SurveyDetailLoaded(survey: survey, answers: answers));
    } catch (e) {
      emit(SurveysError(e.toString()));
    }
  }

  void setAnswer(String questionId, String? value) {
    final current = state;
    if (current is! SurveyDetailLoaded) return;
    final updated = Map<String, String?>.from(current.answers)..[questionId] = value;
    emit(SurveyDetailLoaded(survey: current.survey, answers: updated));
  }

  Future<void> submitSurvey({
    required String surveyId,
    String? customerId,
    String? visitId,
    required Map<String, String?> answers,
  }) async {
    emit(const SurveySubmitting());
    try {
      final responseId = await _repository.submitResponse(
        surveyId: surveyId,
        customerId: customerId,
        visitId: visitId,
        answers: answers,
      );
      emit(SurveySubmitted(responseId));
    } catch (e) {
      emit(SurveysError(e.toString()));
    }
  }

  Future<String?> uploadMedia({
    required String surveyId,
    required List<int> fileBytes,
    required String fileName,
    required String contentType,
  }) async {
    try {
      return await _repository.uploadMedia(
        surveyId: surveyId,
        fileBytes: fileBytes,
        fileName: fileName,
        contentType: contentType,
      );
    } catch (_) {
      return null;
    }
  }

  Future<bool> emailResponse({
    required String responseId,
    required String toEmail,
    String? toName,
  }) async {
    try {
      return await _repository.emailResponse(
        responseId: responseId,
        toEmail: toEmail,
        toName: toName,
      );
    } catch (_) {
      return false;
    }
  }
}
