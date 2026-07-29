import 'dart:io';
import 'package:flutter/foundation.dart' show kIsWeb;
import 'package:flutter/material.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:intl/intl.dart';
import '../../../../core/models/expense_model.dart';
import '../../../../features/categories/presentation/categories_cubit.dart';

class ConfirmExpense extends StatefulWidget {
  final ExpenseModel expense;
  final String? localReceiptPath;
  final bool isLoading;
  final bool submitted;
  final bool receiptUploadFailed;
  final VoidCallback onConfirm;
  final VoidCallback onRetryUpload;

  const ConfirmExpense({
    Key? key,
    required this.expense,
    required this.isLoading,
    required this.onConfirm,
    required this.onRetryUpload,
    this.localReceiptPath,
    this.submitted = false,
    this.receiptUploadFailed = false,
  }) : super(key: key);

  @override
  State<ConfirmExpense> createState() => _ConfirmExpenseState();
}

class _ConfirmExpenseState extends State<ConfirmExpense> with SingleTickerProviderStateMixin {
  late AnimationController _checkAnimController;

  @override
  void initState() {
    super.initState();
    _checkAnimController = AnimationController(
      duration: const Duration(milliseconds: 1000),
      vsync: this,
    );
    if (widget.submitted) _checkAnimController.forward();
  }

  @override
  void didUpdateWidget(covariant ConfirmExpense oldWidget) {
    super.didUpdateWidget(oldWidget);
    // The checkmark only plays once the network call has actually succeeded —
    // the previous version started this animation before POST /expenses even
    // ran, so a failure could leave a green "¡Gasto registrado!" on screen.
    if (widget.submitted && !oldWidget.submitted) {
      _checkAnimController.forward();
    }
  }

