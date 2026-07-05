import 'package:flutter/material.dart';
import 'package:intl/intl.dart';
import '../../../../core/models/product_model.dart';

Future<void> showProductDetailSheet(
  BuildContext context, {
  required ProductModel product,
}) {
  return showModalBottomSheet(
    context: context,
    isScrollControlled: true,
    shape: const RoundedRectangleBorder(
      borderRadius: BorderRadius.vertical(top: Radius.circular(20)),
    ),
    builder: (_) => _ProductDetailContent(product: product),
  );
}

class _ProductDetailContent extends StatelessWidget {
  final ProductModel product;
  const _ProductDetailContent({required this.product});

  String _variantLabel(ProductVariantModel variant) {
    final parts = product.options
        .map((o) => variant.attributes[o])
        .where((v) => v != null && v.isNotEmpty)
        .toList();
    return parts.isNotEmpty ? parts.join(' / ') : variant.sku;
  }

  @override
  Widget build(BuildContext context) {
    final currencyFmt =
        NumberFormat.currency(locale: 'es_CO', symbol: '\$', decimalDigits: 0);

    return DraggableScrollableSheet(
      initialChildSize: 0.6,
      minChildSize: 0.3,
      maxChildSize: 0.9,
      expand: false,
      builder: (context, scrollController) {
        return ListView(
          controller: scrollController,
          padding: const EdgeInsets.fromLTRB(20, 12, 20, 24),
          children: [
            Center(
              child: Container(
                width: 40,
                height: 4,
                margin: const EdgeInsets.only(bottom: 16),
                decoration: BoxDecoration(
                  color: Theme.of(context).colorScheme.outlineVariant,
                  borderRadius: BorderRadius.circular(2),
                ),
              ),
            ),
            Row(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Expanded(
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      Text(product.name,
                          style: const TextStyle(
                              fontSize: 18, fontWeight: FontWeight.bold)),
                      Text('SKU: ${product.sku}',
                          style: TextStyle(
                              fontSize: 12,
                              color: Theme.of(context).colorScheme.outline)),
                      if (product.categoryName != null)
                        Text(product.categoryName!,
                            style: TextStyle(
                                fontSize: 12,
                                color:
                                    Theme.of(context).colorScheme.outline)),
                    ],
                  ),
                ),
                Chip(
                  label: Text(product.isActive ? 'Activo' : 'Inactivo',
                      style: const TextStyle(fontSize: 11)),
                  backgroundColor: (product.isActive
                          ? Colors.green
                          : Colors.grey)
                      .withValues(alpha: 0.12),
                  side: BorderSide.none,
                ),
              ],
            ),
            if (product.description != null &&
                product.description!.isNotEmpty) ...[
              const SizedBox(height: 12),
              Text(product.description!,
                  style: TextStyle(
                      fontSize: 13,
                      color: Theme.of(context).colorScheme.onSurfaceVariant)),
            ],
            const SizedBox(height: 16),
            const Divider(),
            if (!product.hasVariants) ...[
              const SizedBox(height: 8),
              Row(
                mainAxisAlignment: MainAxisAlignment.spaceBetween,
                children: [
                  Text(currencyFmt.format(product.price),
                      style: TextStyle(
                          fontSize: 22,
                          fontWeight: FontWeight.bold,
                          color: Theme.of(context).colorScheme.primary)),
                  if (product.stock != null)
                    Text(
                      product.stock! > 0
                          ? 'Stock: ${product.stock}'
                          : 'Agotado',
                      style: TextStyle(
                        fontSize: 13,
                        fontWeight: FontWeight.w600,
                        color: product.stock! > 0
                            ? Theme.of(context).colorScheme.outline
                            : Theme.of(context).colorScheme.error,
                      ),
                    ),
                ],
              ),
            ] else ...[
              const SizedBox(height: 12),
              Text(
                  'Variantes (${product.variants.length}) · ${product.options.join(', ')}',
                  style: const TextStyle(
                      fontWeight: FontWeight.bold, fontSize: 14)),
              const SizedBox(height: 8),
              ...product.variants.map((variant) {
                final outOfStock = variant.stock != null && variant.stock! <= 0;
                return Card(
                  margin: const EdgeInsets.only(bottom: 8),
                  color: Theme.of(context)
                      .colorScheme
                      .surfaceContainerHighest
                      .withValues(alpha: 0.3),
                  child: Padding(
                    padding: const EdgeInsets.symmetric(
                        horizontal: 12, vertical: 10),
                    child: Row(
                      children: [
                        Expanded(
                          child: Column(
                            crossAxisAlignment: CrossAxisAlignment.start,
                            children: [
                              Text(_variantLabel(variant),
                                  style: const TextStyle(
                                      fontWeight: FontWeight.w600)),
                              Text(variant.sku,
                                  style: TextStyle(
                                      fontSize: 12,
                                      color: Theme.of(context)
                                          .colorScheme
                                          .outline)),
                            ],
                          ),
                        ),
                        Column(
                          crossAxisAlignment: CrossAxisAlignment.end,
                          children: [
                            Text(currencyFmt.format(variant.price),
                                style: const TextStyle(
                                    fontWeight: FontWeight.bold)),
                            if (!variant.isActive)
                              Text('Inactiva',
                                  style: TextStyle(
                                      fontSize: 11,
                                      color:
                                          Theme.of(context).colorScheme.error))
                            else if (variant.stock != null)
                              Text(
                                outOfStock
                                    ? 'Agotado'
                                    : 'Stock: ${variant.stock}',
                                style: TextStyle(
                                  fontSize: 11,
                                  color: outOfStock
                                      ? Theme.of(context).colorScheme.error
                                      : Theme.of(context)
                                          .colorScheme
                                          .outline,
                                ),
                              ),
                          ],
                        ),
                      ],
                    ),
                  ),
                );
              }),
            ],
          ],
        );
      },
    );
  }
}
