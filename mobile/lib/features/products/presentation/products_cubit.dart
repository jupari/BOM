import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:equatable/equatable.dart';
import '../../../core/models/product_model.dart';
import '../data/products_repository.dart';

// States
abstract class ProductsState extends Equatable {
  const ProductsState();
}

class ProductsInitial extends ProductsState {
  @override
  List<Object?> get props => [];
}

class ProductsLoading extends ProductsState {
  @override
  List<Object?> get props => [];
}

class ProductsLoaded extends ProductsState {
  final List<ProductModel> products;
  const ProductsLoaded({required this.products});
  @override
  List<Object?> get props => [products];
}

class ProductsError extends ProductsState {
  final String message;
  const ProductsError({required this.message});
  @override
  List<Object?> get props => [message];
}

// Cubit
class ProductsCubit extends Cubit<ProductsState> {
  final ProductsRepository _repository;

  ProductsCubit({required ProductsRepository repository})
      : _repository = repository,
        super(ProductsInitial());

  Future<void> loadProducts({bool activeOnly = true, String? category}) async {
    emit(ProductsLoading());
    try {
      final products = await _repository.getProducts(
        isActive: activeOnly ? true : null,
        category: category,
      );
      emit(ProductsLoaded(products: products));
    } catch (e) {
      emit(ProductsError(message: e.toString()));
    }
  }
}
