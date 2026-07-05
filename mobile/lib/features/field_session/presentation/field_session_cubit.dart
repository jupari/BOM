import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:equatable/equatable.dart';
import 'package:geolocator/geolocator.dart';
import '../../../core/models/field_session_model.dart';
import '../../../core/services/location_tracking_service.dart';
import '../data/field_session_repository.dart';

abstract class FieldSessionState extends Equatable {
  const FieldSessionState();
}

class FieldSessionInitial extends FieldSessionState {
  const FieldSessionInitial();
  @override
  List<Object?> get props => [];
}

class FieldSessionLoading extends FieldSessionState {
  const FieldSessionLoading();
  @override
  List<Object?> get props => [];
}

class FieldSessionActive extends FieldSessionState {
  final FieldSessionModel session;
  const FieldSessionActive(this.session);
  @override
  List<Object?> get props => [session];
}

class FieldSessionInactive extends FieldSessionState {
  const FieldSessionInactive();
  @override
  List<Object?> get props => [];
}

class FieldSessionError extends FieldSessionState {
  final String message;
  const FieldSessionError(this.message);
  @override
  List<Object?> get props => [message];
}

class FieldSessionCubit extends Cubit<FieldSessionState> {
  final FieldSessionRepository _repository;
  final LocationTrackingService _trackingService;

  FieldSessionCubit({
    required FieldSessionRepository repository,
    required LocationTrackingService trackingService,
  })  : _repository = repository,
        _trackingService = trackingService,
        super(const FieldSessionInitial());

  Future<void> checkCurrent() async {
    emit(const FieldSessionLoading());
    try {
      final session = await _repository.getMine();
      if (session != null && session.isOpen) {
        await _trackingService.start(session.id);
        emit(FieldSessionActive(session));
      } else {
        emit(const FieldSessionInactive());
      }
    } catch (e) {
      emit(FieldSessionError(e.toString()));
    }
  }

  Future<Position?> _currentPosition() async {
    final permission = await Geolocator.checkPermission();
    if (permission == LocationPermission.denied) {
      final requested = await Geolocator.requestPermission();
      if (requested == LocationPermission.denied ||
          requested == LocationPermission.deniedForever) {
        return null;
      }
    }
    return Geolocator.getCurrentPosition(desiredAccuracy: LocationAccuracy.high);
  }

  Future<void> startSession() async {
    emit(const FieldSessionLoading());
    try {
      final position = await _currentPosition();
      if (position == null) {
        emit(const FieldSessionError('No se pudo obtener la ubicación'));
        return;
      }
      final session = await _repository.start(
        latitude: position.latitude,
        longitude: position.longitude,
      );
      await _trackingService.start(session.id);
      emit(FieldSessionActive(session));
    } catch (e) {
      emit(FieldSessionError(e.toString()));
    }
  }

  Future<void> endSession() async {
    final current = state;
    if (current is! FieldSessionActive) return;

    emit(const FieldSessionLoading());
    try {
      final position = await _currentPosition();
      await _repository.end(
        sessionId: current.session.id,
        latitude: position?.latitude ?? current.session.startLatitude,
        longitude: position?.longitude ?? current.session.startLongitude,
      );
      await _trackingService.stop();
      emit(const FieldSessionInactive());
    } catch (e) {
      emit(FieldSessionError(e.toString()));
    }
  }
}
