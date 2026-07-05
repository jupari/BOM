import '../../../core/models/invoice_model.dart';
import '../../../core/network/dio_client.dart';

class PortfolioRepository {
  final DioClient _dioClient;

  PortfolioRepository(this._dioClient);

  Future<List<InvoiceModel>> getInvoices({
    String? customerId,
    String? status,
    int pageNumber = 1,
    int pageSize = 50,
  }) async {
    final response = await _dioClient.get<Map<String, dynamic>>(
      '/portfolio/invoices',
      queryParameters: {
        'pageNumber': pageNumber,
        'pageSize': pageSize,
        if (customerId != null) 'customerId': customerId,
        if (status != null) 'status': status,
      },
    );
    final items = response['items'] as List<dynamic>;
    return items
        .map((j) => InvoiceModel.fromJson(j as Map<String, dynamic>))
        .toList();
  }

  Future<PortfolioPaymentModel> registerPayment({
    required String invoiceId,
    required double amount,
    required String method,
    String? visitId,
    String? reference,
    String? notes,
  }) async {
    final response = await _dioClient.post<Map<String, dynamic>>(
      '/portfolio/payments',
      data: {
        'invoiceId': invoiceId,
        'amount': amount,
        'method': method,
        if (visitId != null) 'visitId': visitId,
        if (reference != null) 'reference': reference,
        if (notes != null) 'notes': notes,
      },
    );
    return PortfolioPaymentModel.fromJson(response);
  }
}
