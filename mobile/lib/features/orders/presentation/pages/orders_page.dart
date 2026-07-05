import 'package:flutter/material.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:go_router/go_router.dart';
import 'package:intl/intl.dart';
import '../orders_cubit.dart';
import '../../../customers/presentation/customers_cubit.dart';
import '../../../../core/widgets/main_menu_back_button.dart';

class OrdersPage extends StatefulWidget {
  const OrdersPage({super.key});

  @override
  State<OrdersPage> createState() => _OrdersPageState();
}

class _OrdersPageState extends State<OrdersPage> {
  DateTimeRange? _dateRange;

  @override
  void initState() {
    super.initState();
    _loadOrders();
    context.read<CustomersCubit>().loadCustomers();
  }

  void _loadOrders() {
    context.read<OrdersCubit>().loadOrders(
          fromDate: _dateRange?.start,
          toDate: _dateRange?.end,
        );
  }

  Future<void> _pickDateRange() async {
    final now = DateTime.now();
    final picked = await showDateRangePicker(
      context: context,
      firstDate: DateTime(now.year - 2),
      lastDate: DateTime(now.year + 1),
      initialDateRange: _dateRange,
    );
    if (picked != null) {
      setState(() => _dateRange = picked);
      _loadOrders();
    }
  }

  void _clearDateRange() {
    setState(() => _dateRange = null);
    _loadOrders();
  }

  void _showCustomerPicker() {
    showModalBottomSheet(
      context: context,
      isScrollControlled: true,
      shape: const RoundedRectangleBorder(
        borderRadius: BorderRadius.vertical(top: Radius.circular(16)),
      ),
      builder: (_) => BlocProvider.value(
        value: context.read<CustomersCubit>(),
        child: const _CustomerPickerSheet(),
      ),
    );
  }

  Color _statusColor(String status) => switch (status) {
        'Confirmed' => Colors.blue,
        'Delivered' => Colors.green,
        'Cancelled' => Colors.red,
        _ => Colors.orange,
      };

  String _statusLabel(String status) => switch (status) {
        'Confirmed' => 'Confirmado',
        'Delivered' => 'Entregado',
        'Cancelled' => 'Cancelado',
        _ => 'Borrador',
      };

  @override
  Widget build(BuildContext context) {
    final currencyFmt = NumberFormat.currency(locale: 'es_CO', symbol: '\$');

    return Scaffold(
      appBar: AppBar(
        leading: const MainMenuBackButton(),
        title: const Text('Pedidos'),
        actions: [
          IconButton(
            icon: Icon(_dateRange != null
                ? Icons.filter_alt
                : Icons.filter_alt_outlined),
            tooltip: 'Filtrar por fecha',
            onPressed: _pickDateRange,
          ),
        ],
      ),
      floatingActionButton: FloatingActionButton.extended(
        onPressed: _showCustomerPicker,
        icon: const Icon(Icons.shopping_cart),
        label: const Text('Nuevo pedido'),
      ),
      body: Column(
        children: [
          if (_dateRange != null)
            Padding(
              padding: const EdgeInsets.fromLTRB(12, 8, 12, 0),
              child: Align(
                alignment: Alignment.centerLeft,
                child: Chip(
                  avatar: const Icon(Icons.date_range, size: 16),
                  label: Text(
                    '${DateFormat('dd/MM/yy').format(_dateRange!.start)} - ${DateFormat('dd/MM/yy').format(_dateRange!.end)}',
                    style: const TextStyle(fontSize: 12),
                  ),
                  onDeleted: _clearDateRange,
                ),
              ),
            ),
          Expanded(
            child: BlocBuilder<OrdersCubit, OrdersState>(
              builder: (context, state) {
                if (state is OrdersLoading) {
                  return const Center(child: CircularProgressIndicator());
                }
                if (state is OrdersError) {
                  return Center(
                    child: Column(
                      mainAxisAlignment: MainAxisAlignment.center,
                      children: [
                        const Icon(Icons.error_outline,
                            size: 48, color: Colors.red),
                        const SizedBox(height: 8),
                        Text(state.message),
                        const SizedBox(height: 16),
                        ElevatedButton(
                          onPressed: _loadOrders,
                          child: const Text('Reintentar'),
                        ),
                      ],
                    ),
                  );
                }
                if (state is OrdersLoaded) {
                  if (state.orders.isEmpty) {
                    return Center(
                      child: Column(
                        mainAxisAlignment: MainAxisAlignment.center,
                        children: [
                          Icon(Icons.shopping_bag_outlined,
                              size: 64,
                              color: Theme.of(context).colorScheme.outline),
                          const SizedBox(height: 12),
                          const Text('No hay pedidos registrados'),
                        ],
                      ),
                    );
                  }
                  return RefreshIndicator(
                    onRefresh: () async => _loadOrders(),
                    child: ListView.builder(
                      padding: const EdgeInsets.all(8),
                      itemCount: state.orders.length,
                      itemBuilder: (_, i) {
                        final o = state.orders[i];
                        final color = _statusColor(o.status);
                        return Card(
                          margin: const EdgeInsets.symmetric(
                              horizontal: 4, vertical: 6),
                          child: ListTile(
                            onTap: () async {
                              await context.push('/orders/${o.id}');
                              if (mounted) _loadOrders();
                            },
                            leading: CircleAvatar(
                              backgroundColor: color.withValues(alpha: 0.15),
                              child: Icon(Icons.receipt, color: color),
                            ),
                            title: Text(o.customerName,
                                style: const TextStyle(
                                    fontWeight: FontWeight.w600)),
                            subtitle: Text(
                                '${o.items.length} producto(s) · ${currencyFmt.format(o.total)}'),
                            trailing: Chip(
                              label: Text(_statusLabel(o.status),
                                  style:
                                      TextStyle(color: color, fontSize: 11)),
                              backgroundColor: color.withValues(alpha: 0.1),
                              side: BorderSide(
                                  color: color.withValues(alpha: 0.3)),
                            ),
                          ),
                        );
                      },
                    ),
                  );
                }
                return const SizedBox.shrink();
              },
            ),
          ),
        ],
      ),
    );
  }
}

