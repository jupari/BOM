import 'package:dio/dio.dart';
import 'package:equatable/equatable.dart';
import 'package:intl/intl.dart';
import '../../../core/models/order_model.dart';
import '../../../core/network/dio_client.dart';

class CartItem extends Equatable {
  final String productId;
  final String? productVariantId;
  final String productName;
  final String sku;
  final String? variantLabel;
  final double unitPrice;
  final int quantity;

  const CartItem({
    required this.productId,
    this.productVariantId,
    required this.productName,
    required this.sku,
    this.variantLabel,
    required this.unitPrice,
    required this.quantity,
  });

  double get subtotal => unitPrice * quantity;

  CartItem copyWith({int? quantity}) => CartItem(
        productId: productId,
        productVariantId: productVariantId,
        productName: productName,
        sku: sku,
        variantLabel: variantLabel,
        unitPrice: unitPrice,
        quantity: quantity ?? this.quantity,
      );

  @override
  List<Object?> get props => [productId, productVariantId, sku, unitPrice, quantity];
}

class OrdersRepository {
  final DioClient _dioClient;

  OrdersRepository({required DioClient dioClient}) : _dioClient = dioClient;

  Future<List<OrderModel>> getOrders({
    int pageNumber = 1,
    int pageSize = 50,
    String? status,
    String? visitId,
    DateTime? fromDate,
    DateTime? toDate,
  }) async {
    final params = <String, dynamic>{
      'pageNumber': pageNumber,
      'pageSize': pageSize,
    };
    if (status != null) params['status'] = status;
    if (visitId != null) params['visitId'] = visitId;
    if (fromDate != null) {
      params['fromDate'] = DateFormat('yyyy-MM-dd').format(fromDate);
    }
    if (toDate != null) {
      params['toDate'] = DateFormat('yyyy-MM-dd').format(toDate);
    }

    final response = await _dioClient.dio.get('/orders', queryParameters: params);
    final data = response.data as Map<String, dynamic>;
    return (data['items'] as List<dynamic>)
        .map((e) => OrderModel.fromJson(e as Map<String, dynamic>))
        .toList();
  }

  Future<OrderModel> getOrderById(String orderId) async {
    final response = await _dioClient.dio.get('/orders/$orderId');
    return OrderModel.fromJson(response.data as Map<String, dynamic>);
  }

  Future<OrderModel> updateOrder({
    required String orderId,
    required String customerId,
    String? visitId,
    String? notes,
    required List<CartItem> items,
  }) async {
    final response = await _dioClient.dio.put('/orders/$orderId', data: {
      'customerId': customerId,
      if (visitId != null) 'visitId': visitId,
      if (notes != null) 'notes': notes,
      'items': items
          .map((i) => {
            'productId': i.productId,
            'quantity': i.quantity,
            if (i.productVariantId != null) 'productVariantId': i.productVariantId,
          })
          .toList(),
    });
    return OrderModel.fromJson(response.data as Map<String, dynamic>);
  }

  Future<OrderModel> cancelOrder(String orderId) async {
    final response = await _dioClient.dio
        .patch('/orders/$orderId/status', data: {'status': 'Cancelled'});
    return OrderModel.fromJson(response.data as Map<String, dynamic>);
  }

  Future<OrderModel> createOrder({
    required String customerId,
    String? visitId,
    String? notes,
    required List<CartItem> items,
  }) async {
    final response = await _dioClient.dio.post('/orders', data: {
      'customerId': customerId,
      if (visitId != null) 'visitId': visitId,
      if (notes != null) 'notes': notes,
      'items': items
          .map((i) => {
            'productId': i.productId,
            'quantity': i.quantity,
            if (i.productVariantId != null) 'productVariantId': i.productVariantId,
          })
          .toList(),
    });
    return OrderModel.fromJson(response.data as Map<String, dynamic>);
  }

  Future<void> uploadEvidence({
    required String visitId,
    required String filePath,
    String? description,
    double? latitude,
    double? longitude,
  }) async {
    final formData = FormData.fromMap({
      'file': await MultipartFile.fromFile(filePath),
      if (description != null) 'description': description,
      if (latitude != null) 'latitude': latitude.toString(),
      if (longitude != null) 'longitude': longitude.toString(),
      'type': '0',
    });
    await _dioClient.dio.post('/visits/$visitId/evidence', data: formData);
  }
}
