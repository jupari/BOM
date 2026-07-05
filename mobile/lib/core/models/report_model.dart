import 'package:equatable/equatable.dart';
import 'expense_model.dart';

class ReportModel extends Equatable {
  final String id;
  final String userId;
  final String title;
  final String status; // Draft, Submitted, Approved, Rejected
  final DateTime periodMonth;
  final double totalAmount;
  final String currency;
  final int expenseCount;
  final DateTime createdAt;
  final DateTime? submittedAt;
  final String? rejectionComment;
  final List<ExpenseModel> expenses;

  const ReportModel({
    required this.id,
    required this.userId,
    required this.title,
    required this.status,
    required this.periodMonth,
    required this.totalAmount,
    required this.currency,
    required this.expenseCount,
    required this.createdAt,
    this.submittedAt,
    this.rejectionComment,
    this.expenses = const [],
  });

  factory ReportModel.fromJson(Map<String, dynamic> json) {
    return ReportModel(
      id: json['id'] as String,
      userId: json['userId'] as String,
      title: json['title'] as String,
      status: json['status'] as String,
      periodMonth: DateTime.parse(json['periodMonth'] as String),
      totalAmount: (json['totalAmount'] as num).toDouble(),
      currency: json['currency'] as String? ?? 'COP',
      expenseCount: json['expenseCount'] as int? ?? 0,
      createdAt: DateTime.parse(json['createdAt'] as String),
      submittedAt: json['submittedAt'] != null
          ? DateTime.parse(json['submittedAt'] as String)
          : null,
      rejectionComment: json['rejectionComment'] as String?,
      expenses: json['expenses'] != null
          ? (json['expenses'] as List<dynamic>)
              .map((e) => ExpenseModel.fromJson(e as Map<String, dynamic>))
              .toList()
          : const [],
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'id': id,
      'userId': userId,
      'title': title,
      'status': status,
      'periodMonth': periodMonth.toIso8601String(),
      'totalAmount': totalAmount,
      'currency': currency,
      'expenseCount': expenseCount,
      'createdAt': createdAt.toIso8601String(),
      'submittedAt': submittedAt?.toIso8601String(),
      'rejectionComment': rejectionComment,
      'expenses': expenses.map((e) => e.toJson()).toList(),
    };
  }

  @override
  List<Object?> get props => [
        id,
        userId,
        title,
        status,
        periodMonth,
        totalAmount,
        currency,
        expenseCount,
        createdAt,
        submittedAt,
        rejectionComment,
        expenses,
      ];
}