class _CustomerPickerSheet extends StatefulWidget {
  const _CustomerPickerSheet();

  @override
  State<_CustomerPickerSheet> createState() => _CustomerPickerSheetState();
}

class _CustomerPickerSheetState extends State<_CustomerPickerSheet> {
  final _searchController = TextEditingController();
  String _query = '';

  @override
  void dispose() {
    _searchController.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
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
          Text('Selecciona un cliente',
              style: Theme.of(context).textTheme.titleLarge),
          const SizedBox(height: 16),
          TextField(
            controller: _searchController,
            decoration: const InputDecoration(
              labelText: 'Buscar cliente',
              prefixIcon: Icon(Icons.search),
              border: OutlineInputBorder(),
            ),
            onChanged: (val) => setState(() => _query = val.toLowerCase()),
          ),
          const SizedBox(height: 12),
          ConstrainedBox(
            constraints: BoxConstraints(
              maxHeight: MediaQuery.of(context).size.height * 0.5,
            ),
            child: BlocBuilder<CustomersCubit, CustomersState>(
              builder: (context, state) {
                if (state is CustomersLoading) {
                  return const Padding(
                    padding: EdgeInsets.symmetric(vertical: 24),
                    child: Center(child: CircularProgressIndicator()),
                  );
                }
                if (state is! CustomersLoaded) {
                  return const SizedBox.shrink();
                }
                final customers = state.customers
                    .where((c) => c.name.toLowerCase().contains(_query))
                    .toList();
                if (customers.isEmpty) {
                  return const Padding(
                    padding: EdgeInsets.symmetric(vertical: 24),
                    child: Center(child: Text('No hay clientes')),
                  );
                }
                return ListView.builder(
                  shrinkWrap: true,
                  itemCount: customers.length,
                  itemBuilder: (_, i) {
                    final c = customers[i];
                    return ListTile(
                      leading: const Icon(Icons.store),
                      title: Text(c.name),
                      subtitle: c.zone != null ? Text(c.zone!) : null,
                      onTap: () {
                        Navigator.of(context).pop();
                        context.push('/orders/cart', extra: {
                          'customerId': c.id,
                          'customerName': c.name,
                        });
                      },
                    );
                  },
                );
              },
            ),
          ),
        ],
      ),
    );
  }
}
