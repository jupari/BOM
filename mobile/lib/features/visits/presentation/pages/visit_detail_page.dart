import 'package:flutter/material.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:geolocator/geolocator.dart';
import 'package:image_picker/image_picker.dart';
import 'package:intl/intl.dart';
import '../visits_cubit.dart';
import '../../data/visits_repository.dart';
import '../../../../core/models/visit_model.dart';
import '../../../../core/models/visit_evidence_model.dart';

class VisitDetailPage extends StatefulWidget {
  final String visitId;
  const VisitDetailPage({super.key, required this.visitId});

  @override
  State<VisitDetailPage> createState() => _VisitDetailPageState();
}

class _VisitDetailPageState extends State<VisitDetailPage> {
  VisitModel? _visit;
  bool _loading = false;
  late VisitsCubit _cubit;
  late VisitsRepository _repository;

  List<VisitEvidenceModel> _evidence = [];
  bool _loadingEvidence = false;
  bool _uploadingEvidence = false;

  @override
  void didChangeDependencies() {
    super.didChangeDependencies();
    _cubit = context.read<VisitsCubit>();
    _repository = context.read<VisitsRepository>();
  }

  @override
  void initState() {
    super.initState();
    _loadVisit();
    _loadEvidence();
  }

  void _loadVisit() {
    final state = context.read<VisitsCubit>().state;
    if (state is VisitsLoaded) {
      setState(() {
        _visit = state.visits.firstWhere(
          (v) => v.id == widget.visitId,
          orElse: () => state.visits.first,
        );
      });
    }
  }

  Future<void> _loadEvidence() async {
    setState(() => _loadingEvidence = true);
    try {
      final evidence = await _repository.getEvidence(widget.visitId);
      if (mounted) setState(() => _evidence = evidence);
    } catch (_) {
      // Si falla la carga, se puede reintentar manualmente
    } finally {
      if (mounted) setState(() => _loadingEvidence = false);
    }
  }

  Future<Position?> _getLocation() async {
    final permission = await Geolocator.checkPermission();
    if (permission == LocationPermission.denied) {
      final requested = await Geolocator.requestPermission();
      if (requested == LocationPermission.denied ||
          requested == LocationPermission.deniedForever) {
        return null;
      }
    }
    return Geolocator.getCurrentPosition(
      desiredAccuracy: LocationAccuracy.high,
    );
  }

  Future<void> _checkIn() async {
    setState(() => _loading = true);
    final messenger = ScaffoldMessenger.of(context);
    try {
      final pos = await _getLocation();
      if (!mounted) return;
      if (pos == null) {
        messenger.showSnackBar(
          const SnackBar(content: Text('No se pudo obtener la ubicación')),
        );
        return;
      }
      final updated = await _cubit.checkIn(
        visitId: widget.visitId,
        latitude: pos.latitude,
        longitude: pos.longitude,
      );
      if (mounted) {
        setState(() => _visit = updated);
        messenger.showSnackBar(
          const SnackBar(content: Text('Check-in registrado')),
        );
      }
    } finally {
      if (mounted) setState(() => _loading = false);
    }
  }

  Future<void> _checkOut() async {
    if (_evidence.isEmpty) {
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(
          content: Text('Agrega al menos una evidencia antes de cerrar la visita'),
        ),
      );
      return;
    }

