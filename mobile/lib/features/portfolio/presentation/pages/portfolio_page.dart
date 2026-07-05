import 'package:flutter/material.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:intl/intl.dart';
import '../portfolio_cubit.dart';
import '../../../../core/models/invoice_model.dart';
import '../../../../core/widgets/main_menu_back_button.dart';

class PortfolioPage extends StatefulWidget {
  const PortfolioPage({super.key});

  @override
  State<PortfolioPage> createState() => _PortfolioPageState();
}

class _PortfolioPageState extends State<PortfolioPage> {
  late PortfolioCubit _cubit;
  String? _statusFilter;

  static const _statuses = [
    ('Todos', null),
    ('Pendiente', 'Pending'),
    ('Parcial', 'PartiallyPaid'),
    ('Vencido', 'Overdue'),
  ];

  @override
  void didChangeDependencies() {
    super.didChangeDependencies();
    _cubit = context.read<PortfolioCubit>();
  }

  @override
  void initState() {
    super.initState();
    WidgetsBinding.instance.addPostFrameCallback((_) {
      _cubit.loadInvoices();
    });
  }

  @override
  Widget build(BuildContext context) {
    final fmt = NumberFormat.currency(locale: 'es_CO', symbol: '\$');
    return Scaffold(
      appBar: AppBar(
        leading: const MainMenuBackButton(),
        title: const Text('Cartera'),
        actions: [
          PopupMenuButton<String?>(
            icon: const Icon(Icons.filter_list),
            onSelected: (v) {
              setState(() => _statusFilter = v);
              _cubit.loadInvoices(status: v);
            },
            itemBuilder: (_) => _statuses
                .map((s) => PopupMenuItem(value: s.$2, child: Text(s.$1)))
                .toList(),
          ),
        ],
      ),
      body: BlocConsumer<PortfolioCubit, PortfolioState>(
        listener: (context, state) {
          if (state is PaymentSuccess) {
            ScaffoldMessenger.of(context).showSnackBar(
              SnackBar(
                content: Text(
                    'Abono de ${fmt.format(state.payment.amount)} registrado'),
                backgroundColor: Colors.green,
              ),
            );
            _cubit.loadInvoices(status: _statusFilter);
          }
          if (state is PortfolioError) {
            ScaffoldMessenger.of(context).showSnackBar(
              SnackBar(
                  content: Text(state.message), backgroundColor: Colors.red),
            );
          }
        },
        builder: (context, state) {
          if (state is PortfolioLoading || state is PortfolioInitial) {
            return const Center(child: CircularProgressIndicator());
          }
          if (state is PortfolioError) {
            return Center(
              child: Column(
                mainAxisAlignment: MainAxisAlignment.center,
                children: [
                  Text(state.message),
                  ElevatedButton(
                    onPressed: () => _cubit.loadInvoices(status: _statusFilter),
                    child: const Text('Reintentar'),
                  ),
                ],
              ),
            );
          }
          final loaded = state is PortfolioLoaded ? state : null;
          final invoices = loaded?.invoices ?? [];
          return RefreshIndicator(
            onRefresh: () => _cubit.loadInvoices(status: _statusFilter),
            child: Column(
              children: [
                if (loaded != null)
                  Container(
                    width: double.infinity,
                    color: Theme.of(context).colorScheme.primaryContainer,
                    padding: const EdgeInsets.all(16),
                    child: Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: [
                        Text('Saldo total pendiente',
                            style: Theme.of(context).textTheme.bodySmall),
                        Text(
                          fmt.format(loaded.totalBalance),
                          style: Theme.of(context)
                              .textTheme
                              .headlineSmall
                              ?.copyWith(fontWeight: FontWeight.bold),
                        ),
                      ],
                    ),
                  ),
                Expanded(
                  child: invoices.isEmpty
                      ? const Center(child: Text('No hay facturas'))
                      : ListView.builder(
                          itemCount: invoices.length,
                          itemBuilder: (_, i) =>
                              _InvoiceCard(invoice: invoices[i]),
                        ),
                ),
              ],
            ),
          );
        },
      ),
    );
  }
}

class _InvoiceCard extends StatelessWidget {
  final InvoiceModel invoice;
  const _InvoiceCard({required this.invoice});

  Color get _color => switch (invoice.status) {
        'Paid' => Colors.green,
        'PartiallyPaid' => Colors.orange,
        'Overdue' => Colors.red,
        _ => Colors.blue,
      };

  String get _label => switch (invoice.status) {
        'Paid' => 'Pagada',
        'PartiallyPaid' => 'Parcial',
        'Overdue' => 'Vencida',
        _ => 'Pendiente',
      };

