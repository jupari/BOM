import '../../../core/network/dio_client.dart';

class RouteStop {
  final String customerId;
  final String customerName;
  final String address;
  final double latitude;
  final double longitude;
  final int priority;
  final String priorityReason;
  final double? overdueBalance;

  const RouteStop({
    required this.customerId,
    required this.customerName,
    required this.address,
    required this.latitude,
    required this.longitude,
    required this.priority,
    required this.priorityReason,
    this.overdueBalance,
  });

  factory RouteStop.fromJson(Map<String, dynamic> json) => RouteStop(
        customerId: json['customerId'] as String,
        customerName: json['customerName'] as String,
        address: json['address'] as String,
        latitude: (json['latitude'] as num).toDouble(),
        longitude: (json['longitude'] as num).toDouble(),
        priority: json['priority'] as int,
        priorityReason: json['priorityReason'] as String,
        overdueBalance: (json['overdueBalance'] as num?)?.toDouble(),
      );
}

class OptimizedRoute {
  final String agentId;
  final String agentName;
  final DateTime date;
  final List<RouteStop> stops;
  final int estimatedMinutes;

  const OptimizedRoute({
    required this.agentId,
    required this.agentName,
    required this.date,
    required this.stops,
    required this.estimatedMinutes,
  });

  factory OptimizedRoute.fromJson(Map<String, dynamic> json) => OptimizedRoute(
        agentId: json['agentId'] as String,
        agentName: json['agentName'] as String,
        date: DateTime.parse(json['date'] as String),
        stops: (json['stops'] as List<dynamic>)
            .map((s) => RouteStop.fromJson(s as Map<String, dynamic>))
            .toList(),
        estimatedMinutes: json['estimatedMinutes'] as int,
      );
}

class AiRepository {
  final DioClient _dioClient;

  AiRepository(this._dioClient);

  Future<OptimizedRoute> getRouteSuggestion({DateTime? date}) async {
    final params = <String, dynamic>{
      if (date != null) 'date': date.toIso8601String().substring(0, 10),
    };
    final response = await _dioClient.get<Map<String, dynamic>>(
      '/ai/route-suggestion',
      queryParameters: params,
    );
    return OptimizedRoute.fromJson(response);
  }
}
