import 'package:equatable/equatable.dart';

class VisitModel extends Equatable {
  final String id;
  final String customerId;
  final String customerName;
  final String fieldAgentId;
  final String fieldAgentName;
  final String status;
  final String? notes;
  final String? visitProjectId;
  final String? visitProjectName;
  final String? assignedByUserName;
  final DateTime? scheduledStart;
  final DateTime? scheduledEnd;
  final int geofenceRadiusMeters;
  final double? checkInDistanceMeters;
  final bool? checkInWithinGeofence;
  final String complianceStatus;
  final DateTime? plannedAt;
  final DateTime? checkInAt;
  final double? checkInLatitude;
  final double? checkInLongitude;
  final DateTime? checkOutAt;
  final double? checkOutLatitude;
  final double? checkOutLongitude;
  final DateTime createdAt;
  final DateTime? updatedAt;

  const VisitModel({
    required this.id,
    required this.customerId,
    required this.customerName,
    required this.fieldAgentId,
    required this.fieldAgentName,
    required this.status,
    this.notes,
    this.visitProjectId,
    this.visitProjectName,
    this.assignedByUserName,
    this.scheduledStart,
    this.scheduledEnd,
    this.geofenceRadiusMeters = 150,
    this.checkInDistanceMeters,
    this.checkInWithinGeofence,
    this.complianceStatus = 'Pending',
    this.plannedAt,
    this.checkInAt,
    this.checkInLatitude,
    this.checkInLongitude,
    this.checkOutAt,
    this.checkOutLatitude,
    this.checkOutLongitude,
    required this.createdAt,
    this.updatedAt,
  });

  factory VisitModel.fromJson(Map<String, dynamic> json) => VisitModel(
        id: json['id'] as String,
        customerId: json['customerId'] as String,
        customerName: json['customerName'] as String? ?? '',
        fieldAgentId: json['fieldAgentId'] as String,
        fieldAgentName: json['fieldAgentName'] as String? ?? '',
        status: json['status'] as String,
        notes: json['notes'] as String?,
        visitProjectId: json['visitProjectId'] as String?,
        visitProjectName: json['visitProjectName'] as String?,
        assignedByUserName: json['assignedByUserName'] as String?,
        scheduledStart: json['scheduledStart'] != null
            ? DateTime.parse(json['scheduledStart'] as String)
            : null,
        scheduledEnd: json['scheduledEnd'] != null
            ? DateTime.parse(json['scheduledEnd'] as String)
            : null,
        geofenceRadiusMeters: (json['geofenceRadiusMeters'] as num?)?.toInt() ?? 150,
        checkInDistanceMeters: (json['checkInDistanceMeters'] as num?)?.toDouble(),
        checkInWithinGeofence: json['checkInWithinGeofence'] as bool?,
        complianceStatus: json['complianceStatus'] as String? ?? 'Pending',
        plannedAt: json['plannedAt'] != null
            ? DateTime.parse(json['plannedAt'] as String)
            : null,
        checkInAt: json['checkInAt'] != null
            ? DateTime.parse(json['checkInAt'] as String)
            : null,
        checkInLatitude: (json['checkInLatitude'] as num?)?.toDouble(),
        checkInLongitude: (json['checkInLongitude'] as num?)?.toDouble(),
        checkOutAt: json['checkOutAt'] != null
            ? DateTime.parse(json['checkOutAt'] as String)
            : null,
        checkOutLatitude: (json['checkOutLatitude'] as num?)?.toDouble(),
        checkOutLongitude: (json['checkOutLongitude'] as num?)?.toDouble(),
        createdAt: DateTime.parse(json['createdAt'] as String),
        updatedAt: json['updatedAt'] != null
            ? DateTime.parse(json['updatedAt'] as String)
            : null,
      );

  bool get isPlanned => status == 'Planned';
  bool get isInProgress => status == 'InProgress';
  bool get isCompleted => status == 'Completed';
  bool get isCancelled => status == 'Cancelled';

  @override
  List<Object?> get props => [id, status, checkInAt, checkOutAt, updatedAt];
}
