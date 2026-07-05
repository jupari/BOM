import 'package:flutter/material.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:go_router/go_router.dart';
import 'package:intl/intl.dart';
import '../visits_cubit.dart';
import '../../../customers/presentation/customers_cubit.dart';
import '../../../../core/widgets/main_menu_back_button.dart';

class VisitsPage extends StatefulWidget {
  const VisitsPage({super.key});

  @override
  State<VisitsPage> createState() => _VisitsPageState();
}

class _VisitsPageState extends State<VisitsPage> {
  String? _selectedStatus;

  @override
  void initState() {
    super.initState();
    context.read<VisitsCubit>().loadVisits();
    context.read<CustomersCubit>().loadCustomers();
  }

  void _showCreateVisitSheet() {
    showModalBottomSheet(
      context: context,
      isScrollControlled: true,
      shape: const RoundedRectangleBorder(
        borderRadius: BorderRadius.vertical(top: Radius.circular(16)),
      ),
      builder: (_) => BlocProvider.value(
        value: context.read<VisitsCubit>(),
        child: BlocProvider.value(
          value: context.read<CustomersCubit>(),
          child: const _CreateVisitSheet(),
        ),
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        leading: const MainMenuBackButton(),
        title: const Text('Visitas'),
        actions: [
          PopupMenuButton<String?>(
            icon: const Icon(Icons.filter_list),
            onSelected: (value) {
              setState(() => _selectedStatus = value);
              context.read<VisitsCubit>().loadVisits(status: value);
            },
            itemBuilder: (_) => [
              const PopupMenuItem(value: null, child: Text('Todas')),
              const PopupMenuItem(value: 'Planned', child: Text('Planificadas')),
              const PopupMenuItem(value: 'InProgress', child: Text('En curso')),
              const PopupMenuItem(value: 'Completed', child: Text('Completadas')),
            ],
          ),
        ],
      ),
      floatingActionButton: FloatingActionButton.extended(
        onPressed: _showCreateVisitSheet,
        icon: const Icon(Icons.add_location_alt),
        label: const Text('Nueva visita'),
      ),
      body: BlocBuilder<VisitsCubit, VisitsState>(
        builder: (context, state) {
          if (state is VisitsLoading) {
            return const Center(child: CircularProgressIndicator());
          }
          if (state is VisitsError) {
            return Center(
              child: Column(
                mainAxisAlignment: MainAxisAlignment.center,
                children: [
                  const Icon(Icons.error_outline, size: 48, color: Colors.red),
                  const SizedBox(height: 8),
                  Text(state.message),
                  const SizedBox(height: 16),
                  ElevatedButton(
                    onPressed: () => context.read<VisitsCubit>().loadVisits(),
                    child: const Text('Reintentar'),
                  ),
                ],
              ),
            );
          }
          if (state is VisitsLoaded) {
            final visits = state.visits;
            if (visits.isEmpty) {
              return Center(
                child: Column(
                  mainAxisAlignment: MainAxisAlignment.center,
                  children: [
                    Icon(Icons.location_off,
                        size: 64,
                        color: Theme.of(context).colorScheme.outline),
                    const SizedBox(height: 12),
                    Text(
                      _selectedStatus != null
                          ? 'No hay visitas con ese estado'
                          : 'No hay visitas programadas',
                      style: Theme.of(context).textTheme.bodyLarge,
                    ),
                  ],
                ),
              );
            }
            return RefreshIndicator(
              onRefresh: () =>
                  context.read<VisitsCubit>().loadVisits(status: _selectedStatus),
              child: ListView.builder(
                padding: const EdgeInsets.all(8),
                itemCount: visits.length,
                itemBuilder: (_, index) =>
                    _VisitCard(visit: visits[index]),
              ),
            );
          }
          return const SizedBox.shrink();
        },
      ),
    );
  }
}

class _CreateVisitSheet extends StatefulWidget {
  const _CreateVisitSheet();

  @override
  State<_CreateVisitSheet> createState() => _CreateVisitSheetState();
}

class _CreateVisitSheetState extends State<_CreateVisitSheet> {
  String? _selectedCustomerId;
  final _notesController = TextEditingController();
  DateTime? _plannedAt;
  bool _saving = false;

  @override
  void dispose() {
    _notesController.dispose();
    super.dispose();
  }

  Future<void> _pickDate() async {
    final now = DateTime.now();
    final date = await showDatePicker(
      context: context,
      initialDate: now,
      firstDate: now,
      lastDate: now.add(const Duration(days: 365)),
    );
    if (date == null) return;
    if (!mounted) return;
    final time = await showTimePicker(
      context: context,
      initialTime: TimeOfDay.fromDateTime(now),
    );
    if (!mounted) return;
    if (time != null) {
      setState(() {
        _plannedAt = DateTime(date.year, date.month, date.day, time.hour, time.minute);
      });
    }
  }

