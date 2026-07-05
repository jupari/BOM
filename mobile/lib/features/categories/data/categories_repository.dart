import '../../../core/network/dio_client.dart';
import 'category_model.dart';

class CategoriesRepository {
  final DioClient _dioClient;

  CategoriesRepository({required DioClient dioClient}) : _dioClient = dioClient;

  Future<List<CategoryModel>> getCategories() async {
    final response = await _dioClient.get<List<dynamic>>('/expenses/categories');
    return response
        .map((e) => CategoryModel.fromJson(e as Map<String, dynamic>))
        .toList();
  }
}
