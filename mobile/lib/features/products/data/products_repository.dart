import '../../../core/models/product_model.dart';
import '../../../core/network/dio_client.dart';

class ProductsRepository {
  final DioClient _dioClient;

  ProductsRepository({required DioClient dioClient}) : _dioClient = dioClient;

  Future<List<ProductModel>> getProducts({
    int pageNumber = 1,
    int pageSize = 100,
    bool? isActive,
    String? category,
  }) async {
    final params = <String, dynamic>{
      'pageNumber': pageNumber,
      'pageSize': pageSize,
    };
    if (isActive != null) params['isActive'] = isActive;
    if (category != null) params['category'] = category;

    final response = await _dioClient.get<Map<String, dynamic>>(
      '/products',
      queryParameters: params,
    );

    final items = response['items'] as List<dynamic>? ?? [];
    return items
        .map((item) => ProductModel.fromJson(item as Map<String, dynamic>))
        .toList();
  }

  Future<ProductModel> getProductById(String id) async {
    final response =
        await _dioClient.get<Map<String, dynamic>>('/products/$id');
    return ProductModel.fromJson(response);
  }
}
