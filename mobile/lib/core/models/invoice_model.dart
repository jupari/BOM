import 'package:equatable/equatable.dart';

class InvoiceModel extends Equatable {
  final String id;
  final String customerId;
  final String customerName;
  final String invoiceNumber;
  final double amount;
  final double balance;
  final String status;
  final DateTime issuedAt;
  final DateTime dueAt;
  final String? notes;
  final DateTime createdAt;

  const InvoiceModel({
    required this.id,
    required this.customerId,
    required this.customerName,
    required this.invoiceNumber,
    required this.amount,
    required this.balance,
    required this.status,
    required this.issuedAt,
    required this.dueAt,
    this.notes,
    required this.createdAt,
  });

  factory InvoiceModel.fromJson(Map<String, dynamic> json) => InvoiceModel(
        id: json['id'] as String,
        customerId: json['customerId'] as String,
        customerName: json['customerName'] as String,
        invoiceNumber: json['invoiceNumber'] as String,
        amount: (json['amount'] as num).toDouble(),
        balance: (json['balance'] as num).toDouble(),
        status: json['status'] as String,
        issuedAt: DateTime.parse(json['issuedAt'] as String),
        dueAt: DateTime.parse(json['dueAt'] as String),
        notes: json['notes'] as String?,
        createdAt: DateTime.parse(json['createdAt'] as String),
      );

  bool get isPending => status == 'Pending';
  bool get isPartiallyPaid => status == 'PartiallyPaid';
  bool get isPaid => status == 'Paid';
  bool get isOverdue => status == 'Overdue';

  @override
  List<Object?> get props => [id, balance, status];
}

class PortfolioPaymentModel extends Equatable {
  final String id;
  final String invoiceId;
  final String invoiceNumber;
  final String customerId;
  final String customerName;
  final String fieldAgentId;
  final String fieldAgentName;
  final String? visitId;
  final double amount;
  final String method;
  final String? reference;
  final String? evidenceUrl;
  final String? notes;
  final DateTime paidAt;

  const PortfolioPaymentModel({
    required this.id,
    required this.invoiceId,
    required this.invoiceNumber,
    required this.customerId,
    required this.customerName,
    required this.fieldAgentId,
    required this.fieldAgentName,
    this.visitId,
    required this.amount,
    required this.method,
    this.reference,
    this.evidenceUrl,
    this.notes,
    required this.paidAt,
  });

  factory PortfolioPaymentModel.fromJson(Map<String, dynamic> json) =>
      PortfolioPaymentModel(
        id: json['id'] as String,
        invoiceId: json['invoiceId'] as String,
        invoiceNumber: json['invoiceNumber'] as String,
        customerId: json['customerId'] as String,
        customerName: json['customerName'] as String,
        fieldAgentId: json['fieldAgentId'] as String,
        fieldAgentName: json['fieldAgentName'] as String,
        visitId: json['visitId'] as String?,
        amount: (json['amount'] as num).toDouble(),
        method: json['method'] as String,
        reference: json['reference'] as String?,
        evidenceUrl: json['evidenceUrl'] as String?,
        notes: json['notes'] as String?,
        paidAt: DateTime.parse(json['paidAt'] as String),
      );

  @override
  List<Object?> get props => [id, amount, method];
}
