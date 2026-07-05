import 'package:flutter/material.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:go_router/go_router.dart';
import 'package:intl/intl.dart';
import '../../../../core/models/order_model.dart';
import '../../../../core/widgets/main_menu_back_button.dart';
import '../orders_cubit.dart';

class OrderDetailPage extends StatefulWidget {
  final String orderId;
  const OrderDetailPage({super.key, required this.orderId});

  @override
  State<OrderDetailPage> createState() => _OrderDetailPageState();
}

class _OrderDetailPageState extends State<OrderDetailPage> {
  late Future<OrderModel> _future;
  bool _cancelling = false;

  @override
  void initState() {
    super.initState();
    _future = context.read<OrdersCubit>().getOrderDetail(widget.orderId);
  }

  void _reload() {
    setState(() {
      _future = context.read<OrdersCubit>().getOrderDetail(widget.orderId);
    });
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

  Future<void> _editOrder(OrderModel order) async {
    await context.push('/orders/cart', extra: {
      'customerId': order.customerId,
      'customerName': order.customerName,
      'visitId': order.visitId,
      'editingOrder': order,
    });
    if (mounted) _reload();
  }

  Future<void> _cancelOrder(OrderModel order) async {
    final confirmed = await showDialog<bool>(
      context: context,
      builder: (dialogContext) => AlertDialog(
        title: const Text('Cancelar pedido'),
        content: const Text(
            '¿Está seguro de que desea cancelar este pedido? Esta acción no se puede deshacer.'),
        actions: [
          TextButton(
            onPressed: () => Navigator.of(dialogContext).pop(false),
            child: const Text('No'),
          ),
          FilledButton(
            style: FilledButton.styleFrom(backgroundColor: Colors.red),
            onPressed: () => Navigator.of(dialogContext).pop(true),
            child: const Text('Sí, cancelar'),
          ),
        ],
      ),
    );
    if (confirmed != true || !mounted) return;

    setState(() => _cancelling = true);
    final messenger = ScaffoldMessenger.of(context);
    final result = await context.read<OrdersCubit>().cancelOrder(order.id);
    if (!mounted) return;
    setState(() => _cancelling = false);

    if (result != null) {
      messenger.showSnackBar(const SnackBar(
        content: Text('Pedido cancelado'),
        backgroundColor: Colors.green,
      ));
      _reload();
    } else {
      messenger.showSnackBar(const SnackBar(
        content: Text('No se pudo cancelar el pedido'),
        backgroundColor: Colors.red,
      ));
    }
  }

  @override
  Widget build(BuildContext context) {
    final currencyFmt = NumberFormat.currency(locale: 'es_CO', symbol: '\$');
    final dateFmt = DateFormat('dd/MM/yyyy HH:mm');

    return Scaffold(
      appBar: AppBar(
        leading: const MainMenuBackButton(),
        title: const Text('Detalle del pedido'),
      ),
      body: FutureBuilder<OrderModel>(
        future: _future,
        builder: (context, snapshot) {
          if (snapshot.connectionState != ConnectionState.done) {
            return const Center(child: CircularProgressIndicator());
          }
          if (snapshot.hasError) {
            return Center(
              child: Column(
                mainAxisAlignment: MainAxisAlignment.center,
                children: [
                  const Icon(Icons.error_outline, size: 48, color: Colors.red),
                  const SizedBox(height: 8),
                  const Text('No se pudo cargar el pedido'),
                  const SizedBox(height: 16),
                  ElevatedButton(
                    onPressed: _reload,
                    child: const Text('Reintentar'),
                  ),
                ],
              ),
            );
          }

          final order = snapshot.data!;
          final isDraft = order.status == 'Draft';
          final color = _statusColor(order.status);

          return ListView(
            padding: const EdgeInsets.all(16),
            children: [
              Row(
                mainAxisAlignment: MainAxisAlignment.spaceBetween,
                children: [
                  Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      Text(order.customerName,
                          style: const TextStyle(
                              fontSize: 18, fontWeight: FontWeight.bold)),
                      Text('Pedido #${order.id.substring(0, 8)}',
                          style: TextStyle(
                              fontSize: 12,
                              color: Theme.of(context).colorScheme.outline)),
                    ],
                  ),
                  Chip(
                    label: Text(_statusLabel(order.status),
                        style: TextStyle(color: color, fontSize: 12)),
                    backgroundColor: color.withValues(alpha: 0.1),
                    side: BorderSide(color: color.withValues(alpha: 0.3)),
                  ),
                ],
              ),
              const SizedBox(height: 4),
              Text('Creado: ${dateFmt.format(order.createdAt)}',
                  style: TextStyle(
                      fontSize: 12,
                      color: Theme.of(context).colorScheme.outline)),
              if (order.updatedAt != null)
                Text('Actualizado: ${dateFmt.format(order.updatedAt!)}',
                    style: TextStyle(
                        fontSize: 12,
                        color: Theme.of(context).colorScheme.outline)),
              const SizedBox(height: 20),
              Text('Productos',
                  style: Theme.of(context)
                      .textTheme
                      .titleMedium
                      ?.copyWith(fontWeight: FontWeight.bold)),
              const Divider(),
              ...order.items.map((item) => Padding(
                    padding: const EdgeInsets.symmetric(vertical: 6),
                    child: Row(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: [
                        Expanded(
                          child: Column(
                            crossAxisAlignment: CrossAxisAlignment.start,
                            children: [
                              Text(item.productName,
                                  style: const TextStyle(
                                      fontWeight: FontWeight.w600)),
                              Text(
                                item.variantLabel != null
                                    ? '${item.variantLabel} · ${item.sku} · x${item.quantity}'
                                    : '${item.sku} · x${item.quantity}',
                                style: TextStyle(
                                    fontSize: 12,
                                    color: Theme.of(context)
                                        .colorScheme
                                        .outline),
                              ),
                            ],
                          ),
                        ),
                        Text(currencyFmt.format(item.subtotal),
                            style:
                                const TextStyle(fontWeight: FontWeight.bold)),
                      ],
                    ),
                  )),
              const Divider(),
              Row(
                mainAxisAlignment: MainAxisAlignment.spaceBetween,
                children: [
                  const Text('Total',
                      style: TextStyle(
                          fontSize: 16, fontWeight: FontWeight.bold)),
                  Text(
                    currencyFmt.format(order.total),
                    style: TextStyle(
                        fontSize: 18,
                        fontWeight: FontWeight.bold,
                        color: Theme.of(context).colorScheme.primary),
                  ),
                ],
              ),
              if (order.notes != null && order.notes!.isNotEmpty) ...[
                const SizedBox(height: 16),
                Text('Notas',
                    style: Theme.of(context)
                        .textTheme
                        .titleSmall
                        ?.copyWith(fontWeight: FontWeight.bold)),
                const SizedBox(height: 4),
                Container(
                  width: double.infinity,
                  padding: const EdgeInsets.all(12),
                  decoration: BoxDecoration(
                    color: Theme.of(context)
                        .colorScheme
                        .surfaceContainerHighest
                        .withValues(alpha: 0.4),
                    borderRadius: BorderRadius.circular(10),
                  ),
                  child: Text(order.notes!),
                ),
              ],
              if (!isDraft) ...[
                const SizedBox(height: 20),
                Container(
                  padding: const EdgeInsets.all(12),
                  decoration: BoxDecoration(
                    color: Theme.of(context)
                        .colorScheme
                        .surfaceContainerHighest
                        .withValues(alpha: 0.4),
                    borderRadius: BorderRadius.circular(10),
                  ),
                  child: Row(
                    children: [
                      Icon(Icons.lock_outline,
                          size: 16,
                          color: Theme.of(context).colorScheme.outline),
                      const SizedBox(width: 8),
                      Expanded(
                        child: Text(
                          'Este pedido ya no está en borrador y no se puede editar ni cancelar.',
                          style: TextStyle(
                              fontSize: 12,
                              color: Theme.of(context).colorScheme.outline),
                        ),
                      ),
                    ],
                  ),
                ),
              ],
              if (isDraft) ...[
                const SizedBox(height: 24),
                Row(
                  children: [
                    Expanded(
                      child: OutlinedButton.icon(
                        onPressed: _cancelling ? null : () => _cancelOrder(order),
                        icon: const Icon(Icons.cancel_outlined, color: Colors.red),
                        label: const Text('Cancelar pedido',
                            style: TextStyle(color: Colors.red)),
                        style: OutlinedButton.styleFrom(
                            side: const BorderSide(color: Colors.red)),
                      ),
                    ),
                    const SizedBox(width: 12),
                    Expanded(
                      child: FilledButton.icon(
                        onPressed: _cancelling ? null : () => _editOrder(order),
                        icon: const Icon(Icons.edit_outlined),
                        label: const Text('Editar'),
                      ),
                    ),
                  ],
                ),
              ],
            ],
          );
        },
      ),
    );
  }
}