  @override
  Widget build(BuildContext context) {
    final fmt = NumberFormat.currency(locale: 'es_CO', symbol: '\$');
    final dateFmt = DateFormat('dd/MM/yyyy');
    return Card(
      margin: const EdgeInsets.symmetric(horizontal: 12, vertical: 6),
      child: ListTile(
        title: Row(
          children: [
            Expanded(
              child: Text(
                '${invoice.invoiceNumber} — ${invoice.customerName}',
                style: const TextStyle(fontWeight: FontWeight.w600),
              ),
            ),
            Chip(
              label: Text(_label,
                  style: const TextStyle(color: Colors.white, fontSize: 11)),
              backgroundColor: _color,
              padding: EdgeInsets.zero,
              materialTapTargetSize: MaterialTapTargetSize.shrinkWrap,
            ),
          ],
        ),
        subtitle: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Text('Saldo: ${fmt.format(invoice.balance)} / ${fmt.format(invoice.amount)}'),
            Text('Vence: ${dateFmt.format(invoice.dueAt)}',
                style: TextStyle(
                  color: invoice.isOverdue ? Colors.red : null,
                )),
          ],
        ),
        trailing: invoice.isPaid
            ? null
            : IconButton(
                icon: const Icon(Icons.payment),
                onPressed: () => _showPaymentDialog(context),
              ),
      ),
    );
  }

  void _showPaymentDialog(BuildContext context) {
    showDialog<void>(
        context: context,
        builder: (_) => _PaymentDialog(invoice: invoice));
  }
}

class _PaymentDialog extends StatefulWidget {
  final InvoiceModel invoice;
  const _PaymentDialog({required this.invoice});

  @override
  State<_PaymentDialog> createState() => _PaymentDialogState();
}

class _PaymentDialogState extends State<_PaymentDialog> {
  final _formKey = GlobalKey<FormState>();
  final _amountCtrl = TextEditingController();
  final _referenceCtrl = TextEditingController();
  final _notesCtrl = TextEditingController();
  String _method = 'Cash';

  static const _methods = [
    ('Efectivo', 'Cash'),
    ('Cheque', 'Check'),
    ('Transferencia', 'Transfer'),
  ];

  @override
  void dispose() {
    _amountCtrl.dispose();
    _referenceCtrl.dispose();
    _notesCtrl.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    final fmt = NumberFormat.currency(locale: 'es_CO', symbol: '\$');
    return AlertDialog(
      title: Text('Registrar abono\n${widget.invoice.invoiceNumber}'),
      content: Form(
        key: _formKey,
        child: SingleChildScrollView(
          child: Column(
            mainAxisSize: MainAxisSize.min,
            children: [
              Text('Saldo pendiente: ${fmt.format(widget.invoice.balance)}'),
              const SizedBox(height: 12),
              TextFormField(
                controller: _amountCtrl,
                decoration: const InputDecoration(labelText: 'Monto *'),
                keyboardType:
                    const TextInputType.numberWithOptions(decimal: true),
                validator: (v) {
                  final n = double.tryParse(v ?? '');
                  if (n == null || n <= 0) return 'Monto inválido';
                  if (n > widget.invoice.balance) {
                    return 'Supera el saldo (${fmt.format(widget.invoice.balance)})';
                  }
                  return null;
                },
              ),
              const SizedBox(height: 8),
              DropdownButtonFormField<String>(
                initialValue: _method,
                decoration: const InputDecoration(labelText: 'Método *'),
                items: _methods
                    .map((m) => DropdownMenuItem(
                        value: m.$2, child: Text(m.$1)))
                    .toList(),
                onChanged: (v) => setState(() => _method = v!),
              ),
              const SizedBox(height: 8),
              TextFormField(
                controller: _referenceCtrl,
                decoration: const InputDecoration(
                    labelText: 'Referencia (cheque/transf.)'),
              ),
              const SizedBox(height: 8),
              TextFormField(
                controller: _notesCtrl,
                decoration: const InputDecoration(labelText: 'Notas'),
                maxLines: 2,
              ),
            ],
          ),
        ),
      ),
      actions: [
        TextButton(
          onPressed: () => Navigator.pop(context),
          child: const Text('Cancelar'),
        ),
        ElevatedButton(
          onPressed: _submit,
          child: const Text('Registrar'),
        ),
      ],
    );
  }

  void _submit() {
    if (!_formKey.currentState!.validate()) return;
    context.read<PortfolioCubit>().registerPayment(
          invoiceId: widget.invoice.id,
          amount: double.parse(_amountCtrl.text),
          method: _method,
          reference:
              _referenceCtrl.text.isEmpty ? null : _referenceCtrl.text,
          notes: _notesCtrl.text.isEmpty ? null : _notesCtrl.text,
        );
    Navigator.pop(context);
  }
}
