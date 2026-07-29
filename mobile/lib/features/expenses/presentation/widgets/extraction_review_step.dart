import 'dart:io';
import 'package:flutter/foundation.dart' show kIsWeb;
import 'package:flutter/material.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:intl/intl.dart';
import '../../../../features/categories/data/category_model.dart';
import '../../../../features/categories/presentation/categories_cubit.dart';
import '../cubit/add_expense_cubit.dart';
import '../cubit/add_expense_state.dart';
import 'amount_pad_sheet.dart';
import 'category_picker_sheet.dart';
import 'confidence_badge.dart';
import 'extraction_field_tile.dart';

/// The centerpiece of the scanned branch: one scrollable form, no
/// sub-navigation. Every field is editable regardless of confidence, and
/// "Continuar" is gated purely on local field validity (see
/// AddExpenseState.canContinueFromReview) — never on the extraction status,
/// so a weird OCR outcome can never trap a user who already has valid data.
class ExtractionReviewStep extends StatelessWidget {
  const ExtractionReviewStep({super.key});

  @override
  Widget build(BuildContext context) {
    final cubit = context.read<AddExpenseCubit>();

    return BlocBuilder<AddExpenseCubit, AddExpenseState>(
      builder: (context, state) {
        final extraction = state.extraction;
        final expense = state.expense;

        ConfidenceLevel levelFor(String field) {
          if (state.editedFields.contains(field) || state.confirmedFields.contains(field)) {
            return ConfidenceLevel.high;
          }
          if (extraction == null) return ConfidenceLevel.low;
          return confidenceLevelFor(extraction.confidenceFor(field));
        }

        double? confidenceFor(String field) => extraction?.confidenceFor(field);

        return SingleChildScrollView(
          child: Padding(
            padding: const EdgeInsets.all(24),
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Row(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    if (state.receipt != null)
                      ClipRRect(
                        borderRadius: BorderRadius.circular(8),
                        child: SizedBox(
                          width: 64,
                          height: 64,
                          child: kIsWeb
                              ? Image.network(state.receipt!.path, fit: BoxFit.cover)
                              : Image.file(File(state.receipt!.path), fit: BoxFit.cover),
                        ),
                      ),
                    const SizedBox(width: 12),
                    Expanded(
                      child: Column(
                        crossAxisAlignment: CrossAxisAlignment.start,
                        children: [
                          Text('Datos extraídos', style: Theme.of(context).textTheme.titleMedium),
                          if (extraction?.provider == 'DianQr')
                            Padding(
                              padding: const EdgeInsets.only(top: 2),
                              child: Text(
                                'Factura electrónica DIAN · datos exactos',
                                style: TextStyle(fontSize: 11, color: Colors.blue[700]),
                              ),
                            ),
                          TextButton.icon(
                            onPressed: cubit.rescan,
                            icon: const Icon(Icons.refresh, size: 16),
                            label: const Text('Volver a escanear'),
                            style: TextButton.styleFrom(
                              padding: EdgeInsets.zero,
                              minimumSize: const Size(0, 32),
                              tapTargetSize: MaterialTapTargetSize.shrinkWrap,
                              alignment: Alignment.centerLeft,
                            ),
                          ),
                        ],
                      ),
                    ),
                  ],
                ),
                const SizedBox(height: 8),
                const Divider(),
                ExtractionFieldTile(
                  label: 'Monto',
                  value: expense.amount > 0
                      ? '${NumberFormat('#,##0.00', 'es_CO').format(expense.amount)} ${expense.currency}'
                      : '',
                  level: levelFor('amount'),
                  confidence: confidenceFor('amount'),
                  required: true,
                  onTap: () async {
                    final amount = await AmountPadSheet.show(
                      context,
                      initialAmount: expense.amount,
                      currency: expense.currency,
                      title: 'Monto',
                    );
                    if (amount != null) cubit.updateAmount(amount);
                  },
                  onConfirm: state.pendingAmberFields.contains('amount') ? () => cubit.confirmField('amount') : null,
                ),
                const Divider(height: 1),
                ExtractionFieldTile(
                  label: 'Fecha',
                  value: DateFormat('dd MMM yyyy', 'es_CO').format(expense.date),
                  level: levelFor('expenseDate'),
                  confidence: confidenceFor('expenseDate'),
                  required: true,
                  onTap: () async {
                    final picked = await showDatePicker(
                      context: context,
                      initialDate: expense.date.isAfter(DateTime.now()) ? DateTime.now() : expense.date,
                      firstDate: DateTime(2020),
                      lastDate: DateTime.now(),
                    );
                    if (picked != null) cubit.updateDate(picked);
                  },
                  onConfirm:
                      state.pendingAmberFields.contains('expenseDate') ? () => cubit.confirmField('expenseDate') : null,
                ),
                const Divider(height: 1),
                ExtractionFieldTile(
                  label: 'Comercio',
                  value: expense.merchant ?? '',
                  level: levelFor('merchant'),
                  confidence: confidenceFor('merchant'),
                  onTap: () => _editMerchant(context, cubit, expense.merchant ?? ''),
                  onConfirm:
                      state.pendingAmberFields.contains('merchant') ? () => cubit.confirmField('merchant') : null,
                ),
                const Divider(height: 1),
                BlocBuilder<CategoriesCubit, CategoriesState>(
                  builder: (context, categoriesState) {
                    final categories = categoriesState is CategoriesLoaded
                        ? categoriesState.categories
                        : const <CategoryModel>[];
                    String label = '';
                    for (final c in categories) {
                      if (c.name == expense.category) {
                        label = c.label;
                        break;
                      }
                    }
                    return ExtractionFieldTile(
                      label: 'Categoría',
                      value: label,
                      level: levelFor('suggestedCategory'),
                      confidence: confidenceFor('suggestedCategory'),
                      required: true,
                      onTap: () async {
                        final selected = await CategoryPickerSheet.show(
                          context,
                          categories: categories,
                          selected: expense.category,
                        );
                        if (selected != null) cubit.updateCategory(selected);
                      },
                      onConfirm: state.pendingAmberFields.contains('suggestedCategory')
                          ? () => cubit.confirmField('suggestedCategory')
                          : null,
                    );
                  },
                ),
                if (extraction?.taxAmount != null || expense.taxAmount != null) ...[
                  const Divider(height: 1),
                  ExtractionFieldTile(
                    label: 'IVA',
                    value: expense.taxAmount != null
                        ? '${NumberFormat('#,##0.00', 'es_CO').format(expense.taxAmount)} ${expense.currency}'
                        : '',
                    level: levelFor('taxAmount'),
                    confidence: confidenceFor('taxAmount'),
                    onTap: () async {
                      final tax = await AmountPadSheet.show(
                        context,
                        initialAmount: expense.taxAmount ?? 0,
                        currency: expense.currency,
                        title: 'IVA',
                      );
                      if (tax != null) cubit.updateTaxAmount(tax);
                    },
                    onConfirm:
                        state.pendingAmberFields.contains('taxAmount') ? () => cubit.confirmField('taxAmount') : null,
                  ),
                ],
                const Divider(height: 1),
                const SizedBox(height: 16),
                Text('Descripción (opcional)', style: Theme.of(context).textTheme.labelLarge),
                const SizedBox(height: 8),
                _DescriptionField(initialValue: expense.description, onChanged: cubit.updateDescription),
                const SizedBox(height: 24),
                if (extraction?.warning != null) ...[
                  Container(
                    width: double.infinity,
                    padding: const EdgeInsets.all(12),
                    decoration: BoxDecoration(
                      color: Colors.orange[50],
                      border: Border.all(color: Colors.orange[200]!),
                      borderRadius: BorderRadius.circular(8),
                    ),
                    child: Text(extraction!.warning!, style: TextStyle(fontSize: 12, color: Colors.orange[800])),
                  ),
                  const SizedBox(height: 16),
                ],
                SizedBox(
                  width: double.infinity,
                  child: ElevatedButton(
                    onPressed: state.canContinueFromReview ? cubit.nextStep : null,
                    child: const Text('Continuar'),
                  ),
                ),
              ],
            ),
          ),
        );
      },
    );
  }

  Future<void> _editMerchant(BuildContext context, AddExpenseCubit cubit, String current) async {
    final controller = TextEditingController(text: current);
    final result = await showModalBottomSheet<String>(
      context: context,
      isScrollControlled: true,
      shape: const RoundedRectangleBorder(borderRadius: BorderRadius.vertical(top: Radius.circular(20))),
      builder: (ctx) => Padding(
        padding: EdgeInsets.only(
          left: 24,
          right: 24,
          top: 24,
          bottom: MediaQuery.of(ctx).viewInsets.bottom + 24,
        ),
        child: Column(
          mainAxisSize: MainAxisSize.min,
          children: [
            Text('Comercio', style: Theme.of(ctx).textTheme.titleMedium),
            const SizedBox(height: 16),
            TextField(
              controller: controller,
              autofocus: true,
              textCapitalization: TextCapitalization.words,
              decoration: const InputDecoration(border: OutlineInputBorder(), hintText: 'Nombre del comercio'),
            ),
            const SizedBox(height: 16),
            SizedBox(
              width: double.infinity,
              child: ElevatedButton(
                onPressed: () => Navigator.of(ctx).pop(controller.text.trim()),
                child: const Text('Guardar'),
              ),
            ),
          ],
        ),
      ),
    );
    if (result != null) cubit.updateMerchant(result);
  }
}

/// Owns its own TextEditingController instead of building one inline in the
/// BlocBuilder above — this screen rebuilds on every field edit (amount,
/// category, etc.), and an inline `TextEditingController(text: ...)` would be
/// recreated on each of those rebuilds, dropping focus/cursor position while
/// the user is mid-sentence in the description.
class _DescriptionField extends StatefulWidget {
  final String initialValue;
  final ValueChanged<String> onChanged;

  const _DescriptionField({required this.initialValue, required this.onChanged});

  @override
  State<_DescriptionField> createState() => _DescriptionFieldState();
}

class _DescriptionFieldState extends State<_DescriptionField> {
  late final TextEditingController _controller;

  @override
  void initState() {
    super.initState();
    _controller = TextEditingController(text: widget.initialValue);
  }

  @override
  void dispose() {
    _controller.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    return TextField(
      controller: _controller,
      maxLines: 2,
      decoration: InputDecoration(
        hintText: 'Ej: Combustible gasolina extra',
        border: OutlineInputBorder(borderRadius: BorderRadius.circular(8)),
      ),
      onChanged: widget.onChanged,
    );
  }
}
