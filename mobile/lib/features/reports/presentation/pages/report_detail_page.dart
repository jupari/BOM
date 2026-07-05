import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:go_router/go_router.dart';
import 'package:image_picker/image_picker.dart';
import 'package:intl/intl.dart';
import '../../../../core/models/report_model.dart';
import '../../../../core/models/expense_model.dart';
import '../../../../features/expenses/data/expenses_repository.dart';
import '../../../../features/categories/data/category_model.dart';
import '../../../../features/categories/presentation/categories_cubit.dart';
import '../../../../shared/widgets/status_chip.dart';

class ReportDetailPage extends StatefulWidget {
  final ReportModel report;

  const ReportDetailPage({super.key, required this.report});

  @override
  State<ReportDetailPage> createState() => _ReportDetailPageState();
}

class _ReportDetailPageState extends State<ReportDetailPage> {
  late ReportModel _report;

  @override
  void initState() {
    super.initState();
    _report = widget.report;
    context.read<CategoriesCubit>().loadCategories();
  }

  String _formatCurrency(double amount) =>
      NumberFormat('#,##0.00', 'es_CO').format(amount);

  String _formatDate(DateTime date) =>
      DateFormat('dd MMM yyyy', 'es_CO').format(date);

  String _formatPeriod(DateTime date) =>
      DateFormat('MMMM yyyy', 'es_CO').format(date);

  Future<void> _refreshReport() async {
    try {
      final reports = await context.read<ExpensesRepository>().getMyReports();
      final updated = reports.firstWhere(
        (r) => r.id == _report.id,
        orElse: () => _report,
      );
      if (mounted) setState(() => _report = updated);
    } catch (_) {}
  }

  Future<void> _navigateToAddExpense() async {
    await context.pushNamed('add-expense', extra: _report.id);
    if (mounted) await _refreshReport();
  }

