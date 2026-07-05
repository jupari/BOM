import 'package:flutter/material.dart';
import 'package:intl/intl.dart';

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
  late TextEditingController _amountController;
  late TextEditingController _descriptionController;
  late String _selectedCurrency;

  final currencies = ['COP', 'USD', 'EUR'];

  @override
  void initState() {
    super.initState();
    _amountController = TextEditingController(
      text: widget.initialAmount > 0 ? widget.initialAmount.toString() : '',
    );
    _descriptionController = TextEditingController(
      text: widget.initialDescription,
    );
    _selectedCurrency = widget.initialCurrency;
  }

  @override
  void dispose() {
    _amountController.dispose();
    _descriptionController.dispose();
    super.dispose();
  }

  void _addDigit(String digit) {
    final current = _amountController.text;
    _amountController.text = current + digit;
    _notifyChange();
  }

  void _backspace() {
    final current = _amountController.text;
    if (current.isNotEmpty) {
      _amountController.text = current.substring(0, current.length - 1);
      _notifyChange();
    }
  }

  void _notifyChange() {
    final amount = double.tryParse(_amountController.text) ?? 0;
    widget.onAmountChanged(amount, _selectedCurrency, _descriptionController.text);
  }

  String _formatAmount(String text) {
    if (text.isEmpty) return '0';
    final amount = double.tryParse(text) ?? 0;
    final formatter = NumberFormat('#,##0.00', 'es_CO');
    return formatter.format(amount);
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
                    _amountController.text.isEmpty
                        ? '0'
                        : _formatAmount(_amountController.text),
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
            GridView.builder(
              shrinkWrap: true,
              physics: const NeverScrollableScrollPhysics(),
              gridDelegate: const SliverGridDelegateWithFixedCrossAxisCount(
                crossAxisCount: 3,
                crossAxisSpacing: 8,
                mainAxisSpacing: 8,
                childAspectRatio: 1.5,
              ),
              itemCount: 12,
              itemBuilder: (context, index) {
                if (index < 9) {
                  final digit = (index + 1).toString();
                  return _buildNumberButton(digit, () => _addDigit(digit));
                } else if (index == 9) {
                  return _buildNumberButton('0', () => _addDigit('0'));
                } else if (index == 10) {
                  return _buildNumberButton('.', () => _addDigit('.'));
                } else {
                  return _buildNumberButton(
                    '⌫',
                    _backspace,
                    isBackspace: true,
                  );
                }
              },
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
                onPressed: _amountController.text.isEmpty
                    ? null
                    : widget.onNextPressed,
                child: const Text('Siguiente'),
              ),
            ),
          ],
        ),
      ),
    );
  }

  Widget _buildNumberButton(
    String label,
    VoidCallback onPressed, {
    bool isBackspace = false,
  }) {
    return ElevatedButton(
      onPressed: onPressed,
      style: ElevatedButton.styleFrom(
        backgroundColor: isBackspace ? Colors.red[400] : Colors.grey[300],
        foregroundColor: isBackspace ? Colors.white : Colors.black,
        shape: RoundedRectangleBorder(
          borderRadius: BorderRadius.circular(8),
        ),
      ),
      child: Text(
        label,
        style: const TextStyle(
          fontSize: 20,
          fontWeight: FontWeight.w600,
        ),
      ),
    );
  }
}
