import '../../../core/models/customer_model.dart';
import '../../../core/network/dio_client.dart';

class CustomersRepository {
  final DioClient _dioClient;

  CustomersRepository({required DioClient dioClient}) : _dioClient = dioClient;

  Future<List<CustomerModel>> getCustomers({
    int pageNumber = 1,
    int pageSize = 50,
    bool? isActive,
  }) async {
    final params = <String, dynamic>{
      'pageNumber': pageNumber,
      'pageSize': pageSize,
    };
    if (isActive != null) params['isActive'] = isActive;

    final response = await _dioClient.get<Map<String, dynamic>>(
      '/customers',
      queryParameters: params,
    );

    final items = response['items'] as List<dynamic>? ?? [];
    return items
        .map((item) => CustomerModel.fromJson(item as Map<String, dynamic>))
        .toList();
  }

  Future<CustomerModel> getCustomerById(String id) async {
    final response =
        await _dioClient.get<Map<String, dynamic>>('/customers/$id');
    return CustomerModel.fromJson(response);
  }
}