  Future<void> _reopenReport() async {
    try {
      final updated =
          await context.read<ExpensesRepository>().reopenReport(_report.id);
      if (mounted) setState(() => _report = updated);
    } catch (e) {
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(
          const SnackBar(content: Text('No se pudo reabrir el reporte')),
        );
      }
    }
  }

  Future<void> _deleteExpense(ExpenseModel expense) async {
    final confirm = await showDialog<bool>(
      context: context,
      builder: (ctx) => AlertDialog(
        title: const Text('Eliminar gasto'),
        content: Text(
          '¿Eliminar "${expense.category}" por ${_formatCurrency(expense.amount)} ${expense.currency}?',
        ),
        actions: [
          TextButton(
            onPressed: () => Navigator.pop(ctx, false),
            child: const Text('Cancelar'),
          ),
          TextButton(
            style: TextButton.styleFrom(foregroundColor: Colors.red),
            onPressed: () => Navigator.pop(ctx, true),
            child: const Text('Eliminar'),
          ),
        ],
      ),
    );
    if (confirm != true || !mounted) return;

    try {
      await context.read<ExpensesRepository>().deleteExpense(expense.id!);
      await _refreshReport();
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(
          const SnackBar(content: Text('Gasto eliminado')),
        );
      }
    } catch (e) {
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(
          const SnackBar(content: Text('Error al eliminar el gasto')),
        );
      }
    }
  }

  Future<void> _showEditSheet(ExpenseModel expense) async {
    final repo = context.read<ExpensesRepository>();

    String selectedCategory = expense.category;
    final amountCtrl =
        TextEditingController(text: expense.amount.toStringAsFixed(2));
    String selectedCurrency = expense.currency;
    final descCtrl = TextEditingController(text: expense.description);
    DateTime selectedDate = expense.date;
    XFile? newReceipt;
    bool saving = false;

    final categoriesState = context.read<CategoriesCubit>().state;
    final categories = categoriesState is CategoriesLoaded
        ? categoriesState.categories
        : <CategoryModel>[];
    const currencies = ['COP', 'USD', 'EUR'];

    await showModalBottomSheet(
      context: context,
      isScrollControlled: true,
      backgroundColor: Colors.white,
      shape: const RoundedRectangleBorder(
        borderRadius: BorderRadius.vertical(top: Radius.circular(20)),
      ),
      builder: (ctx) => StatefulBuilder(
        builder: (ctx, setSheetState) {
          Future<void> pickImage() async {
            final picker = ImagePicker();
            final picked =
                await picker.pickImage(source: ImageSource.gallery, imageQuality: 80);
            if (picked != null) setSheetState(() => newReceipt = picked);
          }

          Future<void> pickDate() async {
            final picked = await showDatePicker(
              context: ctx,
              initialDate: selectedDate,
              firstDate: DateTime(2020),
              lastDate: DateTime.now(),
            );
            if (picked != null) setSheetState(() => selectedDate = picked);
          }

          Future<void> save() async {
            final amount = double.tryParse(amountCtrl.text.replaceAll(',', '.'));
            if (amount == null || amount <= 0) {
              ScaffoldMessenger.of(ctx).showSnackBar(
                const SnackBar(content: Text('Ingresa un monto válido')),
              );
              return;
            }

            setSheetState(() => saving = true);
            try {
              await repo.updateExpense(expense.id!, {
                'category': selectedCategory,
                'amount': amount,
                'currency': selectedCurrency,
                'expenseDate': selectedDate.toUtc().toIso8601String(),
                'description': descCtrl.text.trim(),
              });

              if (newReceipt != null) {
                final bytes = await newReceipt!.readAsBytes();
                await repo.uploadReceipt(expense.id!, bytes, newReceipt!.name);
              }

              if (ctx.mounted) Navigator.pop(ctx);
              await _refreshReport();
              if (mounted) {
                ScaffoldMessenger.of(context).showSnackBar(
                  const SnackBar(content: Text('Gasto actualizado')),
                );
              }
            } catch (e) {
              setSheetState(() => saving = false);
              if (ctx.mounted) {
                ScaffoldMessenger.of(ctx).showSnackBar(
                  const SnackBar(content: Text('Error al guardar los cambios')),
                );
              }
            }
          }

          return Padding(
            padding: EdgeInsets.only(
              left: 24,
              right: 24,
              top: 24,
              bottom: MediaQuery.of(ctx).viewInsets.bottom + 24,
            ),
            child: SingleChildScrollView(
              child: Column(
                mainAxisSize: MainAxisSize.min,
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Row(
                    mainAxisAlignment: MainAxisAlignment.spaceBetween,
                    children: [
                      Text(
                        'Editar gasto',
                        style: Theme.of(ctx).textTheme.titleLarge?.copyWith(
                              fontWeight: FontWeight.bold,
                            ),
                      ),
                      IconButton(
                        icon: const Icon(Icons.close),
                        onPressed: () => Navigator.pop(ctx),
                      ),
                    ],
                  ),
                  const SizedBox(height: 20),

                  // Categoría
                  Text('Categoría',
                      style: Theme.of(ctx)
                          .textTheme
                          .labelMedium
                          ?.copyWith(color: Colors.grey[600])),
                  const SizedBox(height: 6),
                  DropdownButtonFormField<String>(
                    initialValue: selectedCategory,
                    decoration: InputDecoration(
                      border: OutlineInputBorder(
                          borderRadius: BorderRadius.circular(10)),
                      contentPadding: const EdgeInsets.symmetric(
                          horizontal: 12, vertical: 14),
                    ),
                    items: categories
                        .map((c) => DropdownMenuItem(
                            value: c.name,
                            child: Row(children: [
                              Icon(c.iconData, size: 18, color: Colors.grey[700]),
                              const SizedBox(width: 8),
                              Text(c.label.isEmpty
                                  ? c.label
                                  : '${c.label[0].toUpperCase()}${c.label.substring(1).toLowerCase()}'),
                            ])))
                        .toList(),
                    onChanged: (v) =>
                        setSheetState(() => selectedCategory = v!),
                  ),
                  const SizedBox(height: 16),

                  // Monto + Moneda
                  Row(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      Expanded(
                        flex: 3,
                        child: Column(
                          crossAxisAlignment: CrossAxisAlignment.start,
                          children: [
                            Text('Monto',
                                style: Theme.of(ctx)
                                    .textTheme
                                    .labelMedium
                                    ?.copyWith(color: Colors.grey[600])),
                            const SizedBox(height: 6),
                            TextFormField(
                              controller: amountCtrl,
                              keyboardType: const TextInputType.numberWithOptions(
                                  decimal: true),
                              inputFormatters: [
                                FilteringTextInputFormatter.allow(
                                    RegExp(r'[\d.,]')),
                              ],
                              decoration: InputDecoration(
                                border: OutlineInputBorder(
                                    borderRadius: BorderRadius.circular(10)),
                                contentPadding: const EdgeInsets.symmetric(
                                    horizontal: 12, vertical: 14),
                              ),
                            ),
                          ],
                        ),
                      ),
                      const SizedBox(width: 12),
                      Expanded(
                        flex: 2,
                        child: Column(
                          crossAxisAlignment: CrossAxisAlignment.start,
                          children: [
                            Text('Moneda',
                                style: Theme.of(ctx)
                                    .textTheme
                                    .labelMedium
                                    ?.copyWith(color: Colors.grey[600])),
                            const SizedBox(height: 6),
                            DropdownButtonFormField<String>(
                              initialValue: selectedCurrency,
                              decoration: InputDecoration(
                                border: OutlineInputBorder(
                                    borderRadius: BorderRadius.circular(10)),
                                contentPadding: const EdgeInsets.symmetric(
                                    horizontal: 12, vertical: 14),
                              ),
                              items: currencies
                                  .map((c) => DropdownMenuItem(
                                      value: c, child: Text(c)))
                                  .toList(),
                              onChanged: (v) =>
                                  setSheetState(() => selectedCurrency = v!),
                            ),
                          ],
                        ),
                      ),
                    ],
                  ),
                  const SizedBox(height: 16),

                  // Descripción
                  Text('Descripción',
                      style: Theme.of(ctx)
                          .textTheme
                          .labelMedium
                          ?.copyWith(color: Colors.grey[600])),
                  const SizedBox(height: 6),
                  TextFormField(
                    controller: descCtrl,
                    maxLines: 3,
                    decoration: InputDecoration(
                      hintText: 'Describe el gasto...',
                      border: OutlineInputBorder(
                          borderRadius: BorderRadius.circular(10)),
                      contentPadding: const EdgeInsets.symmetric(
                          horizontal: 12, vertical: 14),
                    ),
                  ),
                  const SizedBox(height: 16),

                  // Fecha
                  Text('Fecha',
                      style: Theme.of(ctx)
                          .textTheme
                          .labelMedium
                          ?.copyWith(color: Colors.grey[600])),
                  const SizedBox(height: 6),
                  InkWell(
                    onTap: pickDate,
                    borderRadius: BorderRadius.circular(10),
                    child: Container(
                      width: double.infinity,
                      padding: const EdgeInsets.symmetric(
                          horizontal: 12, vertical: 14),
                      decoration: BoxDecoration(
                        border: Border.all(color: Colors.grey[400]!),
                        borderRadius: BorderRadius.circular(10),
                      ),
                      child: Row(
                        children: [
                          Icon(Icons.calendar_today,
                              size: 18, color: Colors.grey[600]),
                          const SizedBox(width: 8),
                          Text(
                            DateFormat('dd MMM yyyy', 'es_CO')
                                .format(selectedDate),
                            style: Theme.of(ctx).textTheme.bodyMedium,
                          ),
                        ],
                      ),
                    ),
                  ),
                  const SizedBox(height: 16),

                  // Foto/comprobante
                  Text('Comprobante',
                      style: Theme.of(ctx)
                          .textTheme
                          .labelMedium
                          ?.copyWith(color: Colors.grey[600])),
                  const SizedBox(height: 6),
                  InkWell(
                    onTap: pickImage,
                    borderRadius: BorderRadius.circular(10),
                    child: Container(
                      width: double.infinity,
                      padding: const EdgeInsets.symmetric(
                          horizontal: 12, vertical: 14),
                      decoration: BoxDecoration(
                        border: Border.all(
                          color: newReceipt != null
                              ? Theme.of(ctx).colorScheme.primary
                              : Colors.grey[400]!,
                        ),
                        borderRadius: BorderRadius.circular(10),
                        color: newReceipt != null
                            ? Theme.of(ctx)
                                .colorScheme
                                .primary
                                .withValues(alpha: 0.05)
                            : null,
                      ),
                      child: Row(
                        children: [
                          Icon(
                            newReceipt != null
                                ? Icons.check_circle
                                : Icons.add_a_photo,
                            size: 18,
                            color: newReceipt != null
                                ? Theme.of(ctx).colorScheme.primary
                                : Colors.grey[600],
                          ),
                          const SizedBox(width: 8),
                          Text(
                            newReceipt != null
                                ? newReceipt!.name
                                : expense.receiptUrl != null
                                    ? 'Cambiar foto adjunta'
                                    : 'Adjuntar foto (opcional)',
                            style: Theme.of(ctx).textTheme.bodyMedium?.copyWith(
                                  color: newReceipt != null
                                      ? Theme.of(ctx).colorScheme.primary
                                      : Colors.grey[700],
                                ),
                            overflow: TextOverflow.ellipsis,
                          ),
                        ],
                      ),
                    ),
                  ),
                  const SizedBox(height: 28),

                  // Guardar
                  SizedBox(
                    width: double.infinity,
                    child: ElevatedButton(
                      onPressed: saving ? null : save,
                      style: ElevatedButton.styleFrom(
                        padding: const EdgeInsets.symmetric(vertical: 16),
                        shape: RoundedRectangleBorder(
                            borderRadius: BorderRadius.circular(12)),
                      ),
                      child: saving
                          ? const SizedBox(
                              height: 20,
                              width: 20,
                              child: CircularProgressIndicator(
                                  strokeWidth: 2,
                                  valueColor: AlwaysStoppedAnimation<Color>(
                                      Colors.white)),
                            )
                          : const Text('Guardar cambios',
                              style: TextStyle(fontSize: 16)),
                    ),
                  ),
                ],
              ),
            ),
          );
        },
      ),
    );

    amountCtrl.dispose();
    descCtrl.dispose();
  }

  @override
  Widget build(BuildContext context) {
    final sortedExpenses = [..._report.expenses]
      ..sort((a, b) => b.date.compareTo(a.date));
    final isDraft = _report.status == 'Draft';
    final isRejected = _report.status.toUpperCase() == 'REJECTED';

    return Scaffold(
      appBar: AppBar(
        title: Text(_report.title),
      ),
      floatingActionButton: isDraft
          ? FloatingActionButton.extended(
              onPressed: _navigateToAddExpense,
              icon: const Icon(Icons.add),
              label: const Text('Agregar gasto'),
            )
          : isRejected
              ? FloatingActionButton.extended(
                  onPressed: _reopenReport,
                  backgroundColor: Colors.orange,
                  icon: const Icon(Icons.edit),
                  label: const Text('Corregir y reenviar'),
                )
              : null,
      body: RefreshIndicator(
        onRefresh: _refreshReport,
        child: ListView(
          children: [
            // Summary card
            Padding(
              padding: const EdgeInsets.all(16),
              child: Card(
                child: Padding(
                  padding: const EdgeInsets.all(16),
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      Row(
                        mainAxisAlignment: MainAxisAlignment.spaceBetween,
                        children: [
                          Text(
                            _formatPeriod(_report.periodMonth),
                            style: Theme.of(context).textTheme.titleMedium,
                          ),
                          StatusChip(status: _report.status),
                        ],
                      ),
                      const SizedBox(height: 16),
                      Text(
                        'Total',
                        style: Theme.of(context)
                            .textTheme
                            .bodySmall
                            ?.copyWith(color: Colors.grey[600]),
                      ),
                      Text(
                        '${_formatCurrency(_report.totalAmount)} ${_report.currency}',
                        style: Theme.of(context)
                            .textTheme
                            .headlineSmall
                            ?.copyWith(
                              fontWeight: FontWeight.bold,
                              color: Theme.of(context).colorScheme.primary,
                            ),
                      ),
                      if (_report.rejectionComment != null) ...[
                        const SizedBox(height: 16),
                        Container(
                          width: double.infinity,
                          padding: const EdgeInsets.all(12),
                          decoration: BoxDecoration(
                            color:
                                const Color(0xFFDC2626).withValues(alpha: 0.1),
                            borderRadius: BorderRadius.circular(8),
                          ),
                          child: Column(
                            crossAxisAlignment: CrossAxisAlignment.start,
                            children: [
                              Text(
                                isDraft
                                    ? 'Fue rechazado por:'
                                    : 'Motivo del rechazo:',
                                style: Theme.of(context)
                                    .textTheme
                                    .bodySmall
                                    ?.copyWith(
                                      fontWeight: FontWeight.bold,
                                      color: const Color(0xFFDC2626),
                                    ),
                              ),
                              const SizedBox(height: 4),
                              Text(
                                _report.rejectionComment!,
                                style: Theme.of(context).textTheme.bodySmall,
                              ),
                            ],
                          ),
                        ),
                      ],
                    ],
                  ),
                ),
              ),
            ),

            // Section header
            Padding(
              padding: const EdgeInsets.symmetric(horizontal: 16),
              child: Text(
                'Gastos (${_report.expenses.length})',
                style: Theme.of(context).textTheme.labelLarge?.copyWith(
                      color: Theme.of(context).colorScheme.primary,
                      fontWeight: FontWeight.bold,
                    ),
              ),
            ),
            const SizedBox(height: 8),

            if (sortedExpenses.isEmpty)
              Padding(
                padding: const EdgeInsets.all(24),
                child: Center(
                  child: Column(
                    children: [
                      Icon(Icons.receipt_long,
                          size: 48, color: Colors.grey[300]),
                      const SizedBox(height: 12),
                      Text(
                        'Este reporte no tiene gastos registrados',
                        style: Theme.of(context).textTheme.bodySmall,
                      ),
                    ],
                  ),
                ),
              )
            else
              ...sortedExpenses.map(
                (expense) => _ExpenseTile(
                  expense: expense,
                  isDraft: isDraft,
                  formatCurrency: _formatCurrency,
                  formatDate: _formatDate,
                  onEdit: () => _showEditSheet(expense),
                  onDelete: () => _deleteExpense(expense),
                ),
              ),
            const SizedBox(height: 80),
          ],
        ),
      ),
    );
  }
}

