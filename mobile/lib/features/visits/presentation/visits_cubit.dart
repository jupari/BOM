import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:equatable/equatable.dart';
import '../../../core/models/visit_model.dart';
import '../data/visits_repository.dart';

// States
abstract class VisitsState extends Equatable {
  const VisitsState();
}

class VisitsInitial extends VisitsState {
  const VisitsInitial();
  @override
  List<Object?> get props => [];
}

class VisitsLoading extends VisitsState {
  const VisitsLoading();
  @override
  List<Object?> get props => [];
}

class VisitsLoaded extends VisitsState {
  final List<VisitModel> visits;
  final VisitModel? activeVisit;

  const VisitsLoaded({required this.visits, this.activeVisit});

  @override
  List<Object?> get props => [visits, activeVisit];
}

class VisitsError extends VisitsState {
  final String message;
  const VisitsError({required this.message});

  @override
  List<Object?> get props => [message];
}

// Cubit
class VisitsCubit extends Cubit<VisitsState> {
  final VisitsRepository _repository;

  VisitsCubit({required VisitsRepository repository})
      : _repository = repository,
        super(const VisitsInitial());

  Future<void> loadVisits({String? status}) async {
    emit(const VisitsLoading());
    try {
      final visits = await _repository.getVisits(status: status);
      emit(VisitsLoaded(visits: visits));
    } catch (e) {
      emit(VisitsError(message: e.toString()));
    }
  }

  Future<VisitModel?> createVisit({
    required String customerId,
    String? notes,
    DateTime? plannedAt,
  }) async {
    try {
      final visit = await _repository.createVisit(
        customerId: customerId,
        notes: notes,
        plannedAt: plannedAt,
      );
      await loadVisits();
      return visit;
    } catch (e) {
      emit(VisitsError(message: e.toString()));
      return null;
    }
  }

  Future<VisitModel?> checkIn({
    required String visitId,
    required double latitude,
    required double longitude,
  }) async {
    try {
      final updated = await _repository.checkIn(
        visitId: visitId,
        latitude: latitude,
        longitude: longitude,
      );
      final current = state;
      if (current is VisitsLoaded) {
        final updatedList =
            current.visits.map((v) => v.id == visitId ? updated : v).toList();
        emit(VisitsLoaded(visits: updatedList, activeVisit: updated));
      }
      return updated;
    } catch (e) {
      emit(VisitsError(message: e.toString()));
      return null;
    }
  }

  Future<VisitModel?> checkOut({
    required String visitId,
    required double latitude,
    required double longitude,
  }) async {
    try {
      final updated = await _repository.checkOut(
        visitId: visitId,
        latitude: latitude,
        longitude: longitude,
      );
      final current = state;
      if (current is VisitsLoaded) {
        final updatedList =
            current.visits.map((v) => v.id == visitId ? updated : v).toList();
        emit(VisitsLoaded(visits: updatedList));
      }
      return updated;
    } catch (e) {
      emit(VisitsError(message: e.toString()));
      return null;
    }
  }
}
