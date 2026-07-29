import 'package:equatable/equatable.dart';

class ExpenseModel extends Equatable {
  final String? id;
  final String? reportId;
  final String category;
  final double amount;
  final String currency;
  final DateTime date;
  final String description;
  final String? receiptUrl;

  /// Local device path of a picked-but-not-yet-uploaded receipt photo, used for
  /// the in-app preview before the expense is created. Kept separate from
  /// [receiptUrl], which after saving holds the remote resolved URL — mixing
  /// the two made ConfirmExpense branch on kIsWeb to guess which one it had.
  final String? localReceiptPath;
  final String? merchant;
  final double? taxAmount;

  /// Raw OCR extraction (see OcrExtractionModel), echoed back to the server at
  /// create time for audit — never parsed/displayed from here directly.
  final String? ocrDataJson;

  final bool? policyViolation;
  final String? violationMessage;

  const ExpenseModel({
    this.id,
    this.reportId,
    required this.category,
    required this.amount,
    required this.currency,
    required this.date,
    required this.description,
    this.receiptUrl,
    this.localReceiptPath,
    this.merchant,
    this.taxAmount,
    this.ocrDataJson,
    this.policyViolation,
    this.violationMessage,
  });

  factory ExpenseModel.empty() {
    return ExpenseModel(
      category: '',
      amount: 0,
      currency: 'COP',
      date: DateTime.now(),
      description: '',
    );
  }

  ExpenseModel copyWith({
    String? id,
    String? reportId,
    String? category,
    double? amount,
    String? currency,
    DateTime? date,
    String? description,
    String? receiptUrl,
    String? localReceiptPath,
    String? merchant,
    double? taxAmount,
    String? ocrDataJson,
    bool? policyViolation,
    String? violationMessage,
  }) {
    return ExpenseModel(
      id: id ?? this.id,
      reportId: reportId ?? this.reportId,
      category: category ?? this.category,
      amount: amount ?? this.amount,
      currency: currency ?? this.currency,
      date: date ?? this.date,
      description: description ?? this.description,
      receiptUrl: receiptUrl ?? this.receiptUrl,
      localReceiptPath: localReceiptPath ?? this.localReceiptPath,
      merchant: merchant ?? this.merchant,
      taxAmount: taxAmount ?? this.taxAmount,
      ocrDataJson: ocrDataJson ?? this.ocrDataJson,
      policyViolation: policyViolation ?? this.policyViolation,
      violationMessage: violationMessage ?? this.violationMessage,
    );
  }

  factory ExpenseModel.fromJson(Map<String, dynamic> json) {
    return ExpenseModel(
      id: json['id'] as String?,
      reportId: json['reportId'] as String?,
      category: json['category'] as String,
      amount: (json['amount'] as num).toDouble(),
      currency: json['currency'] as String? ?? 'COP',
      date: DateTime.parse((json['expenseDate'] ?? json['date']) as String),
      description: json['description'] as String? ?? '',
      receiptUrl: json['receiptUrl'] as String?,
      merchant: json['merchant'] as String?,
      taxAmount: (json['taxAmount'] as num?)?.toDouble(),
      policyViolation: json['policyViolation'] as bool?,
      violationMessage: json['violationMessage'] as String?,
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'id': id,
      'reportId': reportId,
      'category': category,
      'amount': amount,
      'currency': currency,
      'date': date.toIso8601String(),
      'description': description,
      'receiptUrl': receiptUrl,
      'merchant': merchant,
      'taxAmount': taxAmount,
      'policyViolation': policyViolation,
      'violationMessage': violationMessage,
    };
  }

  @override
  List<Object?> get props => [
        id,
        reportId,
        category,
        amount,
        currency,
        date,
        description,
        receiptUrl,
        localReceiptPath,
        merchant,
        taxAmount,
        ocrDataJson,
        policyViolation,
        violationMessage,
      ];
}
