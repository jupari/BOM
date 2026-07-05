import 'package:flutter/material.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:go_router/go_router.dart';
import 'package:image_picker/image_picker.dart';
import '../../../../core/models/expense_model.dart';
import '../../data/expenses_repository.dart';
import '../../../../features/categories/presentation/categories_cubit.dart';
import '../widgets/amount_input.dart';
import '../widgets/category_selector.dart';
import '../widgets/confirm_expense.dart';
import '../widgets/receipt_capture.dart';

class AddExpensePage extends StatefulWidget {
  final String? reportId;

  const AddExpensePage({super.key, this.reportId});

  @override
  State<AddExpensePage> createState() => _AddExpensePageState();
}

class _AddExpensePageState extends State<AddExpensePage> {
  late ExpensesRepository _expensesRepository;
  late PageController _pageController;
  int _currentStep = 0;
  bool _isLoading = false;
  String? _reportId;

  ExpenseModel _expense = ExpenseModel.empty();
  XFile? _selectedReceipt;

  @override
  void initState() {
    super.initState();
    _pageController = PageController();
    _expensesRepository = context.read<ExpensesRepository>();

    // El reportId debe llegar desde la pantalla de inicio: el empleado
    // selecciona previamente uno de sus reportes asignados (estado Draft).
    if (widget.reportId != null && widget.reportId!.isNotEmpty) {
      _reportId = widget.reportId;
    } else {
      WidgetsBinding.instance.addPostFrameCallback((_) {
        if (!mounted) return;
        ScaffoldMessenger.of(context).showSnackBar(
          const SnackBar(
            content: Text(
              'Debes seleccionar un reporte asignado antes de registrar un gasto.',
            ),
            backgroundColor: Colors.red,
            duration: Duration(seconds: 3),
          ),
        );
        context.pop();
      });
    }
  }

  @override
  void dispose() {
    _pageController.dispose();
    super.dispose();
  }

  void _nextStep() {
    if (_currentStep < 3) {
      _pageController.nextPage(
        duration: const Duration(milliseconds: 300),
        curve: Curves.easeInOut,
      );
    }
  }

  void _previousStep() {
    if (_currentStep > 0) {
      _pageController.previousPage(
        duration: const Duration(milliseconds: 300),
        curve: Curves.easeInOut,
      );
    } else {
      context.pop();
    }
  }

  void _onCategorySelected(String category) {
    setState(() {
      _expense = _expense.copyWith(category: category);
    });
    Future.delayed(const Duration(milliseconds: 300), _nextStep);
  }

  void _onAmountChanged(double amount, String currency, String description) {
    setState(() {
      _expense = _expense.copyWith(
        amount: amount,
        currency: currency,
        description: description,
      );
    });
  }

  void _onReceiptSelected(XFile? receipt) {
    setState(() {
      _selectedReceipt = receipt;
      if (receipt != null) {
        _expense = _expense.copyWith(receiptUrl: receipt.path);
      }
    });
  }