class _ExpenseTile extends StatelessWidget {
  final ExpenseModel expense;
  final bool isDraft;
  final String Function(double) formatCurrency;
  final String Function(DateTime) formatDate;
  final VoidCallback onEdit;
  final VoidCallback onDelete;

  const _ExpenseTile({
    required this.expense,
    required this.isDraft,
    required this.formatCurrency,
    required this.formatDate,
    required this.onEdit,
    required this.onDelete,
  });


  @override
  Widget build(BuildContext context) {
    return Card(
      margin: const EdgeInsets.symmetric(horizontal: 16, vertical: 6),
      child: Padding(
        padding: const EdgeInsets.all(12),
        child: Row(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            // Thumbnail / receipt
            if (expense.receiptUrl != null)
              GestureDetector(
                onTap: () => context.pushNamed('receipt-viewer',
                    extra: expense.receiptUrl),
                child: ClipRRect(
                  borderRadius: BorderRadius.circular(8),
                  child: Image.network(
                    expense.receiptUrl!,
                    width: 64,
                    height: 64,
                    fit: BoxFit.cover,
                    errorBuilder: (context2, err, stack) => Container(
                      width: 64,
                      height: 64,
                      color: Colors.grey[200],
                      child: Icon(Icons.broken_image, color: Colors.grey[400]),
                    ),
                  ),
                ),
              )
            else
              Container(
                width: 64,
                height: 64,
                decoration: BoxDecoration(
                  color: Colors.grey[100],
                  borderRadius: BorderRadius.circular(8),
                ),
                child: Icon(Icons.receipt, color: Colors.grey[400]),
              ),
            const SizedBox(width: 12),

            // Info
            Expanded(
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  BlocBuilder<CategoriesCubit, CategoriesState>(
                    builder: (context, state) {
                      final label = context
                          .read<CategoriesCubit>()
                          .getLabel(expense.category);
                      final display = label.isEmpty
                          ? label
                          : '${label[0].toUpperCase()}${label.substring(1).toLowerCase()}';
                      return Text(
                        display,
                        style: const TextStyle(fontWeight: FontWeight.w600),
                      );
                    },
                  ),
                  const SizedBox(height: 2),
                  if (expense.description.isNotEmpty)
                    Text(
                      expense.description,
                      style: Theme.of(context).textTheme.bodySmall,
                      maxLines: 2,
                      overflow: TextOverflow.ellipsis,
                    ),
                  const SizedBox(height: 4),
                  Text(
                    formatDate(expense.date),
                    style: Theme.of(context)
                        .textTheme
                        .bodySmall
                        ?.copyWith(color: Colors.grey[600]),
                  ),
                  if (expense.policyViolation == true) ...[
                    const SizedBox(height: 6),
                    GestureDetector(
                      onTap: () => showDialog<void>(
                        context: context,
                        builder: (ctx) => AlertDialog(
                          icon: const Icon(Icons.warning_amber_rounded,
                              color: Colors.orange, size: 40),
                          title: const Text('Advertencia de política'),
                          content: Text(expense.violationMessage ??
                              'Este gasto supera los límites de la política de la empresa.'),
                          actions: [
                            TextButton(
                              onPressed: () => Navigator.of(ctx).pop(),
                              child: const Text('Cerrar'),
                            ),
                          ],
                        ),
                      ),
                      child: Container(
                        padding: const EdgeInsets.symmetric(
                            horizontal: 6, vertical: 2),
                        decoration: BoxDecoration(
                          color: Colors.orange[50],
                          border: Border.all(color: Colors.orange[300]!),
                          borderRadius: BorderRadius.circular(4),
                        ),
                        child: Row(
                          mainAxisSize: MainAxisSize.min,
                          children: [
                            Icon(Icons.warning_amber_rounded,
                                size: 12, color: Colors.orange[700]),
                            const SizedBox(width: 4),
                            Text(
                              'Violación de política',
                              style: TextStyle(
                                fontSize: 10,
                                color: Colors.orange[800],
                                fontWeight: FontWeight.w600,
                              ),
                            ),
                          ],
                        ),
                      ),
                    ),
                  ],
                ],
              ),
            ),
            const SizedBox(width: 8),

            // Amount + actions
            Column(
              crossAxisAlignment: CrossAxisAlignment.end,
              children: [
                Text(
                  '${formatCurrency(expense.amount)} ${expense.currency}',
                  style: const TextStyle(fontWeight: FontWeight.bold),
                ),
                if (isDraft)
                  PopupMenuButton<String>(
                    icon: const Icon(Icons.more_vert, size: 20),
                    onSelected: (value) {
                      if (value == 'edit') onEdit();
                      if (value == 'delete') onDelete();
                    },
                    itemBuilder: (_) => const [
                      PopupMenuItem(
                        value: 'edit',
                        child: Row(
                          children: [
                            Icon(Icons.edit, size: 18),
                            SizedBox(width: 8),
                            Text('Editar'),
                          ],
                        ),
                      ),
                      PopupMenuItem(
                        value: 'delete',
                        child: Row(
                          children: [
                            Icon(Icons.delete, size: 18, color: Colors.red),
                            SizedBox(width: 8),
                            Text('Eliminar',
                                style: TextStyle(color: Colors.red)),
                          ],
                        ),
                      ),
                    ],
                  ),
              ],
            ),
          ],
        ),
      ),
    );
  }
}
