import '../../../core/models/field_session_model.dart';
import '../../../core/network/dio_client.dart';

class LocationPingItem {
  final double latitude;
  final double longitude;
  final double? accuracyMeters;
  final double? speedMps;
  final DateTime recordedAt;

  LocationPingItem({
    required this.latitude,
    required this.longitude,
    this.accuracyMeters,
    this.speedMps,
    required this.recordedAt,
  });

  Map<String, dynamic> toJson() => {
        'latitude': latitude,
        'longitude': longitude,
        if (accuracyMeters != null) 'accuracyMeters': accuracyMeters,
        if (speedMps != null) 'speedMps': speedMps,
        'recordedAt': recordedAt.toUtc().toIso8601String(),
      };
}

class FieldSessionRepository {
  final DioClient _dioClient;

  FieldSessionRepository({required DioClient dioClient}) : _dioClient = dioClient;

  Future<FieldSessionModel> start({
    required double latitude,
    required double longitude,
  }) async {
    final response = await _dioClient.dio.post(
      '/fieldsessions/start',
      data: {'latitude': latitude, 'longitude': longitude},
    );
    return FieldSessionModel.fromJson(response.data as Map<String, dynamic>);
  }

  Future<FieldSessionModel> end({
    required String sessionId,
    required double latitude,
    required double longitude,
  }) async {
    final response = await _dioClient.dio.post(
      '/fieldsessions/$sessionId/end',
      data: {'latitude': latitude, 'longitude': longitude},
    );
    return FieldSessionModel.fromJson(response.data as Map<String, dynamic>);
  }

  Future<FieldSessionModel?> getMine() async {
    final response = await _dioClient.dio.get('/fieldsessions/mine');
    if (response.statusCode == 204 || response.data == null) return null;
    return FieldSessionModel.fromJson(response.data as Map<String, dynamic>);
  }

  Future<void> sendPings({
    required String fieldSessionId,
    required List<LocationPingItem> pings,
  }) async {
    await _dioClient.dio.post(
      '/location/ping',
      data: {
        'fieldSessionId': fieldSessionId,
        'pings': pings.map((p) => p.toJson()).toList(),
      },
    );
  }
}
