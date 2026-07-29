import 'package:flutter/material.dart';
import 'package:intl/intl.dart';

/// Numeric keypad grid for entering a monetary amount, shared by the full-page
/// manual amount step and the modal [AmountPadSheet] used from the extraction
/// review screen — one implementation instead of two copies.
///
/// Accumulates cents as an integer instead of concatenating a free-text string
/// with a '.' button: the old pad allowed several '.' characters, which made
/// double.tryParse return null and silently zeroed out the amount.
class NumberPadGrid extends StatelessWidget {
  final int cents;
  final ValueChanged<int> onDigit;
  final VoidCallback onBackspace;

  const NumberPadGrid({
    super.key,
    required this.cents,
    required this.onDigit,
    required this.onBackspace,
  });

  // Caps the amount at ~10M so a mistap can't produce an absurd value.
  static const int maxCents = 999999999;

  @override
  Widget build(BuildContext context) {
    return GridView.builder(
      shrinkWrap: true,
      physics: const NeverScrollableScrollPhysics(),
      gridDelegate: const SliverGridDelegateWithFixedCrossAxisCount(
        crossAxisCount: 3,
        crossAxisSpacing: 8,
        mainAxisSpacing: 8,
        childAspectRatio: 1.6,
      ),
      itemCount: 12,
      itemBuilder: (context, index) {
        if (index < 9) {
          final digit = index + 1;
          return _button(context, '$digit', () => onDigit(digit));
        } else if (index == 9) {
          return const SizedBox.shrink();
        } else if (index == 10) {
          return _button(context, '0', () => onDigit(0));
        }
        return _button(context, '⌫', onBackspace, isBackspace: true);
      },
    );
  }

  Widget _button(BuildContext context, String label, VoidCallback onPressed, {bool isBackspace = false}) {
    return ElevatedButton(
      onPressed: cents >= maxCents && !isBackspace ? null : onPressed,
      style: ElevatedButton.styleFrom(
        backgroundColor: isBackspace ? Colors.red[400] : Colors.grey[300],
        foregroundColor: isBackspace ? Colors.white : Colors.black,
        shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(8)),
      ),
      child: Text(label, style: const TextStyle(fontSize: 20, fontWeight: FontWeight.w600)),
    );
  }
}

String formatCents(int cents, {String locale = 'es_CO'}) {
  final formatter = NumberFormat('#,##0.00', locale);
  return formatter.format(cents / 100);
}

/// Modal bottom sheet wrapping [NumberPadGrid], used from the extraction
/// review screen so correcting the amount never leaves that screen.
class AmountPadSheet extends StatefulWidget {
  final double initialAmount;
  final String currency;
  final String title;

  const AmountPadSheet({
    super.key,
    required this.initialAmount,
    required this.currency,
    this.title = 'Monto',
  });

  static Future<double?> show(
    BuildContext context, {
    required double initialAmount,
    required String currency,
    String title = 'Monto',
  }) {
    return showModalBottomSheet<double>(
      context: context,
      isScrollControlled: true,
      shape: const RoundedRectangleBorder(
        borderRadius: BorderRadius.vertical(top: Radius.circular(20)),
      ),
      builder: (_) => AmountPadSheet(initialAmount: initialAmount, currency: currency, title: title),
    );
  }

  @override
  State<AmountPadSheet> createState() => _AmountPadSheetState();
}

class _AmountPadSheetState extends State<AmountPadSheet> {
  late int _cents;

  @override
  void initState() {
    super.initState();
    _cents = (widget.initialAmount * 100).round();
  }

  double get _amount => _cents / 100;

  @override
  Widget build(BuildContext context) {
    return SafeArea(
      child: Padding(
        padding: EdgeInsets.only(
          left: 24,
          right: 24,
          top: 24,
          bottom: MediaQuery.of(context).viewInsets.bottom + 24,
        ),
        child: Column(
          mainAxisSize: MainAxisSize.min,
          children: [
            Text(widget.title, style: Theme.of(context).textTheme.titleMedium),
            const SizedBox(height: 16),
            Container(
              width: double.infinity,
              padding: const EdgeInsets.symmetric(vertical: 20),
              decoration: BoxDecoration(
                color: Theme.of(context).colorScheme.primary.withValues(alpha: 0.1),
                borderRadius: BorderRadius.circular(16),
              ),
              child: Column(
                children: [
                  Text(
                    formatCents(_cents),
                    style: Theme.of(context).textTheme.displaySmall?.copyWith(
                          fontWeight: FontWeight.bold,
                          color: Theme.of(context).colorScheme.primary,
                        ),
                  ),
                  const SizedBox(height: 4),
                  Text(widget.currency, style: TextStyle(color: Colors.grey[600])),
                ],
              ),
            ),
            const SizedBox(height: 16),
            NumberPadGrid(
              cents: _cents,
              onDigit: (d) => setState(() => _cents = _cents * 10 + d),
              onBackspace: () => setState(() => _cents = _cents ~/ 10),
            ),
            const SizedBox(height: 16),
            SizedBox(
              width: double.infinity,
              child: ElevatedButton(
                onPressed: _amount > 0 ? () => Navigator.of(context).pop(_amount) : null,
                child: const Text('Listo'),
              ),
            ),
          ],
        ),
      ),
    );
  }
}