  Future<void> _save() async {
    if (_selectedCustomerId == null) return;
    setState(() => _saving = true);
    final navigator = Navigator.of(context);
    final messenger = ScaffoldMessenger.of(context);
    await context.read<VisitsCubit>().createVisit(
          customerId: _selectedCustomerId!,
          notes: _notesController.text.trim().isEmpty
              ? null
              : _notesController.text.trim(),
          plannedAt: _plannedAt,
        );
    navigator.pop();
    messenger.showSnackBar(
      const SnackBar(content: Text('Visita creada')),
    );
  }

  @override
  Widget build(BuildContext context) {
    final fmt = DateFormat('dd/MM/yyyy HH:mm');

    return Padding(
      padding: EdgeInsets.only(
        left: 16,
        right: 16,
        top: 24,
        bottom: MediaQuery.of(context).viewInsets.bottom + 24,
      ),
      child: Column(
        mainAxisSize: MainAxisSize.min,
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Text('Nueva Visita',
              style: Theme.of(context).textTheme.titleLarge),
          const SizedBox(height: 20),
          BlocBuilder<CustomersCubit, CustomersState>(
            builder: (context, state) {
              final customers =
                  state is CustomersLoaded ? state.customers : <dynamic>[];
              return DropdownButtonFormField<String>(
                value: _selectedCustomerId,
                decoration: const InputDecoration(
                  labelText: 'Cliente *',
                  border: OutlineInputBorder(),
                ),
                hint: const Text('Selecciona un cliente'),
                items: customers
                    .map<DropdownMenuItem<String>>(
                      (c) => DropdownMenuItem(
                        value: c.id as String,
                        child: Text(c.name as String),
                      ),
                    )
                    .toList(),
                onChanged: (val) => setState(() => _selectedCustomerId = val),
              );
            },
          ),
          const SizedBox(height: 12),
          InkWell(
            onTap: _pickDate,
            child: InputDecorator(
              decoration: const InputDecoration(
                labelText: 'Fecha planificada (opcional)',
                border: OutlineInputBorder(),
                suffixIcon: Icon(Icons.calendar_today),
              ),
              child: Text(
                _plannedAt != null
                    ? fmt.format(_plannedAt!)
                    : 'Sin fecha',
                style: TextStyle(
                  color: _plannedAt != null
                      ? null
                      : Theme.of(context).hintColor,
                ),
              ),
            ),
          ),
          const SizedBox(height: 12),
          TextField(
            controller: _notesController,
            decoration: const InputDecoration(
              labelText: 'Notas (opcional)',
              border: OutlineInputBorder(),
            ),
            maxLines: 2,
          ),
          const SizedBox(height: 20),
          SizedBox(
            width: double.infinity,
            child: FilledButton(
              onPressed: (_selectedCustomerId == null || _saving) ? null : _save,
              child: _saving
                  ? const SizedBox(
                      height: 20,
                      width: 20,
                      child: CircularProgressIndicator(
                          strokeWidth: 2, color: Colors.white),
                    )
                  : const Text('Crear Visita'),
            ),
          ),
        ],
      ),
    );
  }
}

class _VisitCard extends StatelessWidget {
  final dynamic visit;
  const _VisitCard({required this.visit});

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

  @override
  Widget build(BuildContext context) {
    final fmt = DateFormat('dd/MM/yyyy HH:mm');
    final color = _statusColor(visit.status);

    return Card(
      margin: const EdgeInsets.symmetric(horizontal: 4, vertical: 6),
      child: ListTile(
        onTap: () => GoRouter.of(context).push('/visits/${visit.id}'),
        leading: CircleAvatar(
          backgroundColor: color.withValues(alpha: 0.15),
          child: Icon(_statusIcon(visit.status), color: color),
        ),
        title: Text(
          visit.customerName,
          style: const TextStyle(fontWeight: FontWeight.w600),
        ),
        subtitle: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            if (visit.visitProjectName != null && visit.visitProjectName!.isNotEmpty)
              Text('Proyecto: ${visit.visitProjectName}',
                  style: const TextStyle(fontWeight: FontWeight.w500)),
            if (visit.scheduledStart != null)
              Text('Programada: ${fmt.format(visit.scheduledStart!.toLocal())}')
            else if (visit.plannedAt != null)
              Text('Planificada: ${fmt.format(visit.plannedAt!.toLocal())}'),
            if (visit.checkInAt != null)
              Text('Check-in: ${fmt.format(visit.checkInAt!.toLocal())}'),
          ],
        ),
        trailing: Chip(
          label: Text(
            _statusLabel(visit.status),
            style: TextStyle(color: color, fontSize: 11),
          ),
          backgroundColor: color.withValues(alpha: 0.1),
          side: BorderSide(color: color.withValues(alpha: 0.3)),
        ),
        isThreeLine: true,
      ),
    );
  }
}
