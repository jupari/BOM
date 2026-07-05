import 'package:equatable/equatable.dart';

class CustomerModel extends Equatable {
  final String id;
  final String name;
  final String? documentNumber;
  final String? address;
  final String? phone;
  final String? contactEmail;
  final double? latitude;
  final double? longitude;
  final String? zone;
  final String companyId;
  final String? assignedAgentId;
  final String? assignedAgentName;
  final bool isActive;

  const CustomerModel({
    required this.id,
    required this.name,
    this.documentNumber,
    this.address,
    this.phone,
    this.contactEmail,
    this.latitude,
    this.longitude,
    this.zone,
    required this.companyId,
    this.assignedAgentId,
    this.assignedAgentName,
    required this.isActive,
  });

  factory CustomerModel.fromJson(Map<String, dynamic> json) {
    return CustomerModel(
      id: json['id'] as String,
      name: json['name'] as String,
      documentNumber: json['documentNumber'] as String?,
      address: json['address'] as String?,
      phone: json['phone'] as String?,
      contactEmail: json['contactEmail'] as String?,
      latitude: (json['latitude'] as num?)?.toDouble(),
      longitude: (json['longitude'] as num?)?.toDouble(),
      zone: json['zone'] as String?,
      companyId: json['companyId'] as String,
      assignedAgentId: json['assignedAgentId'] as String?,
      assignedAgentName: json['assignedAgentName'] as String?,
      isActive: json['isActive'] as bool? ?? true,
    );
  }

  @override
  List<Object?> get props => [id, name, documentNumber, companyId, isActive];
}