  Future<void> _onConfirmExpense() async {
    setState(() {
      _isLoading = true;
    });

    try {
      final expenseWithReport = _expense.copyWith(reportId: _reportId);
      final created =
          await _expensesRepository.createExpense(expenseWithReport);

      if (_selectedReceipt != null) {
        final bytes = await _selectedReceipt!.readAsBytes();
        await _expensesRepository.uploadReceipt(
          created.id!,
          bytes,
          _selectedReceipt!.name,
        );
      }

      setState(() {
        _isLoading = false;
      });

      if (!mounted) return;

      if (created.policyViolation == true) {
        await showDialog<void>(
          context: context,
          barrierDismissible: false,
          builder: (ctx) => AlertDialog(
            icon: const Icon(Icons.warning_amber_rounded,
                color: Colors.orange, size: 48),
            title: const Text('Advertencia de política'),
            content: Text(
              created.violationMessage ??
                  'Este gasto supera los límites establecidos por la política de la empresa.',
            ),
            actions: [
              TextButton(
                onPressed: () => Navigator.of(ctx).pop(),
                child: const Text('Entendido'),
              ),
            ],
          ),
        );
      }

      if (mounted) context.pop();
    } catch (e) {
      setState(() {
        _isLoading = false;
      });

      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(
          SnackBar(
            content: Text('Error al guardar gasto: $e'),
            backgroundColor: Colors.red[600],
            duration: const Duration(seconds: 3),
          ),
        );
      }
    }
  }

  Widget _buildAppBarTitle() {
    if (_currentStep == 0 || _expense.category.isEmpty) {
      return const Text('Nuevo Gasto');
    }
    final cubit = context.read<CategoriesCubit>();
    final state = cubit.state;
    final rawLabel = cubit.getLabel(_expense.category);
    final label = rawLabel.isEmpty
        ? rawLabel
        : '${rawLabel[0].toUpperCase()}${rawLabel.substring(1).toLowerCase()}';
    final icon = state is CategoriesLoaded
        ? state.categories
            .firstWhere((c) => c.name == _expense.category,
                orElse: () => state.categories.first)
            .iconData
        : Icons.category;

    return Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      mainAxisSize: MainAxisSize.min,
      children: [
        const Text('Nuevo Gasto', style: TextStyle(fontSize: 16, fontWeight: FontWeight.w600)),
        Row(
          mainAxisSize: MainAxisSize.min,
          children: [
            Icon(icon, size: 13, color: Colors.white.withValues(alpha: 0.85)),
            const SizedBox(width: 4),
            Text(
              label,
              style: const TextStyle(fontSize: 12, color: Colors.white70, fontWeight: FontWeight.normal),
            ),
          ],
        ),
      ],
    );
  }

  @override
  Widget build(BuildContext context) {
    if (_reportId == null) {
      return const Scaffold(
        body: Center(child: CircularProgressIndicator()),
      );
    }

    return Scaffold(
      appBar: AppBar(
        title: _buildAppBarTitle(),
        elevation: 0,
        automaticallyImplyLeading: false,
        leading: IconButton(
          icon: const Icon(Icons.arrow_back),
          tooltip: 'Atrás',
          onPressed: _isLoading ? null : _previousStep,
        ),
        actions: [
          Padding(
            padding: const EdgeInsets.symmetric(horizontal: 16, vertical: 12),
            child: Center(
              child: Container(
                padding:
                    const EdgeInsets.symmetric(horizontal: 12, vertical: 6),
                decoration: BoxDecoration(
                  color: Colors.white.withValues(alpha: 0.2),
                  borderRadius: BorderRadius.circular(20),
                ),
                child: Text(
                  'Paso ${_currentStep + 1}/4',
                  style: const TextStyle(
                    color: Colors.white,
                    fontWeight: FontWeight.w600,
                    fontSize: 12,
                  ),
                ),
              ),
            ),
          ),
        ],
        bottom: PreferredSize(
          preferredSize: const Size.fromHeight(4),
          child: LinearProgressIndicator(
            value: (_currentStep + 1) / 4,
            backgroundColor: Colors.white.withValues(alpha: 0.25),
            valueColor:
                const AlwaysStoppedAnimation<Color>(Colors.white),
          ),
        ),
      ),
      body: PageView(
        controller: _pageController,
        physics: const NeverScrollableScrollPhysics(), // Solo swipe, no scroll libre
        onPageChanged: (index) {
          setState(() {
            _currentStep = index;
          });
        },
        children: [
          // Step 1: Category
          CategorySelector(
            selectedCategory: _expense.category,
            onCategorySelected: _onCategorySelected,
            onNextPressed: _nextStep,
          ),

          // Step 2: Amount
          AmountInput(
            initialAmount: _expense.amount,
            initialCurrency: _expense.currency,
            initialDescription: _expense.description,
            onAmountChanged: _onAmountChanged,
            onNextPressed: _nextStep,
          ),

          // Step 3: Receipt
          ReceiptCapture(
            onReceiptSelected: _onReceiptSelected,
            onNextPressed: _nextStep,
            isLoading: _isLoading,
          ),

          // Step 4: Confirm
          ConfirmExpense(
            expense: _expense,
            isLoading: _isLoading,
            onConfirm: _onConfirmExpense,
          ),
        ],
      ),
    );
  }
}
