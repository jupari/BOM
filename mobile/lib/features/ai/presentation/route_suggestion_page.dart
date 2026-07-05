import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:intl/intl.dart';
import '../data/ai_repository.dart';
import '../../../core/widgets/main_menu_back_button.dart';

class RouteSuggestionPage extends StatefulWidget {
  const RouteSuggestionPage({super.key});

  @override
  State<RouteSuggestionPage> createState() => _RouteSuggestionPageState();
}

class _RouteSuggestionPageState extends State<RouteSuggestionPage> {
  late AiRepository _repo;
  OptimizedRoute? _route;
  bool _loading = true;
  String? _error;

  @override
  void didChangeDependencies() {
    super.didChangeDependencies();
    _repo = context.read<AiRepository>();
  }

  @override
  void initState() {
    super.initState();
    WidgetsBinding.instance.addPostFrameCallback((_) => _load());
  }

  Future<void> _load() async {
    setState(() {
      _loading = true;
      _error = null;
    });
    try {
      final route = await _repo.getRouteSuggestion();
      if (!mounted) return;
      setState(() => _route = route);
    } catch (e) {
      if (!mounted) return;
      setState(() => _error = e.toString());
    } finally {
      if (mounted) setState(() => _loading = false);
    }
  }

  Color _priorityColor(int priority) => switch (priority) {
        1 => Colors.red,
        2 => Colors.orange,
        3 => Colors.amber,
        _ => Colors.blue,
      };

  void _copyCoords(BuildContext ctx, RouteStop stop) {
    Clipboard.setData(
        ClipboardData(text: '${stop.latitude},${stop.longitude}'));
    ScaffoldMessenger.of(ctx).showSnackBar(
      const SnackBar(content: Text('Coordenadas copiadas')),
    );
  }

  @override
  Widget build(BuildContext context) {
    final fmt = NumberFormat.currency(locale: 'es_CO', symbol: '\$');
    return Scaffold(
      appBar: AppBar(
        leading: const MainMenuBackButton(),
        title: const Text('Ruta sugerida'),
        actions: [
          IconButton(icon: const Icon(Icons.refresh), onPressed: _load),
        ],
      ),
      body: _loading
          ? const Center(child: CircularProgressIndicator())
          : _error != null
              ? Center(
                  child: Column(
                    mainAxisAlignment: MainAxisAlignment.center,
                    children: [
                      Text(_error!),
                      ElevatedButton(
                          onPressed: _load, child: const Text('Reintentar')),
                    ],
                  ),
                )
              : _route == null || _route!.stops.isEmpty
                  ? const Center(
                      child: Text('No hay clientes asignados para hoy'))
                  : Column(
                      children: [
                        Container(
                          width: double.infinity,
                          color:
                              Theme.of(context).colorScheme.primaryContainer,
                          padding: const EdgeInsets.all(16),
                          child: Text(
                            '${_route!.stops.length} paradas · ~${_route!.estimatedMinutes} min estimados',
                            style: Theme.of(context).textTheme.bodyMedium,
                          ),
                        ),
                        Expanded(
                          child: ReorderableListView.builder(
                            itemCount: _route!.stops.length,
                            onReorder: (oldIdx, newIdx) {
                              setState(() {
                                final stops =
                                    List<RouteStop>.from(_route!.stops);
                                final item = stops.removeAt(oldIdx);
                                stops.insert(
                                    newIdx > oldIdx ? newIdx - 1 : newIdx,
                                    item);
                                _route = OptimizedRoute(
                                  agentId: _route!.agentId,
                                  agentName: _route!.agentName,
                                  date: _route!.date,
                                  stops: stops,
                                  estimatedMinutes: _route!.estimatedMinutes,
                                );
                              });
                            },
                            itemBuilder: (ctx, i) {
                              final stop = _route!.stops[i];
                              return Card(
                                key: ValueKey(stop.customerId),
                                margin: const EdgeInsets.symmetric(
                                    horizontal: 12, vertical: 4),
                                child: ListTile(
                                  leading: CircleAvatar(
                                    backgroundColor:
                                        _priorityColor(stop.priority),
                                    child: Text(
                                      '${i + 1}',
                                      style: const TextStyle(
                                          color: Colors.white,
                                          fontWeight: FontWeight.bold),
                                    ),
                                  ),
                                  title: Text(stop.customerName,
                                      style: const TextStyle(
                                          fontWeight: FontWeight.w600)),
                                  subtitle: Column(
                                    crossAxisAlignment:
                                        CrossAxisAlignment.start,
                                    children: [
                                      Text(stop.priorityReason),
                                      if (stop.overdueBalance != null)
                                        Text(
                                          fmt.format(stop.overdueBalance),
                                          style: const TextStyle(
                                              color: Colors.red,
                                              fontWeight: FontWeight.bold),
                                        ),
                                      Text(
                                        '${stop.latitude.toStringAsFixed(5)}, ${stop.longitude.toStringAsFixed(5)}',
                                        style: const TextStyle(
                                            fontSize: 11, color: Colors.grey),
                                      ),
                                    ],
                                  ),
                                  trailing: IconButton(
                                    icon: const Icon(Icons.copy_outlined,
                                        size: 18),
                                    tooltip: 'Copiar coordenadas',
                                    onPressed: () =>
                                        _copyCoords(context, stop),
                                  ),
                                ),
                              );
                            },
                          ),
                        ),
                      ],
                    ),
    );
  }
}
