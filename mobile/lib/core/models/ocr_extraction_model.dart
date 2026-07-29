/// Mirrors the backend's OcrExtractResponse (POST /expenses/ocr). Every getter
/// tolerates a missing/malformed field instead of throwing — a provider outage
/// or a schema drift must never crash the review screen, it must just show
/// empty/low-confidence fields that the user can fill in manually.
class OcrExtractionModel {
  final bool available;
  final String provider;
  final double? amount;
  final double? subtotal;
  final double? taxAmount;
  final String? currency;
  final DateTime? expenseDate;
  final String? merchant;
  final String? merchantTaxId;
  final String? invoiceNumber;
  final String? cufe;
  final String? suggestedCategory;
  final Map<String, double> fieldConfidence;
  final double overallConfidence;
  final String? warning;
  final String rawText;

  const OcrExtractionModel({
    required this.available,
    required this.provider,
    this.amount,
    this.subtotal,
    this.taxAmount,
    this.currency,
    this.expenseDate,
    this.merchant,
    this.merchantTaxId,
    this.invoiceNumber,
    this.cufe,
    this.suggestedCategory,
    this.fieldConfidence = const {},
    this.overallConfidence = 0,
    this.warning,
    this.rawText = '',
  });

  factory OcrExtractionModel.unavailable([String? warning]) => OcrExtractionModel(
        available: false,
        provider: 'None',
        warning: warning ?? 'El escaneo automático no está disponible.',
      );

  factory OcrExtractionModel.fromJson(Map<String, dynamic> json) {
    return OcrExtractionModel(
      available: json['available'] as bool? ?? true,
      provider: json['provider'] as String? ?? 'None',
      amount: _toDouble(json['amount']),
      subtotal: _toDouble(json['subtotal']),
      taxAmount: _toDouble(json['taxAmount']),
      currency: json['currency'] as String?,
      expenseDate: _toDate(json['expenseDate']),
      merchant: json['merchant'] as String?,
      merchantTaxId: json['merchantTaxId'] as String?,
      invoiceNumber: json['invoiceNumber'] as String?,
      cufe: json['cufe'] as String?,
      suggestedCategory: json['suggestedCategory'] as String?,
      fieldConfidence: _toConfidenceMap(json['fieldConfidence']),
      overallConfidence: _toDouble(json['overallConfidence']) ?? 0,
      warning: json['warning'] as String?,
      rawText: json['rawText'] as String? ?? '',
    );
  }

  /// Confidence threshold below which a field renders empty and required
  /// instead of prefilled — see extraction_review_step.dart.
  static const double lowConfidenceThreshold = 0.6;

  /// Confidence threshold above which a field is auto-accepted (green check)
  /// instead of needing an explicit tap-to-confirm (amber chip).
  static const double highConfidenceThreshold = 0.85;

  double confidenceFor(String field) => fieldConfidence[field] ?? 0;

  bool get hasUsableData => available && (amount != null || merchant != null || expenseDate != null);

  static double? _toDouble(dynamic value) {
    if (value == null) return null;
    if (value is num) return value.toDouble();
    return double.tryParse(value.toString());
  }

  static DateTime? _toDate(dynamic value) {
    if (value == null) return null;
    return DateTime.tryParse(value.toString());
  }

  static Map<String, double> _toConfidenceMap(dynamic value) {
    if (value is! Map) return const {};
    final result = <String, double>{};
    for (final entry in value.entries) {
      final v = _toDouble(entry.value);
      if (v != null) result[entry.key.toString()] = v;
    }
    return result;
  }
}
