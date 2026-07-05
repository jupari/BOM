import 'package:equatable/equatable.dart';

class SurveyQuestionModel extends Equatable {
  final String id;
  final String text;
  final String type;
  final int order;
  final bool isRequired;
  final List<String>? options;
  final int? scaleMin;
  final int? scaleMax;

  const SurveyQuestionModel({
    required this.id,
    required this.text,
    required this.type,
    required this.order,
    required this.isRequired,
    this.options,
    this.scaleMin,
    this.scaleMax,
  });

  factory SurveyQuestionModel.fromJson(Map<String, dynamic> json) =>
      SurveyQuestionModel(
        id: json['id'] as String,
        text: json['text'] as String,
        type: json['type'] as String,
        order: json['order'] as int,
        isRequired: json['isRequired'] as bool,
        options: (json['options'] as List<dynamic>?)?.cast<String>(),
        scaleMin: json['scaleMin'] as int?,
        scaleMax: json['scaleMax'] as int?,
      );

  @override
  List<Object?> get props => [id, type];
}

class SurveyModel extends Equatable {
  final String id;
  final String title;
  final String? description;
  final bool isActive;
  final DateTime? validFrom;
  final DateTime? validTo;
  final DateTime createdAt;
  final List<SurveyQuestionModel> questions;
  final int responseCount;

  const SurveyModel({
    required this.id,
    required this.title,
    this.description,
    required this.isActive,
    this.validFrom,
    this.validTo,
    required this.createdAt,
    required this.questions,
    required this.responseCount,
  });

  factory SurveyModel.fromJson(Map<String, dynamic> json) => SurveyModel(
        id: json['id'] as String,
        title: json['title'] as String,
        description: json['description'] as String?,
        isActive: json['isActive'] as bool,
        validFrom: json['validFrom'] != null
            ? DateTime.parse(json['validFrom'] as String)
            : null,
        validTo: json['validTo'] != null
            ? DateTime.parse(json['validTo'] as String)
            : null,
        createdAt: DateTime.parse(json['createdAt'] as String),
        questions: (json['questions'] as List<dynamic>)
            .map((q) => SurveyQuestionModel.fromJson(q as Map<String, dynamic>))
            .toList(),
        responseCount: json['responseCount'] as int,
      );

  @override
  List<Object?> get props => [id, isActive, responseCount];
}
