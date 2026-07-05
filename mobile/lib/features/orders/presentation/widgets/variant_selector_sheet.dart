import 'package:flutter/material.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:intl/intl.dart';
import '../../../../core/models/product_model.dart';
import '../orders_cubit.dart';

Future<void> showVariantSelectorSheet(
  BuildContext context, {
  required ProductModel product,
}) {
  return showModalBottomSheet(
    context: context,
    isScrollControlled: true,
    shape: const RoundedRectangleBorder(
      borderRadius: BorderRadius.vertical(top: Radius.circular(20)),
    ),
    builder: (sheetContext) => BlocProvider.value(
      value: context.read<OrdersCubit>(),
      child: _VariantSelectorContent(product: product),
    ),
  );
}

class _VariantSelectorContent extends StatefulWidget {
  final ProductModel product;
  const _VariantSelectorContent({required this.product});

  @override
  State<_VariantSelectorContent> createState() =>
      _VariantSelectorContentState();
}

class _VariantSelectorContentState extends State<_VariantSelectorContent> {
  final Map<String, String> _selected = {};
  int _quantity = 1;

  List<ProductVariantModel> get _activeVariants =>
      widget.product.variants.where((v) => v.isActive).toList();

  /// Variants still reachable given the current partial selection.
  List<ProductVariantModel> _matchesFor(Map<String, String> selection) {
    return _activeVariants.where((v) {
      return selection.entries
          .every((e) => v.attributes[e.key] == e.value);
    }).toList();
  }

  ProductVariantModel? get _resolvedVariant {
    if (_selected.length != widget.product.options.length) return null;
    final matches = _matchesFor(_selected);
    return matches.length == 1 ? matches.first : null;
  }

  List<String> _valuesFor(String option) {
    final values = _activeVariants
        .map((v) => v.attributes[option])
        .whereType<String>()
        .where((v) => v.isNotEmpty)
        .toSet()
        .toList();
    values.sort();
    return values;
  }

  bool _isValueAvailable(String option, String value) {
    final trialSelection = Map<String, String>.from(_selected)..[option] = value;
    return _matchesFor(trialSelection).isNotEmpty;
  }

