import 'package:geolocator/geolocator.dart';

class LocationService {
  static final LocationService _instance = LocationService._internal();

  factory LocationService() {
    return _instance;
  }

  LocationService._internal();

  Future<bool> checkPermission() async {
    final permission = await Geolocator.checkPermission();
    if (permission == LocationPermission.denied) {
      final result = await Geolocator.requestPermission();
      return result == LocationPermission.whileInUse ||
          result == LocationPermission.always;
    } else if (permission == LocationPermission.deniedForever) {
      return false;
    }
    return true;
  }

  Future<Position?> getCurrentLocation() async {
    try {
      final hasPermission = await checkPermission();
      if (!hasPermission) {
        return null;
      }

      final position = await Geolocator.getCurrentPosition(
        desiredAccuracy: LocationAccuracy.high,
        timeLimit: const Duration(seconds: 10),
      );
      return position;
    } catch (e) {
      print('Error getting location: $e');
      return null;
    }
  }

  /// Calcula la distancia en km entre dos puntos
  double calculateDistance(
    double startLat,
    double startLng,
    double endLat,
    double endLng,
  ) {
    return Geolocator.distanceBetween(
          startLat,
          startLng,
          endLat,
          endLng,
        ) /
        1000; // Convertir metros a km
  }

  /// Sugerir tarifa basada en distancia
  double calculateSuggestedAmount(double kilometers, {String currency = 'COP'}) {
    // Tarifa sugerida: $5000 COP por km base
    const ratePerKm = 5000.0;
    return kilometers * ratePerKm;
  }
}

class PlaceSearchResult {
  final String placeId;
  final String name;
  final String description;
  final double latitude;
  final double longitude;

  PlaceSearchResult({
    required this.placeId,
    required this.name,
    required this.description,
    required this.latitude,
    required this.longitude,
  });
}
