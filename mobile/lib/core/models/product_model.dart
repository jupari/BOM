import 'package:equatable/equatable.dart';

class ProductVariantModel extends Equatable {
  final String id;
  final String sku;
  final double price;
  final int? stock;
  final bool isActive;
  final Map<String, String> attributes;

  const ProductVariantModel({
    required this.id,
    required this.sku,
    required this.price,
    this.stock,
    required this.isActive,
    required this.attributes,
  });

  factory ProductVariantModel.fromJson(Map<String, dynamic> json) {
    return ProductVariantModel(
      id: json['id'] as String,
      sku: json['sku'] as String,
      price: (json['price'] as num).toDouble(),
      stock: json['stock'] as int?,
      isActive: json['isActive'] as bool? ?? true,
      attributes: (json['attributes'] as Map<String, dynamic>?)
          ?.map((k, v) => MapEntry(k, v.toString())) ?? {},
    );
  }

  @override
  List<Object?> get props => [id, sku, price, isActive, attributes];
}

class ProductModel extends Equatable {
  final String id;
  final String sku;
  final String name;
  final String? description;
  final double price;
  final String? categoryId;
  final String? categoryName;
  final int? stock;
  final bool isActive;
  final bool hasVariants;
  final List<String> options;
  final List<ProductVariantModel> variants;
  final String companyId;

  const ProductModel({
    required this.id,
    required this.sku,
    required this.name,
    this.description,
    required this.price,
    this.categoryId,
    this.categoryName,
    this.stock,
    required this.isActive,
    this.hasVariants = false,
    this.options = const [],
    this.variants = const [],
    required this.companyId,
  });

  factory ProductModel.fromJson(Map<String, dynamic> json) {
    return ProductModel(
      id: json['id'] as String,
      sku: json['sku'] as String,
      name: json['name'] as String,
      description: json['description'] as String?,
      price: (json['price'] as num).toDouble(),
      categoryId: json['categoryId'] as String?,
      categoryName: json['categoryName'] as String?,
      stock: json['stock'] as int?,
      isActive: json['isActive'] as bool? ?? true,
      hasVariants: json['hasVariants'] as bool? ?? false,
      options: (json['options'] as List?)?.cast<String>() ?? [],
      variants: (json['variants'] as List?)
          ?.map((v) => ProductVariantModel.fromJson(v as Map<String, dynamic>))
          .toList() ?? [],
      companyId: json['companyId'] as String,
    );
  }

  @override
  List<Object?> get props => [id, sku, name, price, isActive, hasVariants, variants, companyId];
}
