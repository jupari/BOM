import 'package:flutter/material.dart';
import 'amount_pad_sheet.dart';

class AmountInput extends StatefulWidget {
  final double initialAmount;
  final String initialCurrency;
  final String initialDescription;
  final Function(double, String, String) onAmountChanged;
  final VoidCallback onNextPressed;

  const AmountInput({
    Key? key,
    required this.initialAmount,
    required this.initialCurrency,
    required this.initialDescription,
    required this.onAmountChanged,
    required this.onNextPressed,
  }) : super(key: key);

  @override
  State<AmountInput> createState() => _AmountInputState();
}

class _AmountInputState extends State<AmountInput> {
  late TextEditingController _descriptionController;
  late String _selectedCurrency;

  /// Amount as integer cents, not a free-text string — the old pad let the
  /// user type several '.' characters, which made double.tryParse return
  /// null and silently zeroed out the amount on submit.
  late int _cents;

  final currencies = ['COP', 'USD', 'EUR'];

  @override
  void initState() {
    super.initState();
    _cents = (widget.initialAmount * 100).round();
    _descriptionController = TextEditingController(text: widget.initialDescription);
    _selectedCurrency = widget.initialCurrency;
  }

  @override
  void dispose() {
    _descriptionController.dispose();
    super.dispose();
  }

  void _addDigit(int digit) {
    setState(() => _cents = _cents * 10 + digit);
    _notifyChange();
  }

  void _backspace() {
    setState(() => _cents = _cents ~/ 10);
    _notifyChange();
  }

  void _notifyChange() {
    widget.onAmountChanged(_cents / 100, _selectedCurrency, _descriptionController.text);
  }

  @override
  Widget build(BuildContext context) {
    return SingleChildScrollView(
      child: Padding(
        padding: const EdgeInsets.all(24),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Text(
              'Monto del gasto',
              style: Theme.of(context).textTheme.headlineSmall?.copyWith(
                    fontWeight: FontWeight.bold,
                  ),
            ),
            const SizedBox(height: 32),

            // Amount Display
            Container(
              padding: const EdgeInsets.symmetric(vertical: 24),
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
                  const SizedBox(height: 8),
                  Text(
                    _selectedCurrency,
                    style: Theme.of(context).textTheme.titleMedium?.copyWith(
                          color: Colors.grey[600],
                        ),
                  ),
                ],
              ),
            ),
            const SizedBox(height: 24),

            // Currency Selector
            Text(
              'Moneda',
              style: Theme.of(context).textTheme.labelLarge,
            ),
            const SizedBox(height: 8),
            SegmentedButton<String>(
              segments: currencies
                  .map((c) => ButtonSegment(
                        value: c,
                        label: Text(c),
                      ))
                  .toList(),
              selected: {_selectedCurrency},
              onSelectionChanged: (Set<String> newSelection) {
                setState(() {
                  _selectedCurrency = newSelection.first;
                });
                _notifyChange();
              },
            ),
            const SizedBox(height: 24),

            // Number Pad
            NumberPadGrid(
              cents: _cents,
              onDigit: _addDigit,
              onBackspace: _backspace,
            ),
            const SizedBox(height: 24),

            // Description
            Text(
              'Descripción (opcional)',
              style: Theme.of(context).textTheme.labelLarge,
            ),
            const SizedBox(height: 8),
            TextField(
              controller: _descriptionController,
              maxLines: 2,
              decoration: InputDecoration(
                hintText: 'Ej: Combustible gasolina extra',
                border: OutlineInputBorder(
                  borderRadius: BorderRadius.circular(8),
                ),
              ),
              onChanged: (_) => _notifyChange(),
            ),
            const SizedBox(height: 24),

            // Next Button
            SizedBox(
              width: double.infinity,
              child: ElevatedButton(
                onPressed: _cents == 0 ? null : widget.onNextPressed,
                child: const Text('Siguiente'),
              ),
            ),
          ],
        ),
      ),
    );
  }
}
