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
        policyViolation,
        violationMessage,
      ];
}
