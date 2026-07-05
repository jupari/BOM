import 'package:equatable/equatable.dart';

class FieldSessionModel extends Equatable {
  final String id;
  final String fieldAgentId;
  final String fieldAgentName;
  final DateTime startedAt;
  final double startLatitude;
  final double startLongitude;
  final DateTime? endedAt;
  final double? endLatitude;
  final double? endLongitude;
  final String status;

  const FieldSessionModel({
    required this.id,
    required this.fieldAgentId,
    required this.fieldAgentName,
    required this.startedAt,
    required this.startLatitude,
    required this.startLongitude,
    this.endedAt,
    this.endLatitude,
    this.endLongitude,
    required this.status,
  });

  factory FieldSessionModel.fromJson(Map<String, dynamic> json) => FieldSessionModel(
        id: json['id'] as String,
        fieldAgentId: json['fieldAgentId'] as String,
        fieldAgentName: json['fieldAgentName'] as String? ?? '',
        startedAt: DateTime.parse(json['startedAt'] as String),
        startLatitude: (json['startLatitude'] as num).toDouble(),
        startLongitude: (json['startLongitude'] as num).toDouble(),
        endedAt: json['endedAt'] != null ? DateTime.parse(json['endedAt'] as String) : null,
        endLatitude: (json['endLatitude'] as num?)?.toDouble(),
        endLongitude: (json['endLongitude'] as num?)?.toDouble(),
        status: json['status'] as String,
      );

  bool get isOpen => status == 'Open';

  @override
  List<Object?> get props => [id, status, startedAt, endedAt];
}
