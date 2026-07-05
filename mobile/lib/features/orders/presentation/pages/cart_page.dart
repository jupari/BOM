import 'package:flutter/material.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:go_router/go_router.dart';
import 'package:intl/intl.dart';
import '../orders_cubit.dart';
import '../../../products/presentation/products_cubit.dart';
import '../../../../core/models/product_model.dart';
import '../../../../core/models/order_model.dart';
import '../widgets/variant_selector_sheet.dart';

class CartPage extends StatefulWidget {
  final String customerId;
  final String customerName;
  final String? visitId;
  final OrderModel? editingOrder;

  const CartPage({
    super.key,
    required this.customerId,
    required this.customerName,
    this.visitId,
    this.editingOrder,
  });

  @override
  State<CartPage> createState() => _CartPageState();
}

class _CartPageState extends State<CartPage> {
  late final _notesController = TextEditingController(
    text: widget.editingOrder?.notes ?? '',
  );

  bool get _isEditing => widget.editingOrder != null;

  @override
  void initState() {
    super.initState();
    if (widget.editingOrder != null) {
      context.read<OrdersCubit>().startEditCart(widget.editingOrder!);
    } else {
      context.read<OrdersCubit>().startCart();
    }
    context.read<ProductsCubit>().loadProducts();
  }

  @override
  void dispose() {
    _notesController.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    final currencyFmt = NumberFormat.currency(locale: 'es_CO', symbol: '\$');

    return Scaffold(
      appBar: AppBar(
        title: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Text(_isEditing ? 'Editar Pedido' : 'Nuevo Pedido'),
            Text(widget.customerName,
                style:
                    const TextStyle(fontSize: 12, fontWeight: FontWeight.w400)),
          ],
        ),
      ),
      body: BlocBuilder<OrdersCubit, OrdersState>(
        builder: (context, orderState) {
          final cart =
              orderState is CartState ? orderState : const CartState(items: []);
          return Column(
            children: [
              Expanded(
                child: SingleChildScrollView(
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      // Product catalog
                      Padding(
                        padding: const EdgeInsets.fromLTRB(16, 16, 16, 8),
                        child: Text('Catálogo',
                            style: Theme.of(context)
                                .textTheme
                                .titleMedium
                                ?.copyWith(
                                    fontWeight: FontWeight.bold)),
                      ),
                      BlocBuilder<ProductsCubit, ProductsState>(
                        builder: (context, productState) {
                          if (productState is ProductsLoading) {
                            return const Center(
                                child: Padding(
                              padding: EdgeInsets.all(16),
                              child: CircularProgressIndicator(),
                            ));
                          }
                          if (productState is ProductsLoaded) {
                            return _ProductGrid(
                              products: productState.products,
                              cart: cart,
                              currencyFmt: currencyFmt,
                            );
                          }
                          return const SizedBox.shrink();
                        },
                      ),

                      // Cart items
                      if (cart.items.isNotEmpty) ...[
                        Padding(
                          padding: const EdgeInsets.fromLTRB(16, 16, 16, 8),
                          child: Text('Carrito (${cart.items.length})',
                              style: Theme.of(context)
                                  .textTheme
                                  .titleMedium
                                  ?.copyWith(
                                      fontWeight: FontWeight.bold)),
                        ),
                        ...cart.items.map((item) => ListTile(
                              title: Text(item.productName),
                              subtitle: Text(
                                item.variantLabel != null
                                    ? '${item.variantLabel} · ${item.sku} · ${currencyFmt.format(item.unitPrice)}'
                                    : '${item.sku} · ${currencyFmt.format(item.unitPrice)}',
                              ),
                              trailing: Row(
                                mainAxisSize: MainAxisSize.min,
                                children: [
                                  IconButton(
                                    icon: const Icon(Icons.remove_circle_outline),
                                    onPressed: () =>
                                        context.read<OrdersCubit>().updateQuantity(
                                              item.productId,
                                              item.quantity - 1,
                                              variantId: item.productVariantId,
                                            ),
                                  ),
                                  Text('${item.quantity}',
                                      style: const TextStyle(
                                          fontWeight: FontWeight.bold,
                                          fontSize: 16)),
                                  IconButton(
                                    icon: const Icon(Icons.add_circle_outline),
                                    onPressed: () =>
                                        context.read<OrdersCubit>().updateQuantity(
                                              item.productId,
                                              item.quantity + 1,
                                              variantId: item.productVariantId,
                                            ),
                                  ),
                                ],
                              ),
                            )),
                        Padding(
                          padding: const EdgeInsets.all(16),
                          child: TextField(
                            controller: _notesController,
                            decoration: const InputDecoration(
                              labelText: 'Notas del pedido',
                              border: OutlineInputBorder(),
                              prefixIcon: Icon(Icons.notes),
                            ),
                            maxLines: 2,
                          ),
                        ),
                      ],
                    ],
                  ),
                ),
              ),

              // Footer with total and confirm button
              if (cart.items.isNotEmpty)
                Container(
                  padding: const EdgeInsets.all(16),
                  decoration: BoxDecoration(
                    color: Theme.of(context).colorScheme.surface,
                    boxShadow: [
                      BoxShadow(
                          color: Colors.black.withValues(alpha: 0.08),
                          blurRadius: 8,
                          offset: const Offset(0, -2))
                    ],
                  ),
                  child: SafeArea(
                    child: Column(
                      children: [
                        Row(
                          mainAxisAlignment: MainAxisAlignment.spaceBetween,
                          children: [
                            const Text('Total',
                                style: TextStyle(
                                    fontSize: 16, fontWeight: FontWeight.w600)),
                            Text(
                              currencyFmt.format(cart.total),
                              style: TextStyle(
                                  fontSize: 20,
                                  fontWeight: FontWeight.bold,
                                  color:
                                      Theme.of(context).colorScheme.primary),
                            ),
                          ],
                        ),
                        const SizedBox(height: 12),
                        SizedBox(
                          width: double.infinity,
                          child: FilledButton.icon(
                            onPressed: cart.submitting
                                ? null
                                : () => _confirmOrder(context),
                            icon: cart.submitting
                                ? const SizedBox(
                                    width: 16,
                                    height: 16,
                                    child: CircularProgressIndicator(
                                        strokeWidth: 2, color: Colors.white))
                                : const Icon(Icons.check),
                            label: Text(_isEditing
                                ? 'Guardar cambios'
                                : 'Confirmar pedido'),
                          ),
                        ),
                      ],
                    ),
                  ),
                ),
            ],
          );
        },
      ),
    );
  }

  Future<void> _confirmOrder(BuildContext context) async {
    final cubit = context.read<OrdersCubit>();
    final messenger = ScaffoldMessenger.of(context);
    final router = GoRouter.of(context);

    final order = await cubit.confirmOrder(
      customerId: widget.customerId,
      visitId: widget.visitId,
      notes: _notesController.text.trim().isEmpty
          ? null
          : _notesController.text.trim(),
    );

    if (order != null) {
      messenger.showSnackBar(
        SnackBar(
          content: Text(_isEditing
              ? 'Pedido #${order.id.substring(0, 8)} actualizado'
              : 'Pedido #${order.id.substring(0, 8)} confirmado'),
          backgroundColor: Colors.green,
        ),
      );
      router.pop();
    }
  }
}

