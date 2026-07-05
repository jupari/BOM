import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:equatable/equatable.dart';
import '../../../core/models/customer_model.dart';
import '../data/customers_repository.dart';

// States
abstract class CustomersState extends Equatable {
  const CustomersState();
}

class CustomersInitial extends CustomersState {
  @override
  List<Object?> get props => [];
}

class CustomersLoading extends CustomersState {
  @override
  List<Object?> get props => [];
}

class CustomersLoaded extends CustomersState {
  final List<CustomerModel> customers;
  const CustomersLoaded({required this.customers});
  @override
  List<Object?> get props => [customers];
}

class CustomersError extends CustomersState {
  final String message;
  const CustomersError({required this.message});
  @override
  List<Object?> get props => [message];
}

// Cubit
class CustomersCubit extends Cubit<CustomersState> {
  final CustomersRepository _repository;

  CustomersCubit({required CustomersRepository repository})
      : _repository = repository,
        super(CustomersInitial());

  Future<void> loadCustomers({bool activeOnly = true}) async {
    emit(CustomersLoading());
    try {
      final customers = await _repository.getCustomers(
        isActive: activeOnly ? true : null,
      );
      emit(CustomersLoaded(customers: customers));
    } catch (e) {
      emit(CustomersError(message: e.toString()));
    }
  }
}