    setState(() => _loading = true);
    final messenger = ScaffoldMessenger.of(context);
    try {
      final pos = await _getLocation();
      if (!mounted) return;
      if (pos == null) {
        messenger.showSnackBar(
          const SnackBar(content: Text('No se pudo obtener la ubicación')),
        );
        return;
      }
      final updated = await _cubit.checkOut(
        visitId: widget.visitId,
        latitude: pos.latitude,
        longitude: pos.longitude,
      );
      if (mounted) {
        setState(() => _visit = updated);
        messenger.showSnackBar(
          const SnackBar(content: Text('Check-out registrado')),
        );
      }
    } catch (e) {
      messenger.showSnackBar(SnackBar(content: Text('Error: $e')));
    } finally {
      if (mounted) setState(() => _loading = false);
    }
  }

  Future<void> _addEvidence(ImageSource source) async {
    final picker = ImagePicker();
    final messenger = ScaffoldMessenger.of(context);
    try {
      final photo = await picker.pickImage(source: source, imageQuality: 75);
      if (photo == null) return;

      setState(() => _uploadingEvidence = true);
      final pos = await _getLocation();
      final bytes = await photo.readAsBytes();

      final uploaded = await _repository.uploadEvidence(
        visitId: widget.visitId,
        fileBytes: bytes,
        fileName: photo.name,
        latitude: pos?.latitude,
        longitude: pos?.longitude,
      );

      if (mounted) {
        setState(() => _evidence = [..._evidence, uploaded]);
        messenger.showSnackBar(const SnackBar(content: Text('Evidencia agregada')));
      }
    } catch (e) {
      messenger.showSnackBar(SnackBar(content: Text('Error al subir evidencia: $e')));
    } finally {
      if (mounted) setState(() => _uploadingEvidence = false);
    }
  }

  void _showEvidenceSourceSheet() {
    showModalBottomSheet(
      context: context,
      builder: (_) => SafeArea(
        child: Column(
          mainAxisSize: MainAxisSize.min,
          children: [
            ListTile(
              leading: const Icon(Icons.photo_camera),
              title: const Text('Tomar foto'),
              onTap: () {
                Navigator.pop(context);
                _addEvidence(ImageSource.camera);
              },
            ),
            ListTile(
              leading: const Icon(Icons.photo_library),
              title: const Text('Elegir de galería'),
              onTap: () {
                Navigator.pop(context);
                _addEvidence(ImageSource.gallery);
              },
            ),
          ],
        ),
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    final visit = _visit;
    if (visit == null) {
      return const Scaffold(body: Center(child: CircularProgressIndicator()));
    }

    final fmt = DateFormat('dd/MM/yyyy HH:mm');

    return Scaffold(
      appBar: AppBar(title: Text(visit.customerName)),
      body: ListView(
        padding: const EdgeInsets.all(16),
        children: [
          _InfoCard(
            title: 'Estado',
            value: _statusLabel(visit.status),
            icon: _statusIcon(visit.status),
            color: _statusColor(visit.status),
          ),
          if (visit.visitProjectName != null && visit.visitProjectName!.isNotEmpty)
            _InfoCard(
              title: 'Proyecto',
              value: visit.visitProjectName!,
              icon: Icons.folder_special,
            ),
          if (visit.scheduledStart != null)
            _InfoCard(
              title: 'Ventana programada',
              value: visit.scheduledEnd != null
                  ? '${fmt.format(visit.scheduledStart!.toLocal())} - ${DateFormat('HH:mm').format(visit.scheduledEnd!.toLocal())}'
                  : fmt.format(visit.scheduledStart!.toLocal()),
              icon: Icons.calendar_today,
            )
          else if (visit.plannedAt != null)
            _InfoCard(
              title: 'Fecha planificada',
              value: fmt.format(visit.plannedAt!.toLocal()),
              icon: Icons.calendar_today,
            ),
          if (visit.assignedByUserName != null && visit.assignedByUserName!.isNotEmpty)
            _InfoCard(
              title: 'Programada por',
              value: visit.assignedByUserName!,
              icon: Icons.person_outline,
            ),
          if (visit.notes != null && visit.notes!.isNotEmpty)
            _InfoCard(
              title: 'Notas',
              value: visit.notes!,
              icon: Icons.notes,
            ),
          if (visit.checkInAt != null) ...[
            const Divider(),
            _InfoCard(
              title: 'Check-in',
              value: fmt.format(visit.checkInAt!.toLocal()),
              icon: Icons.login,
              color: Colors.green,
            ),
            if (visit.checkInLatitude != null)
              _InfoCard(
                title: 'Coordenadas de entrada',
                value:
                    '${visit.checkInLatitude!.toStringAsFixed(6)}, ${visit.checkInLongitude!.toStringAsFixed(6)}',
                icon: Icons.location_on,
              ),
            if (visit.checkInWithinGeofence != null) _GeofenceCard(visit: visit),
          ],
          if (visit.checkOutAt != null) ...[
            _InfoCard(
              title: 'Check-out',
              value: fmt.format(visit.checkOutAt!.toLocal()),
              icon: Icons.logout,
              color: Colors.blue,
            ),
            if (visit.checkOutLatitude != null)
              _InfoCard(
                title: 'Coordenadas de salida',
                value:
                    '${visit.checkOutLatitude!.toStringAsFixed(6)}, ${visit.checkOutLongitude!.toStringAsFixed(6)}',
                icon: Icons.location_on,
              ),
          ],
          if (!visit.isPlanned) ...[
            const Divider(),
            _EvidenceSection(
              evidence: _evidence,
              loading: _loadingEvidence,
              uploading: _uploadingEvidence,
              canAdd: visit.isInProgress,
              onAdd: _showEvidenceSourceSheet,
            ),
          ],
          const SizedBox(height: 24),
          if (_loading)
            const Center(child: CircularProgressIndicator())
          else if (visit.isPlanned)
            FilledButton.icon(
              onPressed: _checkIn,
              icon: const Icon(Icons.login),
              label: const Text('Hacer Check-in'),
              style: FilledButton.styleFrom(
                minimumSize: const Size.fromHeight(48),
                backgroundColor: Colors.green,
              ),
            )
          else if (visit.isInProgress) ...[
            FilledButton.icon(
              onPressed: _checkOut,
              icon: const Icon(Icons.logout),
              label: const Text('Hacer Check-out'),
              style: FilledButton.styleFrom(
                minimumSize: const Size.fromHeight(48),
                backgroundColor: Colors.blue,
              ),
            ),
            if (_evidence.isEmpty && !_loadingEvidence)
              const Padding(
                padding: EdgeInsets.only(top: 8),
                child: Text(
                  'Debes agregar al menos una evidencia para cerrar la visita',
                  style: TextStyle(fontSize: 12, color: Colors.orange),
                  textAlign: TextAlign.center,
                ),
              ),
          ],
        ],
      ),
    );
  }

  Color _statusColor(String status) => switch (status) {
        'InProgress' => Colors.green,
        'Completed' => Colors.blue,
        'Cancelled' => Colors.red,
        _ => Colors.orange,
      };

  IconData _statusIcon(String status) => switch (status) {
        'InProgress' => Icons.radio_button_checked,
        'Completed' => Icons.check_circle,
        'Cancelled' => Icons.cancel,
        _ => Icons.schedule,
      };

  String _statusLabel(String status) => switch (status) {
        'InProgress' => 'En curso',
        'Completed' => 'Completada',
        'Cancelled' => 'Cancelada',
        _ => 'Planificada',
      };
}

class _GeofenceCard extends StatelessWidget {
  final VisitModel visit;
  const _GeofenceCard({required this.visit});

  @override
  Widget build(BuildContext context) {
    final within = visit.checkInWithinGeofence == true;
    final distance = visit.checkInDistanceMeters;
    return _InfoCard(
      title: 'Ubicación del check-in',
      value: within
          ? 'Dentro del rango esperado${distance != null ? ' (${distance.toStringAsFixed(0)} m)' : ''}'
          : 'Fuera del rango esperado${distance != null ? ' (${distance.toStringAsFixed(0)} m)' : ''}',
      icon: within ? Icons.verified : Icons.warning_amber,
      color: within ? Colors.green : Colors.orange,
    );
  }
}

class _EvidenceSection extends StatelessWidget {
  final List<VisitEvidenceModel> evidence;
  final bool loading;
  final bool uploading;
  final bool canAdd;
  final VoidCallback onAdd;

  const _EvidenceSection({
    required this.evidence,
    required this.loading,
    required this.uploading,
    required this.canAdd,
    required this.onAdd,
  });

  @override
  Widget build(BuildContext context) {
    return Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        Row(
          mainAxisAlignment: MainAxisAlignment.spaceBetween,
          children: [
            Text('Evidencia (${evidence.length})',
                style: Theme.of(context).textTheme.titleMedium),
            if (canAdd)
              TextButton.icon(
                onPressed: uploading ? null : onAdd,
                icon: uploading
                    ? const SizedBox(
                        height: 16,
                        width: 16,
                        child: CircularProgressIndicator(strokeWidth: 2))
                    : const Icon(Icons.add_a_photo),
                label: const Text('Agregar'),
              ),
          ],
        ),
        const SizedBox(height: 8),
        if (loading)
          const Center(child: CircularProgressIndicator())
        else if (evidence.isEmpty)
          Text(
            'Sin evidencia registrada',
            style: TextStyle(color: Theme.of(context).colorScheme.outline),
          )
        else
          GridView.builder(
            shrinkWrap: true,
            physics: const NeverScrollableScrollPhysics(),
            gridDelegate: const SliverGridDelegateWithFixedCrossAxisCount(
              crossAxisCount: 3,
              crossAxisSpacing: 8,
              mainAxisSpacing: 8,
            ),
            itemCount: evidence.length,
            itemBuilder: (_, index) {
              final item = evidence[index];
              return ClipRRect(
                borderRadius: BorderRadius.circular(8),
                child: Image.network(
                  item.fileUrl,
                  fit: BoxFit.cover,
                  errorBuilder: (_, _, _) => Container(
                    color: Colors.grey.shade200,
                    child: const Icon(Icons.broken_image, color: Colors.grey),
                  ),
                ),
              );
            },
          ),
      ],
    );
  }
}

class _InfoCard extends StatelessWidget {
  final String title;
  final String value;
  final IconData icon;
  final Color? color;

  const _InfoCard({
    required this.title,
    required this.value,
    required this.icon,
    this.color,
  });

  @override
  Widget build(BuildContext context) {
    final iconColor = color ?? Theme.of(context).colorScheme.primary;
    return Padding(
      padding: const EdgeInsets.symmetric(vertical: 6),
      child: Row(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Icon(icon, color: iconColor, size: 20),
          const SizedBox(width: 12),
          Expanded(
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Text(title,
                    style: TextStyle(
                        fontSize: 12,
                        color: Theme.of(context).colorScheme.outline)),
                Text(value,
                    style: const TextStyle(
                        fontSize: 15, fontWeight: FontWeight.w500)),
              ],
            ),
          ),
        ],
      ),
    );
  }
}
