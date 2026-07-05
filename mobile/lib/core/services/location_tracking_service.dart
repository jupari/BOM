import 'dart:async';
import 'package:geolocator/geolocator.dart';
import '../../features/field_session/data/field_session_repository.dart';

/// Rastrea la ubicación del asesor mientras la app está en primer plano y
/// hay una jornada de campo abierta. Agrupa (batch) los puntos y los envía
/// periódicamente para no saturar red/batería.
class LocationTrackingService {
  final FieldSessionRepository _repository;

  static const _distanceFilterMeters = 50;
  static const _flushInterval = Duration(seconds: 60);
  static const _maxQueueSize = 200;

  StreamSubscription<Position>? _positionSubscription;
  Timer? _flushTimer;
  String? _sessionId;
  final List<LocationPingItem> _pendingPings = [];

  LocationTrackingService({required FieldSessionRepository repository})
      : _repository = repository;

  bool get isTracking => _sessionId != null;

  Future<void> start(String sessionId) async {
    if (_sessionId == sessionId && _positionSubscription != null) return;
    await stop();
    _sessionId = sessionId;

    final permission = await Geolocator.checkPermission();
    if (permission == LocationPermission.denied) {
      final requested = await Geolocator.requestPermission();
      if (requested == LocationPermission.denied ||
          requested == LocationPermission.deniedForever) {
        _sessionId = null;
        return;
      }
    }

    _positionSubscription = Geolocator.getPositionStream(
      locationSettings: const LocationSettings(
        accuracy: LocationAccuracy.high,
        distanceFilter: _distanceFilterMeters,
      ),
    ).listen(_onPosition, onError: (_) {});

    _flushTimer = Timer.periodic(_flushInterval, (_) => _flush());
  }

  Future<void> stop() async {
    await _positionSubscription?.cancel();
    _positionSubscription = null;
    _flushTimer?.cancel();
    _flushTimer = null;
    if (_sessionId != null) {
      await _flush();
    }
    _sessionId = null;
    _pendingPings.clear();
  }

  void _onPosition(Position position) {
    _pendingPings.add(LocationPingItem(
      latitude: position.latitude,
      longitude: position.longitude,
      accuracyMeters: position.accuracy,
      speedMps: position.speed,
      recordedAt: position.timestamp,
    ));
    if (_pendingPings.length > _maxQueueSize) {
      _pendingPings.removeRange(0, _pendingPings.length - _maxQueueSize);
    }
  }

  Future<void> _flush() async {
    final sessionId = _sessionId;
    if (sessionId == null || _pendingPings.isEmpty) return;

    final batch = List<LocationPingItem>.from(_pendingPings);
    try {
      await _repository.sendPings(fieldSessionId: sessionId, pings: batch);
      _pendingPings.removeRange(0, batch.length);
    } catch (_) {
      // Se reintenta en el próximo ciclo; la cola tiene un tope máximo.
    }
  }
}
