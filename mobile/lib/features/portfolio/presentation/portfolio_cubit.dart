import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:equatable/equatable.dart';
import '../data/portfolio_repository.dart';
import '../../../core/models/invoice_model.dart';

// States
abstract class PortfolioState extends Equatable {
  const PortfolioState();
  @override
  List<Object?> get props => [];
}

class PortfolioInitial extends PortfolioState {
  const PortfolioInitial();
}

class PortfolioLoading extends PortfolioState {
  const PortfolioLoading();
}

class PortfolioLoaded extends PortfolioState {
  final List<InvoiceModel> invoices;
  final double totalBalance;
  const PortfolioLoaded({required this.invoices, required this.totalBalance});
  @override
  List<Object?> get props => [invoices, totalBalance];
}

class PaymentRegistering extends PortfolioState {
  const PaymentRegistering();
}

class PaymentSuccess extends PortfolioState {
  final PortfolioPaymentModel payment;
  const PaymentSuccess(this.payment);
  @override
  List<Object?> get props => [payment];
}

class PortfolioError extends PortfolioState {
  final String message;
  const PortfolioError(this.message);
  @override
  List<Object?> get props => [message];
}

// Cubit
class PortfolioCubit extends Cubit<PortfolioState> {
  final PortfolioRepository _repository;

  PortfolioCubit(this._repository) : super(const PortfolioInitial());

  Future<void> loadInvoices({String? customerId, String? status}) async {
    emit(const PortfolioLoading());
    try {
      final invoices = await _repository.getInvoices(
        customerId: customerId,
        status: status,
      );
      final totalBalance = invoices.fold<double>(0, (sum, i) => sum + i.balance);
      emit(PortfolioLoaded(invoices: invoices, totalBalance: totalBalance));
    } catch (e) {
      emit(PortfolioError(e.toString()));
    }
  }

  Future<void> registerPayment({
    required String invoiceId,
    required double amount,
    required String method,
    String? visitId,
    String? reference,
    String? notes,
  }) async {
    emit(const PaymentRegistering());
    try {
      final payment = await _repository.registerPayment(
        invoiceId: invoiceId,
        amount: amount,
        method: method,
        visitId: visitId,
        reference: reference,
        notes: notes,
      );
      emit(PaymentSuccess(payment));
    } catch (e) {
      emit(PortfolioError(e.toString()));
    }
  }
}