class _ProductGrid extends StatelessWidget {
  final List<ProductModel> products;
  final CartState cart;
  final NumberFormat currencyFmt;

  const _ProductGrid({
    required this.products,
    required this.cart,
    required this.currencyFmt,
  });

  @override
  Widget build(BuildContext context) {
    return GridView.builder(
      shrinkWrap: true,
      physics: const NeverScrollableScrollPhysics(),
      padding: const EdgeInsets.symmetric(horizontal: 12),
      gridDelegate: const SliverGridDelegateWithFixedCrossAxisCount(
        crossAxisCount: 2,
        childAspectRatio: 1.3,
        crossAxisSpacing: 8,
        mainAxisSpacing: 8,
      ),
      itemCount: products.length,
      itemBuilder: (_, i) {
        final p = products[i];
        final inCartQuantity = cart.items
            .where((c) => c.productId == p.id)
            .fold<int>(0, (sum, c) => sum + c.quantity);
        final outOfStock = !p.hasVariants && p.stock != null && p.stock! <= 0;

        return Card(
          clipBehavior: Clip.antiAlias,
          child: InkWell(
            onTap: outOfStock
                ? null
                : () {
                    if (p.hasVariants) {
                      showVariantSelectorSheet(context, product: p);
                    } else {
                      context.read<OrdersCubit>().addToCart(p);
                    }
                  },
            child: Opacity(
              opacity: outOfStock ? 0.5 : 1,
              child: Padding(
                padding: const EdgeInsets.all(10),
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Row(
                      children: [
                        Expanded(
                          child: Text(p.name,
                              style: const TextStyle(
                                  fontWeight: FontWeight.w600, fontSize: 13),
                              maxLines: 2,
                              overflow: TextOverflow.ellipsis),
                        ),
                        if (inCartQuantity > 0)
                          Container(
                            padding: const EdgeInsets.symmetric(
                                horizontal: 6, vertical: 2),
                            decoration: BoxDecoration(
                              color: Colors.green,
                              borderRadius: BorderRadius.circular(10),
                            ),
                            child: Text('$inCartQuantity',
                                style: const TextStyle(
                                    color: Colors.white,
                                    fontSize: 11,
                                    fontWeight: FontWeight.bold)),
                          ),
                      ],
                    ),
                    const Spacer(),
                    Text(p.sku,
                        style: TextStyle(
                            fontSize: 11,
                            color: Theme.of(context).colorScheme.outline)),
                    if (p.hasVariants)
                      Row(
                        children: [
                          Icon(Icons.tune,
                              size: 12,
                              color: Theme.of(context).colorScheme.primary),
                          const SizedBox(width: 4),
                          Expanded(
                            child: Text(_priceRangeLabel(p, currencyFmt),
                                style: TextStyle(
                                    fontWeight: FontWeight.bold,
                                    fontSize: 12,
                                    color:
                                        Theme.of(context).colorScheme.primary),
                                overflow: TextOverflow.ellipsis),
                          ),
                        ],
                      )
                    else if (outOfStock)
                      Text('Agotado',
                          style: TextStyle(
                              fontWeight: FontWeight.bold,
                              fontSize: 12,
                              color: Theme.of(context).colorScheme.error))
                    else
                      Text(currencyFmt.format(p.price),
                          style: TextStyle(
                              fontWeight: FontWeight.bold,
                              color: Theme.of(context).colorScheme.primary)),
                  ],
                ),
              ),
            ),
          ),
        );
      },
    );
  }

  String _priceRangeLabel(ProductModel p, NumberFormat currencyFmt) {
    final prices = p.variants.where((v) => v.isActive).map((v) => v.price).toList();
    if (prices.isEmpty) return currencyFmt.format(p.price);
    final min = prices.reduce((a, b) => a < b ? a : b);
    final max = prices.reduce((a, b) => a > b ? a : b);
    return min == max
        ? currencyFmt.format(min)
        : '${currencyFmt.format(min)} - ${currencyFmt.format(max)}';
  }
}
