import 'package:flutter/material.dart';
import 'package:geolocator/geolocator.dart';
import 'package:intl/intl.dart';
import '../../../../core/services/location_service.dart';

class KilometrajePage extends StatefulWidget {
  final Function(double, double) onCalculatedDistance;

  const KilometrajePage({
    Key? key,
    required this.onCalculatedDistance,
  }) : super(key: key);

  @override
  State<KilometrajePage> createState() => _KilometrajePagState();
}

class _KilometrajePagState extends State<KilometrajePage> {
  final _locationService = LocationService();
  final _destinationController = TextEditingController();
  final _manualKmController = TextEditingController();

  Position? _currentLocation;
  double _calculatedKm = 0;
  double _suggestedAmount = 0;
  bool _isLoadingLocation = false;
  bool _isUsingManualInput = false;

  @override
  void initState() {
    super.initState();
    _loadCurrentLocation();
  }

  @override
  void dispose() {
    _destinationController.dispose();
    _manualKmController.dispose();
    super.dispose();
  }

  Future<void> _loadCurrentLocation() async {
    setState(() {
      _isLoadingLocation = true;
    });

    try {
      final position = await _locationService.getCurrentLocation();
      if (position != null) {
        setState(() {
          _currentLocation = position;
        });
      } else {
        ScaffoldMessenger.of(context).showSnackBar(
          const SnackBar(
            content: Text('No se pudo obtener la ubicación actual'),
            backgroundColor: Colors.orange,
          ),
        );
      }
    } finally {
      setState(() {
        _isLoadingLocation = false;
      });
    }
  }

  void _calculateDistance() {
    // Mock: Simular cálculo de distancia
    if (_destinationController.text.isEmpty) {
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(
          content: Text('Ingresa un destino'),
          duration: Duration(seconds: 2),
        ),
      );
      return;
    }

    setState(() {
      // Simular distancia (en un app real, usaría Google Maps Directions API)
      _calculatedKm = 25.5; // Ejemplo: 25.5 km
      _suggestedAmount = _locationService.calculateSuggestedAmount(_calculatedKm);
    });