  @override
  void dispose() {
    _checkAnimController.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    return SingleChildScrollView(
      child: Padding(
        padding: const EdgeInsets.all(24),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            if (!widget.submitted) ...[
              Text(
                'Confirmar gasto',
                style: Theme.of(context).textTheme.headlineSmall?.copyWith(fontWeight: FontWeight.bold),
              ),
              const SizedBox(height: 32),
              Card(
                child: Padding(
                  padding: const EdgeInsets.all(24),
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      Column(
                        crossAxisAlignment: CrossAxisAlignment.start,
                        children: [
                          Text(
                            'Monto',
                            style: Theme.of(context).textTheme.labelMedium?.copyWith(color: Colors.grey[600]),
                          ),
                          const SizedBox(height: 8),
                          Text(
                            '${widget.expense.amount.toStringAsFixed(2)} ${widget.expense.currency}',
                            style: Theme.of(context).textTheme.headlineSmall?.copyWith(
                                  fontWeight: FontWeight.bold,
                                  color: Theme.of(context).colorScheme.primary,
                                ),
                          ),
                        ],
                      ),
                      const SizedBox(height: 24),
                      Divider(color: Colors.grey[300]),
                      const SizedBox(height: 24),
                      _buildSummaryRow(
                        'Categoría',
                        context.read<CategoriesCubit>().getLabel(widget.expense.category),
                      ),
                      const SizedBox(height: 16),
                      _buildSummaryRow(
                        'Fecha',
                        DateFormat('dd MMM yyyy', 'es_CO').format(widget.expense.date),
                      ),
                      if (widget.expense.merchant != null && widget.expense.merchant!.isNotEmpty) ...[
                        const SizedBox(height: 16),
                        _buildSummaryRow('Comercio', widget.expense.merchant!),
                      ],
                      if (widget.expense.taxAmount != null) ...[
                        const SizedBox(height: 16),
                        _buildSummaryRow(
                          'IVA',
                          '${widget.expense.taxAmount!.toStringAsFixed(2)} ${widget.expense.currency}',
                        ),
                      ],
                      if (widget.expense.description.isNotEmpty) ...[
                        const SizedBox(height: 16),
                        _buildSummaryRow('Descripción', widget.expense.description, maxLines: 2),
                      ],
                      const SizedBox(height: 16),
                      _buildReceiptPreview(context),
                    ],
                  ),
                ),
              ),
              const SizedBox(height: 32),
              if (widget.receiptUploadFailed) ...[
                Container(
                  width: double.infinity,
                  padding: const EdgeInsets.all(12),
                  margin: const EdgeInsets.only(bottom: 16),
                  decoration: BoxDecoration(
                    color: Colors.orange[50],
                    border: Border.all(color: Colors.orange[300]!),
                    borderRadius: BorderRadius.circular(8),
                  ),
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      Row(
                        children: [
                          Icon(Icons.warning_amber, color: Colors.orange[700], size: 20),
                          const SizedBox(width: 8),
                          const Expanded(
                            child: Text(
                              'Gasto guardado. No se pudo subir la foto.',
                              style: TextStyle(fontWeight: FontWeight.w600),
                            ),
                          ),
                        ],
                      ),
                      const SizedBox(height: 8),
                      SizedBox(
                        width: double.infinity,
                        child: OutlinedButton(
                          onPressed: widget.isLoading ? null : widget.onRetryUpload,
                          child: const Text('Reintentar'),
                        ),
                      ),
                    ],
                  ),
                ),
              ],
              SizedBox(
                width: double.infinity,
                child: ElevatedButton(
                  onPressed: widget.isLoading ? null : widget.onConfirm,
                  child: widget.isLoading
                      ? const SizedBox(
                          height: 20,
                          width: 20,
                          child: CircularProgressIndicator(
                            strokeWidth: 2,
                            valueColor: AlwaysStoppedAnimation<Color>(Colors.white),
                          ),
                        )
                      : Text(widget.receiptUploadFailed ? 'Continuar sin foto' : 'Confirmar Gasto'),
                ),
              ),
            ] else ...[
              Center(
                child: Column(
                  mainAxisAlignment: MainAxisAlignment.center,
                  children: [
                    const SizedBox(height: 48),
                    ScaleTransition(
                      scale: Tween<double>(begin: 0, end: 1).animate(
                        CurvedAnimation(parent: _checkAnimController, curve: Curves.elasticOut),
                      ),
                      child: Container(
                        width: 80,
                        height: 80,
                        decoration: BoxDecoration(
                          color: Colors.green[50],
                          shape: BoxShape.circle,
                          border: Border.all(color: Colors.green[400]!, width: 2),
                        ),
                        child: Icon(Icons.check, color: Colors.green[600], size: 48),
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
                      style: Theme.of(context).textTheme.titleLarge?.copyWith(fontWeight: FontWeight.w600),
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

  Widget _buildReceiptPreview(BuildContext context) {
    final path = widget.localReceiptPath ?? widget.expense.receiptUrl;

    if (path == null || path.isEmpty) {
      return Container(
        padding: const EdgeInsets.all(8),
        decoration: BoxDecoration(
          color: Colors.orange[50],
          border: Border.all(color: Colors.orange[300]!),
          borderRadius: BorderRadius.circular(8),
        ),
        child: Row(
          children: [
            Icon(Icons.warning, color: Colors.orange[600], size: 20),
            const SizedBox(width: 8),
            Text(
              'No adjuntado',
              style: TextStyle(color: Colors.orange[600], fontWeight: FontWeight.w600, fontSize: 12),
            ),
          ],
        ),
      );
    }

    final isRemote = path.startsWith('http');

    return Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        Text('Comprobante', style: Theme.of(context).textTheme.labelMedium?.copyWith(color: Colors.grey[600])),
        const SizedBox(height: 8),
        ClipRRect(
          borderRadius: BorderRadius.circular(8),
          child: (kIsWeb || isRemote)
              ? Image.network(
                  path,
                  width: double.infinity,
                  height: 160,
                  fit: BoxFit.cover,
                  errorBuilder: (context, error, stackTrace) => _brokenImagePlaceholder(),
                )
              : Image.file(
                  File(path),
                  width: double.infinity,
                  height: 160,
                  fit: BoxFit.cover,
                  errorBuilder: (context, error, stackTrace) => _brokenImagePlaceholder(),
                ),
        ),
      ],
    );
  }

  Widget _brokenImagePlaceholder() => Container(
        width: double.infinity,
        height: 160,
        color: Colors.grey[200],
        alignment: Alignment.center,
        child: Icon(Icons.broken_image, color: Colors.grey[400]),
      );

  Widget _buildSummaryRow(String label, String value, {int maxLines = 1}) {
    return Row(
      crossAxisAlignment: CrossAxisAlignment.start,
      mainAxisAlignment: MainAxisAlignment.spaceBetween,
      children: [
        Text(label, style: Theme.of(context).textTheme.labelMedium?.copyWith(color: Colors.grey[600])),
        Expanded(
          child: Text(
            value,
            textAlign: TextAlign.right,
            maxLines: maxLines,
            overflow: TextOverflow.ellipsis,
            style: Theme.of(context).textTheme.bodyMedium?.copyWith(fontWeight: FontWeight.w600),
          ),
        ),
      ],
    );
  }
}
