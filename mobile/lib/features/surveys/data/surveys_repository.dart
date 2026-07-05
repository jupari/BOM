import 'package:dio/dio.dart';
import '../../../core/models/survey_model.dart';
import '../../../core/network/dio_client.dart';

class SurveysRepository {
  final DioClient _dioClient;

  SurveysRepository(this._dioClient);

  Future<List<SurveyModel>> getSurveys({bool? isActive}) async {
    final params = <String, dynamic>{
      if (isActive != null) 'isActive': isActive,
    };
    final response = await _dioClient.get<Map<String, dynamic>>(
      '/surveys',
      queryParameters: params,
    );
    final items = response['items'] as List<dynamic>;
    return items
        .map((j) => SurveyModel.fromJson(j as Map<String, dynamic>))
        .toList();
  }

  Future<SurveyModel> getSurvey(String id) async {
    final response =
        await _dioClient.get<Map<String, dynamic>>('/surveys/$id');
    return SurveyModel.fromJson(response);
  }

  Future<String> submitResponse({
    required String surveyId,
    String? customerId,
    String? visitId,
    required Map<String, String?> answers,
  }) async {
    final response = await _dioClient.post<Map<String, dynamic>>(
      '/surveys/$surveyId/responses',
      data: {
        if (customerId != null) 'customerId': customerId,
        if (visitId != null) 'visitId': visitId,
        'answers': answers.entries
            .map((e) => {'questionId': e.key, 'value': e.value})
            .toList(),
      },
    );
    return response['id'] as String;
  }

  Future<String> uploadMedia({
    required String surveyId,
    required List<int> fileBytes,
    required String fileName,
    required String contentType,
  }) async {
    final formData = FormData.fromMap({
      'file': MultipartFile.fromBytes(
        fileBytes,
        filename: fileName,
        contentType: DioMediaType.parse(contentType),
      ),
    });

    final response = await _dioClient.dio.post(
      '/surveys/$surveyId/media',
      data: formData,
    );
    return (response.data as Map<String, dynamic>)['url'] as String;
  }

  Future<bool> emailResponse({
    required String responseId,
    required String toEmail,
    String? toName,
  }) async {
    final response = await _dioClient.dio.post(
      '/surveys/responses/$responseId/email',
      data: {
        'toEmail': toEmail,
        if (toName != null) 'toName': toName,
      },
    );
    return (response.data as Map<String, dynamic>)['sent'] == true;
  }
}
