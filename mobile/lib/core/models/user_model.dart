import 'package:equatable/equatable.dart';

const kAllAppModules = [
  'Expenses',
  'Visits',
  'Customers',
  'Orders',
  'Portfolio',
  'Surveys',
  'Products',
];

class UserModel extends Equatable {
  final String id;
  final String name;
  final String email;
  final String role; // EMPLOYEE, APPROVER, ADMIN
  final bool isActive;
  final List<String> enabledModules;

  const UserModel({
    required this.id,
    required this.name,
    required this.email,
    required this.role,
    required this.isActive,
    this.enabledModules = kAllAppModules,
  });

  factory UserModel.fromJson(Map<String, dynamic> json) {
    return UserModel(
      id: json['userId'] as String? ?? json['id'] as String,
      name: json['name'] as String,
      email: json['email'] as String,
      role: json['role'] as String,
      isActive: json['isActive'] as bool? ?? true,
      enabledModules: json['enabledModules'] != null
          ? List<String>.from(json['enabledModules'] as List)
          : kAllAppModules,
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'id': id,
      'name': name,
      'email': email,
      'role': role,
      'isActive': isActive,
      'enabledModules': enabledModules,
    };
  }

  UserModel copyWith({
    String? id,
    String? name,
    String? email,
    String? role,
    bool? isActive,
    List<String>? enabledModules,
  }) {
    return UserModel(
      id: id ?? this.id,
      name: name ?? this.name,
      email: email ?? this.email,
      role: role ?? this.role,
      isActive: isActive ?? this.isActive,
      enabledModules: enabledModules ?? this.enabledModules,
    );
  }

  @override
  List<Object?> get props => [id, name, email, role, isActive, enabledModules];
}
