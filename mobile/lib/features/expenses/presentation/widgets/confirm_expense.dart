import 'dart:io';
import 'package:flutter/foundation.dart' show kIsWeb;
import 'package:flutter/material.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:intl/intl.dart';
import '../../../../core/models/expense_model.dart';
import '../../../../features/categories/presentation/categories_cubit.dart';

class ConfirmExpense extends StatefulWidget {
  final ExpenseModel expense;
  final bool isLoading;
  final VoidCallback onConfirm;

  const ConfirmExpense({
    Key? key,
    required this.expense,
    required this.isLoading,
    required this.onConfirm,
  }) : super(key: key);

  @override
  State<ConfirmExpense> createState() => _ConfirmExpenseState();
}

class _ConfirmExpenseState extends State<ConfirmExpense>
    with SingleTickerProviderStateMixin {
  late AnimationController _checkAnimController;
  bool _confirmed = false;

  @override
  void initState() {
    super.initState();
    _checkAnimController = AnimationController(
      duration: const Duration(milliseconds: 1000),
      vsync: this,
    );
  }

  @override
  void dispose() {
    _checkAnimController.dispose();
    super.dispose();
  }

  void _confirm() {
    _checkAnimController.forward();
    setState(() {
      _confirmed = true;
    });
    Future.delayed(const Duration(milliseconds: 1200), () {
      widget.onConfirm();
    });
  }


  @override
  Widget build(BuildContext context) {
    return SingleChildScrollView(
      child: Padding(
        padding: const EdgeInsets.all(24),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            if (!_confirmed) ...[
              Text(
                'Confirmar gasto',
                style: Theme.of(context).textTheme.headlineSmall?.copyWith(
                      fontWeight: FontWeight.bold,
                    ),
              ),
              const SizedBox(height: 32),

              // Summary Card
              Card(
                child: Padding(
                  padding: const EdgeInsets.all(24),
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      // Amount
                      Column(
                        crossAxisAlignment: CrossAxisAlignment.start,
                        children: [
                          Text(
                            'Monto',
                            style: Theme.of(context)
                                .textTheme
                                .labelMedium
                                ?.copyWith(color: Colors.grey[600]),
                          ),
                          const SizedBox(height: 8),
                          Text(
                            '${widget.expense.amount.toStringAsFixed(2)} ${widget.expense.currency}',
                            style: Theme.of(context)
                                .textTheme
                                .headlineSmall
                                ?.copyWith(
                                  fontWeight: FontWeight.bold,
                                  color: Theme.of(context).colorScheme.primary,
                                ),
                          ),
                        ],
                      ),
                      const SizedBox(height: 24),
                      Divider(color: Colors.grey[300]),
                      const SizedBox(height: 24),

                      // Category
                      _buildSummaryRow(
                        'Categoría',
                        context.read<CategoriesCubit>().getLabel(widget.expense.category),
                      ),
                      const SizedBox(height: 16),

                      // Date
                      _buildSummaryRow(
                        'Fecha',
                        DateFormat('dd MMM yyyy', 'es_CO')
                            .format(widget.expense.date),
                      ),
                      const SizedBox(height: 16),

                      // Description
                      if (widget.expense.description.isNotEmpty) ...[
                        _buildSummaryRow(
                          'Descripción',
                          widget.expense.description,
                          maxLines: 2,
                        ),
                        const SizedBox(height: 16),
                      ],

                      // Receipt
                      if (widget.expense.receiptUrl != null) ...[
                        Text(
                          'Comprobante',
                          style: Theme.of(context)
                              .textTheme
                              .labelMedium
                              ?.copyWith(color: Colors.grey[600]),
                        ),
                        const SizedBox(height: 8),
                        ClipRRect(
                          borderRadius: BorderRadius.circular(8),
                          child: kIsWeb
                              ? Image.network(
                                  widget.expense.receiptUrl!,
                                  width: double.infinity,
                                  height: 160,
                                  fit: BoxFit.cover,
                                  errorBuilder: (context, error, stackTrace) =>
                                      Container(
                                    width: double.infinity,
                                    height: 160,
                                    color: Colors.grey[200],
                                    alignment: Alignment.center,
                                    child: Icon(Icons.broken_image,
                                        color: Colors.grey[400]),
                                  ),
                                )
                              : Image.file(
                                  File(widget.expense.receiptUrl!),
                                  width: double.infinity,
                                  height: 160,
                                  fit: BoxFit.cover,
                                  errorBuilder: (context, error, stackTrace) =>
                                      Container(
                                    width: double.infinity,
                                    height: 160,
                                    color: Colors.grey[200],
                                    alignment: Alignment.center,
                                    child: Icon(Icons.broken_image,
                                        color: Colors.grey[400]),
                                  ),
                                ),
                        ),
                      ] else ...[
                        Text(
                          'Comprobante',
                          style: Theme.of(context)
                              .textTheme
                              .labelMedium
                              ?.copyWith(color: Colors.grey[600]),
                        ),
                        const SizedBox(height: 8),
                        Container(
                          padding: const EdgeInsets.all(8),
                          decoration: BoxDecoration(
                            color: Colors.orange[50],
                            border: Border.all(color: Colors.orange[300]!),
                            borderRadius: BorderRadius.circular(8),
                          ),
                          child: Row(
                            children: [
                              Icon(
                                Icons.warning,
                                color: Colors.orange[600],
                                size: 20,
                              ),
                              const SizedBox(width: 8),
                              Text(
                                'No adjuntado',
                                style: TextStyle(
                                  color: Colors.orange[600],
                                  fontWeight: FontWeight.w600,
                                  fontSize: 12,
                                ),
                              ),
                            ],
                          ),
                        ),
                      ],
                    ],
                  ),
                ),
              ),
              const SizedBox(height: 32),

              // Confirm Button
              SizedBox(
                width: double.infinity,
                child: ElevatedButton(
                  onPressed: widget.isLoading ? null : _confirm,
                  child: widget.isLoading
                      ? const SizedBox(
                          height: 20,
                          width: 20,
                          child: CircularProgressIndicator(
                            strokeWidth: 2,
                            valueColor: AlwaysStoppedAnimation<Color>(
                              Colors.white,
                            ),
                          ),
                        )
                      : const Text('Confirmar Gasto'),
                ),
              ),
            ] else ...[
              // Success State
              Center(
                child: Column(
                  mainAxisAlignment: MainAxisAlignment.center,
                  children: [
                    const SizedBox(height: 48),
                    ScaleTransition(
                      scale: Tween<double>(begin: 0, end: 1).animate(
                        CurvedAnimation(
                          parent: _checkAnimController,
                          curve: Curves.elasticOut,
                        ),
                      ),
                      child: Container(
                        width: 80,
                        height: 80,
                        decoration: BoxDecoration(
                          color: Colors.green[50],
                          shape: BoxShape.circle,
                          border: Border.all(
                            color: Colors.green[400]!,
                            width: 2,
                          ),
                        ),
                        child: Icon(
                          Icons.check,
                          color: Colors.green[600],
                          size: 48,
                        ),
                      ),
                    ),
                    const SizedBox(height: 24),
                    Text(
                      '¡Gasto registrado!',
                      style: Theme.of(context).textTheme.headlineSmall?.copyWith(
                            fontWeight: FontWeight.bold,
                            color: Colors.green[700],
                          ),
                    ),
                    const SizedBox(height: 8),
                    Text(
                      '${widget.expense.amount.toStringAsFixed(2)} ${widget.expense.currency}',
                      style: Theme.of(context).textTheme.titleLarge?.copyWith(
                            fontWeight: FontWeight.w600,
                          ),
                    ),
                    const SizedBox(height: 48),
                  ],
                ),
              ),
            ],
          ],
        ),
      ),
    );
  }

  Widget _buildSummaryRow(
    String label,
    String value, {
    int maxLines = 1,
  }) {
    return Row(
      crossAxisAlignment: CrossAxisAlignment.start,
      mainAxisAlignment: MainAxisAlignment.spaceBetween,
      children: [
        Text(
          label,
          style: Theme.of(context)
              .textTheme
              .labelMedium
              ?.copyWith(color: Colors.grey[600]),
        ),
        Expanded(
          child: Text(
            value,
            textAlign: TextAlign.right,
            maxLines: maxLines,
            overflow: TextOverflow.ellipsis,
            style: Theme.of(context).textTheme.bodyMedium?.copyWith(
                  fontWeight: FontWeight.w600,
                ),
          ),
        ),
      ],
    );
  }
}
