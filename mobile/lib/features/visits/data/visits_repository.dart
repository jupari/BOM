import 'package:dio/dio.dart';
import '../../../core/models/visit_model.dart';
import '../../../core/models/visit_evidence_model.dart';
import '../../../core/network/dio_client.dart';

class VisitsRepository {
  final DioClient _dioClient;

  VisitsRepository({required DioClient dioClient}) : _dioClient = dioClient;

  Future<List<VisitModel>> getVisits({
    int pageNumber = 1,
    int pageSize = 50,
    String? status,
  }) async {
    final queryParams = <String, dynamic>{
      'pageNumber': pageNumber,
      'pageSize': pageSize,
    };
    if (status != null) queryParams['status'] = status;

    final response = await _dioClient.dio.get(
      '/visits',
      queryParameters: queryParams,
    );
    final data = response.data as Map<String, dynamic>;
    final items = data['items'] as List<dynamic>;
    return items.map((e) => VisitModel.fromJson(e as Map<String, dynamic>)).toList();
  }

  Future<VisitModel> createVisit({
    required String customerId,
    String? notes,
    DateTime? plannedAt,
  }) async {
    final response = await _dioClient.dio.post('/visits', data: {
      'customerId': customerId,
      if (notes != null) 'notes': notes,
      if (plannedAt != null) 'plannedAt': plannedAt.toIso8601String(),
    });
    return VisitModel.fromJson(response.data as Map<String, dynamic>);
  }

  Future<VisitModel> checkIn({
    required String visitId,
    required double latitude,
    required double longitude,
    String? notes,
  }) async {
    final response = await _dioClient.dio.post(
      '/visits/$visitId/check-in',
      data: {
        'latitude': latitude,
        'longitude': longitude,
        if (notes != null) 'notes': notes,
      },
    );
    return VisitModel.fromJson(response.data as Map<String, dynamic>);
  }

  Future<VisitModel> checkOut({
    required String visitId,
    required double latitude,
    required double longitude,
    String? notes,
  }) async {
    final response = await _dioClient.dio.post(
      '/visits/$visitId/check-out',
      data: {
        'latitude': latitude,
        'longitude': longitude,
        if (notes != null) 'notes': notes,
      },
    );
    return VisitModel.fromJson(response.data as Map<String, dynamic>);
  }

  Future<List<VisitEvidenceModel>> getEvidence(String visitId) async {
    final response = await _dioClient.dio.get('/visits/$visitId/evidence');
    final items = response.data as List<dynamic>;
    return items
        .map((e) => VisitEvidenceModel.fromJson(e as Map<String, dynamic>))
        .toList();
  }

  Future<VisitEvidenceModel> uploadEvidence({
    required String visitId,
    required List<int> fileBytes,
    required String fileName,
    String type = 'Photo',
    String? description,
    double? latitude,
    double? longitude,
  }) async {
    final formData = FormData.fromMap({
      'file': MultipartFile.fromBytes(fileBytes, filename: fileName),
      'type': type,
      if (description != null) 'description': description,
      if (latitude != null) 'latitude': latitude,
      if (longitude != null) 'longitude': longitude,
    });

    final response = await _dioClient.dio.post(
      '/visits/$visitId/evidence',
      data: formData,
    );
    return VisitEvidenceModel.fromJson(response.data as Map<String, dynamic>);
  }
}
