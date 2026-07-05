import 'package:equatable/equatable.dart';

class OrderItemModel extends Equatable {
  final String id;
  final String productId;
  final String? productVariantId;
  final String productName;
  final String sku;
  final String? variantLabel;
  final int quantity;
  final double unitPrice;
  final double subtotal;

  const OrderItemModel({
    required this.id,
    required this.productId,
    this.productVariantId,
    required this.productName,
    required this.sku,
    this.variantLabel,
    required this.quantity,
    required this.unitPrice,
    required this.subtotal,
  });

  factory OrderItemModel.fromJson(Map<String, dynamic> json) => OrderItemModel(
        id: json['id'] as String,
        productId: json['productId'] as String,
        productVariantId: json['productVariantId'] as String?,
        productName: json['productName'] as String? ?? '',
        sku: json['sku'] as String? ?? '',
        variantLabel: json['variantLabel'] as String?,
        quantity: json['quantity'] as int,
        unitPrice: (json['unitPrice'] as num).toDouble(),
        subtotal: (json['subtotal'] as num).toDouble(),
      );

  @override
  List<Object?> get props => [id, quantity, productVariantId];
}

class OrderModel extends Equatable {
  final String id;
  final String customerId;
  final String customerName;
  final String fieldAgentId;
  final String fieldAgentName;
  final String? visitId;
  final String status;
  final String? notes;
  final double total;
  final List<OrderItemModel> items;
  final DateTime createdAt;
  final DateTime? updatedAt;

  const OrderModel({
    required this.id,
    required this.customerId,
    required this.customerName,
    required this.fieldAgentId,
    required this.fieldAgentName,
    this.visitId,
    required this.status,
    this.notes,
    required this.total,
    required this.items,
    required this.createdAt,
    this.updatedAt,
  });

  factory OrderModel.fromJson(Map<String, dynamic> json) => OrderModel(
        id: json['id'] as String,
        customerId: json['customerId'] as String,
        customerName: json['customerName'] as String? ?? '',
        fieldAgentId: json['fieldAgentId'] as String,
        fieldAgentName: json['fieldAgentName'] as String? ?? '',
        visitId: json['visitId'] as String?,
        status: json['status'] as String,
        notes: json['notes'] as String?,
        total: (json['total'] as num).toDouble(),
        items: (json['items'] as List<dynamic>)
            .map((e) => OrderItemModel.fromJson(e as Map<String, dynamic>))
            .toList(),
        createdAt: DateTime.parse(json['createdAt'] as String),
        updatedAt: json['updatedAt'] != null
            ? DateTime.parse(json['updatedAt'] as String)
            : null,
      );

  @override
  List<Object?> get props => [id, status, total, updatedAt];
}
