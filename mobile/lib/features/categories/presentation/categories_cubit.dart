import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:equatable/equatable.dart';
import '../data/categories_repository.dart';
import '../data/category_model.dart';

// States
abstract class CategoriesState extends Equatable {
  const CategoriesState();
}

class CategoriesInitial extends CategoriesState {
  @override
  List<Object?> get props => [];
}

class CategoriesLoading extends CategoriesState {
  @override
  List<Object?> get props => [];
}

class CategoriesLoaded extends CategoriesState {
  final List<CategoryModel> categories;
  const CategoriesLoaded({required this.categories});
  @override
  List<Object?> get props => [categories];
}

class CategoriesError extends CategoriesState {
  final String message;
  const CategoriesError({required this.message});
  @override
  List<Object?> get props => [message];
}

// Cubit
class CategoriesCubit extends Cubit<CategoriesState> {
  final CategoriesRepository _repository;

  CategoriesCubit({required CategoriesRepository repository})
      : _repository = repository,
        super(CategoriesInitial());

  Future<void> loadCategories() async {
    if (state is CategoriesLoaded) return;
    emit(CategoriesLoading());
    try {
      final categories = await _repository.getCategories();
      emit(CategoriesLoaded(categories: categories));
    } catch (e) {
      emit(CategoriesError(message: e.toString()));
    }
  }

  Future<void> reload() async {
    emit(CategoriesLoading());
    try {
      final categories = await _repository.getCategories();
      emit(CategoriesLoaded(categories: categories));
    } catch (e) {
      emit(CategoriesError(message: e.toString()));
    }
  }

  String getLabel(String name) {
    final state = this.state;
    if (state is CategoriesLoaded) {
      return state.categories
          .firstWhere((c) => c.name == name, orElse: () => CategoryModel(
                id: '',
                name: name,
                label: name,
                icon: 'category',
                isActive: true,
              ))
          .label;
    }
    return name;
  }
}
