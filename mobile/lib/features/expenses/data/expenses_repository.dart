import 'dart:typed_data';
import 'package:dio/dio.dart';
import '../../../core/models/expense_model.dart';
import '../../../core/models/ocr_extraction_model.dart';
import '../../../core/models/report_model.dart';
import '../../../core/network/dio_client.dart';

class ExpensesRepository {
  final DioClient _dioClient;

  ExpensesRepository({required DioClient dioClient}) : _dioClient = dioClient;

  Future<ExpenseModel> createExpense(ExpenseModel expense) async {
    try {
      final data = {
        'reportId': expense.reportId,
        'category': expense.category,
        'amount': expense.amount,
        'currency': expense.currency,
        // .toUtc() matters: Colombia is UTC-5, so a naive local time sent past
        // ~19:00 reads as "in the future" once the backend clamps against
        // DateTime.UtcNow, and CreateExpenseCommandValidator rejects it with a 400.
        'expenseDate': expense.date.toUtc().toIso8601String(),
        'description': expense.description,
        if (expense.ocrDataJson != null) 'ocrDataJson': expense.ocrDataJson,
      };

      final response = await _dioClient.post<Map<String, dynamic>>(
        '/expenses',
        data: data,
      );
      return ExpenseModel.fromJson(response);
    } catch (e) {
      rethrow;
    }
  }

  Future<ExpenseModel> uploadReceipt(
    String expenseId,
    List<int> imageBytes,
    String fileName,
  ) async {
    try {
      final formData = FormData.fromMap({
        'file': MultipartFile.fromBytes(imageBytes, filename: fileName),
      });

      final response = await _dioClient.post<Map<String, dynamic>>(
        '/expenses/$expenseId/receipt',
        data: formData,
      );
      return ExpenseModel.fromJson(response);
    } catch (e) {
      rethrow;
    }
  }

  /// Sends the already-compressed receipt photo to POST /expenses/ocr for
  /// extraction. The expense doesn't exist yet at this point, so this is a
  /// standalone call — the same bytes get attached as the receipt later via
  /// [uploadReceipt], once [createExpense] has returned an id.
  Future<OcrExtractionModel> extractFromReceipt(
    Uint8List imageBytes,
    String fileName, {
    CancelToken? cancelToken,
  }) async {
    try {
      final formData = FormData.fromMap({
        'file': MultipartFile.fromBytes(imageBytes, filename: fileName),
      });

      final response = await _dioClient.post<Map<String, dynamic>>(
        '/expenses/ocr',
        data: formData,
        options: Options(receiveTimeout: const Duration(seconds: 20)),
        cancelToken: cancelToken,
      );
      return OcrExtractionModel.fromJson(response);
    } on DioException {
      rethrow;
    }
  }

  Future<ExpenseModel> updateExpense(
    String expenseId,
    Map<String, dynamic> data,
  ) async {
    try {
      final response = await _dioClient.put<Map<String, dynamic>>(
        '/expenses/$expenseId',
        data: data,
      );
      return ExpenseModel.fromJson(response);
    } catch (e) {
      rethrow;
    }
  }

  Future<void> deleteExpense(String expenseId) async {
    try {
      await _dioClient.delete<void>('/expenses/$expenseId');
    } catch (e) {
      rethrow;
    }
  }

  Future<List<ReportModel>> getMyReports() async {
    try {
      final response = await _dioClient.get<Map<String, dynamic>>(
        '/expenses/reports',
        queryParameters: {
          'pageNumber': 1,
          'pageSize': 50,
        },
      );

      final items = response['items'] as List<dynamic>? ?? [];
      return items
          .map((item) => ReportModel.fromJson(item as Map<String, dynamic>))
          .toList();
    } catch (e) {
      rethrow;
    }
  }

  Future<ReportModel> reopenReport(String reportId) async {
    try {
      final response = await _dioClient.post<Map<String, dynamic>>(
        '/approvals/reports/$reportId/reopen',
        data: {},
      );
      return ReportModel.fromJson(response);
    } catch (e) {
      rethrow;
    }
  }

}
