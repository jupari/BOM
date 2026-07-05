import 'package:equatable/equatable.dart';
import 'package:flutter/material.dart';

class CategoryModel extends Equatable {
  final String id;
  final String name;
  final String label;
  final String icon;
  final bool isActive;

  const CategoryModel({
    required this.id,
    required this.name,
    required this.label,
    required this.icon,
    required this.isActive,
  });

  factory CategoryModel.fromJson(Map<String, dynamic> json) {
    return CategoryModel(
      id: json['id'] as String,
      name: json['name'] as String,
      label: json['label'] as String,
      icon: json['icon'] as String? ?? 'category',
      isActive: json['isActive'] as bool? ?? true,
    );
  }

  IconData get iconData => _iconMap[icon] ?? Icons.category;

  static const _iconMap = <String, IconData>{
    'directions_car': Icons.directions_car,
    'restaurant': Icons.restaurant,
    'hotel': Icons.hotel,
    'business': Icons.business,
    'local_gas_station': Icons.local_gas_station,
    'category': Icons.category,
    'flight': Icons.flight,
    'phone': Icons.phone,
    'computer': Icons.computer,
    'medical_services': Icons.medical_services,
    'school': Icons.school,
    'shopping_cart': Icons.shopping_cart,
    'home': Icons.home,
    'build': Icons.build,
    'sports': Icons.sports,
  };

  @override
  List<Object?> get props => [id, name, label, icon, isActive];
}