    ScaffoldMessenger.of(context).showSnackBar(
      const SnackBar(
        content: Text('Distancia calculada'),
        duration: Duration(seconds: 2),
      ),
    );
  }

  void _useCalculation() {
    if (_calculatedKm > 0) {
      widget.onCalculatedDistance(_calculatedKm, _suggestedAmount);
      Navigator.pop(context);
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text('Cálculo de Kilómetros'),
        elevation: 0,
      ),
      body: SingleChildScrollView(
        child: Padding(
          padding: const EdgeInsets.all(24),
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              if (!_isUsingManualInput) ...[
                // Google Maps placeholder
                Container(
                  width: double.infinity,
                  height: 250,
                  decoration: BoxDecoration(
                    color: Colors.grey[300],
                    borderRadius: BorderRadius.circular(12),
                  ),
                  child: _currentLocation == null
                      ? Column(
                          mainAxisAlignment: MainAxisAlignment.center,
                          children: [
                            Icon(
                              Icons.location_on_outlined,
                              size: 48,
                              color: Colors.grey[600],
                            ),
                            const SizedBox(height: 8),
                            Text(
                              'Mapa de Google',
                              style: TextStyle(color: Colors.grey[600]),
                            ),
                            const SizedBox(height: 4),
                            Text(
                              '(Requiere API key configurada)',
                              style: TextStyle(
                                color: Colors.grey[500],
                                fontSize: 12,
                              ),
                            ),
                          ],
                        )
                      : Column(
                          mainAxisAlignment: MainAxisAlignment.center,
                          children: [
                            Icon(
                              Icons.location_on,
                              size: 48,
                              color: Theme.of(context).colorScheme.primary,
                            ),
                            const SizedBox(height: 8),
                            Text(
                              'Ubicación actual cargada',
                              style: TextStyle(
                                color: Theme.of(context).colorScheme.primary,
                                fontWeight: FontWeight.w600,
                              ),
                            ),
                            const SizedBox(height: 4),
                            Text(
                              '${_currentLocation!.latitude.toStringAsFixed(4)}, '
                              '${_currentLocation!.longitude.toStringAsFixed(4)}',
                              style: TextStyle(
                                color: Colors.grey[600],
                                fontSize: 12,
                              ),
                            ),
                          ],
                        ),
                ),
                const SizedBox(height: 24),

                // Destination input
                Text(
                  'Destino',
                  style: Theme.of(context).textTheme.labelLarge,
                ),
                const SizedBox(height: 8),
                TextField(
                  controller: _destinationController,
                  decoration: InputDecoration(
                    hintText: 'Ej: Calle 50 #10-20, Bogotá',
                    prefixIcon: const Icon(Icons.location_on_outlined),
                    border: OutlineInputBorder(
                      borderRadius: BorderRadius.circular(8),
                    ),
                  ),
                  onChanged: (_) {
                    setState(() {
                      _calculatedKm = 0;
                      _suggestedAmount = 0;
                    });
                  },
                ),
                const SizedBox(height: 24),

                // Calculate button
                SizedBox(
                  width: double.infinity,
                  child: ElevatedButton.icon(
                    onPressed:
                        _currentLocation == null ? null : _calculateDistance,
                    icon: const Icon(Icons.calculate),
                    label: const Text('Calcular Distancia'),
                  ),
                ),
              ] else ...[
                // Manual input
                Text(
                  'Ingresar Kilómetros Manualmente',
                  style: Theme.of(context).textTheme.titleMedium?.copyWith(
                        fontWeight: FontWeight.bold,
                      ),
                ),
                const SizedBox(height: 16),
                TextField(
                  controller: _manualKmController,
                  keyboardType:
                      const TextInputType.numberWithOptions(decimal: true),
                  decoration: InputDecoration(
                    hintText: '25.5',
                    labelText: 'Kilómetros',
                    suffixText: 'km',
                    prefixIcon: const Icon(Icons.straighten),
                    border: OutlineInputBorder(
                      borderRadius: BorderRadius.circular(8),
                    ),
                  ),
                  onChanged: (_) {
                    final km = double.tryParse(_manualKmController.text) ?? 0;
                    setState(() {
                      _calculatedKm = km;
                      _suggestedAmount =
                          _locationService.calculateSuggestedAmount(km);
                    });
                  },
                ),
                const SizedBox(height: 24),
              ],

              // Result display
              if (_calculatedKm > 0) ...[
                Card(
                  color: Colors.green[50],
                  shape: RoundedRectangleBorder(
                    side: BorderSide(color: Colors.green[300]!),
                    borderRadius: BorderRadius.circular(12),
                  ),
                  child: Padding(
                    padding: const EdgeInsets.all(16),
                    child: Column(
                      children: [
                        Text(
                          'Cálculo de tarifa',
                          style: Theme.of(context)
                              .textTheme
                              .labelMedium
                              ?.copyWith(color: Colors.green[700]),
                        ),
                        const SizedBox(height: 12),
                        Row(
                          mainAxisAlignment: MainAxisAlignment.spaceAround,
                          children: [
                            Column(
                              children: [
                                Text(
                                  _calculatedKm.toStringAsFixed(1),
                                  style: Theme.of(context)
                                      .textTheme
                                      .headlineSmall
                                      ?.copyWith(
                                        color: Colors.green[700],
                                        fontWeight: FontWeight.bold,
                                      ),
                                ),
                                Text(
                                  'Kilómetros',
                                  style: Theme.of(context)
                                      .textTheme
                                      .bodySmall
                                      ?.copyWith(color: Colors.green[600]),
                                ),
                              ],
                            ),
                            Icon(
                              Icons.arrow_forward,
                              color: Colors.green[700],
                            ),
                            Column(
                              children: [
                                Text(
                                  NumberFormat('#,##0', 'es_CO')
                                      .format(_suggestedAmount),
                                  style: Theme.of(context)
                                      .textTheme
                                      .headlineSmall
                                      ?.copyWith(
                                        color: Colors.green[700],
                                        fontWeight: FontWeight.bold,
                                      ),
                                ),
                                Text(
                                  'COP sugeridos',
                                  style: Theme.of(context)
                                      .textTheme
                                      .bodySmall
                                      ?.copyWith(color: Colors.green[600]),
                                ),
                              ],
                            ),
                          ],
                        ),
                      ],
                    ),
                  ),
                ),
                const SizedBox(height: 24),
                SizedBox(
                  width: double.infinity,
                  child: ElevatedButton(
                    onPressed: _useCalculation,
                    child: const Text('Usar este cálculo'),
                  ),
                ),
                const SizedBox(height: 12),
              ],

              // Toggle manual input
              Center(
                child: OutlinedButton.icon(
                  onPressed: () {
                    setState(() {
                      _isUsingManualInput = !_isUsingManualInput;
                      _calculatedKm = 0;
                      _suggestedAmount = 0;
                    });
                  },
                  icon: Icon(
                    _isUsingManualInput
                        ? Icons.map_outlined
                        : Icons.edit_outlined,
                  ),
                  label: Text(
                    _isUsingManualInput
                        ? 'Usar mapa'
                        : 'Ingresar manualmente',
                  ),
                ),
              ),

              // Manual input button
              if (_isUsingManualInput && _calculatedKm > 0) ...[
                const SizedBox(height: 24),
                SizedBox(
                  width: double.infinity,
                  child: ElevatedButton(
                    onPressed: _useCalculation,
                    child: const Text('Usar este cálculo'),
                  ),
                ),
              ],
            ],
          ),
        ),
      ),
    );
  }
}