  @override
  Widget build(BuildContext context) {
    final currencyFmt = NumberFormat.currency(locale: 'es_CO', symbol: '\$');
    final variant = _resolvedVariant;
    final canAdd = variant != null && (variant.stock == null || variant.stock! > 0);

    return Padding(
      padding: EdgeInsets.only(
        bottom: MediaQuery.of(context).viewInsets.bottom,
      ),
      child: SafeArea(
        child: SingleChildScrollView(
          padding: const EdgeInsets.fromLTRB(20, 12, 20, 20),
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            mainAxisSize: MainAxisSize.min,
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
              Text(widget.product.name,
                  style: const TextStyle(
                      fontSize: 18, fontWeight: FontWeight.bold)),
              Text('SKU: ${widget.product.sku}',
                  style: TextStyle(
                      fontSize: 12,
                      color: Theme.of(context).colorScheme.outline)),
              const SizedBox(height: 16),
              if (_activeVariants.isEmpty)
                _EmptyVariantsNotice(
                  message:
                      'Este producto no tiene variantes activas configuradas. Contacte al administrador.',
                )
              else if (widget.product.options
                  .any((o) => _valuesFor(o).isEmpty))
                _EmptyVariantsNotice(
                  message:
                      'Las variantes de este producto no tienen valores asignados (ej. Talla, Color). Complételos desde el panel web antes de vender.',
                ),
              for (final option in widget.product.options.where(
                  (o) => _valuesFor(o).isNotEmpty)) ...[
                Text(option,
                    style: const TextStyle(
                        fontWeight: FontWeight.w600, fontSize: 13)),
                const SizedBox(height: 6),
                Wrap(
                  spacing: 8,
                  runSpacing: 8,
                  children: _valuesFor(option).map((value) {
                    final isSelected = _selected[option] == value;
                    final isAvailable = _isValueAvailable(option, value);
                    return ChoiceChip(
                      label: Text(value),
                      selected: isSelected,
                      onSelected: isAvailable
                          ? (_) {
                              setState(() {
                                if (isSelected) {
                                  _selected.remove(option);
                                } else {
                                  _selected[option] = value;
                                }
                              });
                            }
                          : null,
                      disabledColor: Theme.of(context)
                          .colorScheme
                          .surfaceContainerHighest
                          .withValues(alpha: 0.4),
                      labelStyle: TextStyle(
                        color: isAvailable
                            ? null
                            : Theme.of(context).colorScheme.outline,
                        decoration: isAvailable
                            ? null
                            : TextDecoration.lineThrough,
                      ),
                    );
                  }).toList(),
                ),
                const SizedBox(height: 16),
              ],
              const Divider(),
              const SizedBox(height: 8),
              if (variant != null) ...[
                Row(
                  mainAxisAlignment: MainAxisAlignment.spaceBetween,
                  children: [
                    Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: [
                        Text(currencyFmt.format(variant.price),
                            style: TextStyle(
                                fontSize: 20,
                                fontWeight: FontWeight.bold,
                                color: Theme.of(context).colorScheme.primary)),
                        if (variant.stock != null)
                          Text(
                            variant.stock! > 0
                                ? 'Disponibles: ${variant.stock}'
                                : 'Agotado',
                            style: TextStyle(
                              fontSize: 12,
                              color: variant.stock! > 0
                                  ? Theme.of(context).colorScheme.outline
                                  : Theme.of(context).colorScheme.error,
                            ),
                          ),
                      ],
                    ),
                    _QuantityStepper(
                      quantity: _quantity,
                      onChanged: (q) => setState(() => _quantity = q),
                    ),
                  ],
                ),
                const SizedBox(height: 16),
              ] else ...[
                Padding(
                  padding: const EdgeInsets.symmetric(vertical: 8),
                  child: Text(
                    'Seleccione ${widget.product.options.join(' y ')} para continuar',
                    style: TextStyle(
                        fontSize: 13,
                        color: Theme.of(context).colorScheme.outline),
                  ),
                ),
                const SizedBox(height: 8),
              ],
              SizedBox(
                width: double.infinity,
                child: FilledButton.icon(
                  onPressed: canAdd
                      ? () {
                          context.read<OrdersCubit>().addToCart(
                                widget.product,
                                variant: variant,
                                quantity: _quantity,
                              );
                          Navigator.of(context).pop();
                        }
                      : null,
                  icon: const Icon(Icons.add_shopping_cart),
                  label: const Text('Agregar al carrito'),
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }
}

class _QuantityStepper extends StatelessWidget {
  final int quantity;
  final ValueChanged<int> onChanged;

  const _QuantityStepper({required this.quantity, required this.onChanged});

  @override
  Widget build(BuildContext context) {
    return Row(
      mainAxisSize: MainAxisSize.min,
      children: [
        IconButton(
          icon: const Icon(Icons.remove_circle_outline),
          onPressed: quantity > 1 ? () => onChanged(quantity - 1) : null,
        ),
        SizedBox(
          width: 28,
          child: Text('$quantity',
              textAlign: TextAlign.center,
              style: const TextStyle(
                  fontWeight: FontWeight.bold, fontSize: 16)),
        ),
        IconButton(
          icon: const Icon(Icons.add_circle_outline),
          onPressed: () => onChanged(quantity + 1),
        ),
      ],
    );
  }
}

class _EmptyVariantsNotice extends StatelessWidget {
  final String message;
  const _EmptyVariantsNotice({required this.message});

  @override
  Widget build(BuildContext context) {
    return Container(
      width: double.infinity,
      padding: const EdgeInsets.all(12),
      margin: const EdgeInsets.only(bottom: 12),
      decoration: BoxDecoration(
        color: Theme.of(context).colorScheme.errorContainer,
        borderRadius: BorderRadius.circular(10),
      ),
      child: Row(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Icon(Icons.warning_amber_rounded,
              size: 18, color: Theme.of(context).colorScheme.onErrorContainer),
          const SizedBox(width: 8),
          Expanded(
            child: Text(
              message,
              style: TextStyle(
                fontSize: 12,
                color: Theme.of(context).colorScheme.onErrorContainer,
              ),
            ),
          ),
        ],
      ),
    );
  }
}
