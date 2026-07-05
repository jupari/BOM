import 'package:dio/dio.dart';
import '../../../core/models/expense_model.dart';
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
        'expenseDate': expense.date.toIso8601String(),
        'description': expense.description,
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

  Future<Map<String, dynamic>> performOcr(List<int> imageBytes) async {
    try {
      // Mock OCR response
      await Future.delayed(const Duration(milliseconds: 800));
      return {
        'amount': 50000.0,
        'date': DateTime.now().toIso8601String(),
        'merchant': 'Ejemplo Tienda',
      };
    } catch (e) {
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
