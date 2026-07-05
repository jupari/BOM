import 'package:equatable/equatable.dart';

class VisitEvidenceModel extends Equatable {
  final String id;
  final String visitId;
  final String fieldAgentId;
  final String fieldAgentName;
  final String type;
  final String fileUrl;
  final String? description;
  final double? latitude;
  final double? longitude;
  final DateTime capturedAt;

  const VisitEvidenceModel({
    required this.id,
    required this.visitId,
    required this.fieldAgentId,
    required this.fieldAgentName,
    required this.type,
    required this.fileUrl,
    this.description,
    this.latitude,
    this.longitude,
    required this.capturedAt,
  });

  factory VisitEvidenceModel.fromJson(Map<String, dynamic> json) => VisitEvidenceModel(
        id: json['id'] as String,
        visitId: json['visitId'] as String,
        fieldAgentId: json['fieldAgentId'] as String,
        fieldAgentName: json['fieldAgentName'] as String? ?? '',
        type: json['type'] as String,
        fileUrl: json['fileUrl'] as String,
        description: json['description'] as String?,
        latitude: (json['latitude'] as num?)?.toDouble(),
        longitude: (json['longitude'] as num?)?.toDouble(),
        capturedAt: DateTime.parse(json['capturedAt'] as String),
      );

  @override
  List<Object?> get props => [id, fileUrl, capturedAt];
}
