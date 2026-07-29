import 'package:flutter/material.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:go_router/go_router.dart';
import '../../data/expenses_repository.dart';
import '../../../../features/categories/presentation/categories_cubit.dart';
import '../cubit/add_expense_cubit.dart';
import '../cubit/add_expense_state.dart';
import '../widgets/amount_input.dart';
import '../widgets/category_selector.dart';
import '../widgets/confirm_expense.dart';
import '../widgets/extraction_review_step.dart';
import '../widgets/receipt_source_step.dart';

class AddExpensePage extends StatelessWidget {
  final String? reportId;

  const AddExpensePage({super.key, this.reportId});

  @override
  Widget build(BuildContext context) {
    final id = reportId;

    // El reportId debe llegar desde la pantalla de inicio: el empleado
    // selecciona previamente uno de sus reportes asignados (estado Draft).
    if (id == null || id.isEmpty) {
      WidgetsBinding.instance.addPostFrameCallback((_) {
        if (!context.mounted) return;
        ScaffoldMessenger.of(context).showSnackBar(
          const SnackBar(
            content: Text('Debes seleccionar un reporte asignado antes de registrar un gasto.'),
            backgroundColor: Colors.red,
            duration: Duration(seconds: 3),
          ),
        );
        context.pop();
      });
      return const Scaffold(body: Center(child: CircularProgressIndicator()));
    }

    return BlocProvider<AddExpenseCubit>(
      create: (ctx) => AddExpenseCubit(
        repository: ctx.read<ExpensesRepository>(),
        categoriesCubit: ctx.read<CategoriesCubit>(),
        reportId: id,
      )..init(),
      child: const _AddExpenseView(),
    );
  }
}

class _AddExpenseView extends StatefulWidget {
  const _AddExpenseView();

  @override
  State<_AddExpenseView> createState() => _AddExpenseViewState();
}

class _AddExpenseViewState extends State<_AddExpenseView> {
  late final PageController _pageController;

  @override
  void initState() {
    super.initState();
    _pageController = PageController();
  }

  @override
  void dispose() {
    _pageController.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    final cubit = context.read<AddExpenseCubit>();

    return MultiBlocListener(
      listeners: [
        // Steps must land in state before the PageView animates to them.
        // emit() notifies listeners in the same microtask flush that schedules
        // the BlocBuilder's rebuild, but that rebuild (the one that gives
        // PageView its new `children` when the step count changes) only
        // actually runs on the *next* frame — animating synchronously here
        // would target a page index the currently-built PageView doesn't have
        // yet. Deferring to a post-frame callback waits for that rebuild.
        BlocListener<AddExpenseCubit, AddExpenseState>(
          listenWhen: (prev, curr) => prev.stepIndex != curr.stepIndex,
          listener: (context, state) {
            WidgetsBinding.instance.addPostFrameCallback((_) {
              if (_pageController.hasClients) {
                _pageController.animateToPage(
                  state.stepIndex,
                  duration: const Duration(milliseconds: 300),
                  curve: Curves.easeInOut,
                );
              }
            });
          },
        ),
        BlocListener<AddExpenseCubit, AddExpenseState>(
          listenWhen: (prev, curr) => prev.extractionStatus != curr.extractionStatus,
          listener: (context, state) {
            final message = switch (state.extractionStatus) {
              ExtractionStatus.unavailable =>
                'El escaneo automático no está disponible; ingresa los datos manualmente.',
              ExtractionStatus.offline => 'Sin conexión: ingresa los datos manualmente.',
              ExtractionStatus.failed => 'No se pudo leer el comprobante; ingresa los datos manualmente.',
              _ => null,
            };
            if (message != null) {
              ScaffoldMessenger.of(context).showSnackBar(
                SnackBar(content: Text(message), duration: const Duration(seconds: 4)),
              );
            }
          },
        ),
        BlocListener<AddExpenseCubit, AddExpenseState>(
          listenWhen: (prev, curr) => !prev.submitSucceeded && curr.submitSucceeded,
          listener: (context, state) async {
            if (state.expense.policyViolation == true) {
              await showDialog<void>(
                context: context,
                barrierDismissible: false,
                builder: (ctx) => AlertDialog(
                  icon: const Icon(Icons.warning_amber_rounded, color: Colors.orange, size: 48),
                  title: const Text('Advertencia de política'),
                  content: Text(
                    state.expense.violationMessage ??
                        'Este gasto supera los límites establecidos por la política de la empresa.',
                  ),
                  actions: [
                    TextButton(onPressed: () => Navigator.of(ctx).pop(), child: const Text('Entendido')),
                  ],
                ),
              );
            }
            if (context.mounted) context.pop();
          },
        ),
      ],
      child: BlocBuilder<AddExpenseCubit, AddExpenseState>(
        builder: (context, state) {
          return Scaffold(
            appBar: AppBar(
              title: _AppBarTitle(state: state),
              elevation: 0,
              automaticallyImplyLeading: false,
              leading: IconButton(
                icon: const Icon(Icons.arrow_back),
                tooltip: 'Atrás',
                onPressed: state.isSubmitting
                    ? null
                    : () {
                        final moved = cubit.previousStep();
                        if (!moved) context.pop();
                      },
              ),
              actions: [
                if (!state.isOnFork)
                  Padding(
                    padding: const EdgeInsets.symmetric(horizontal: 16, vertical: 12),
                    child: Center(
                      child: Container(
                        padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 6),
                        decoration: BoxDecoration(
                          color: Colors.white.withValues(alpha: 0.2),
                          borderRadius: BorderRadius.circular(20),
                        ),
                        child: Text(
                          'Paso ${state.stepIndex + 1}/${state.steps.length}',
                          style: const TextStyle(color: Colors.white, fontWeight: FontWeight.w600, fontSize: 12),
                        ),
                      ),
                    ),
                  ),
              ],
              bottom: state.isOnFork
                  ? null
                  : PreferredSize(
                      preferredSize: const Size.fromHeight(4),
                      child: LinearProgressIndicator(
                        value: (state.stepIndex + 1) / state.steps.length,
                        backgroundColor: Colors.white.withValues(alpha: 0.25),
                        valueColor: const AlwaysStoppedAnimation<Color>(Colors.white),
                      ),
                    ),
            ),
            body: PageView(
              controller: _pageController,
              physics: const NeverScrollableScrollPhysics(), // Solo swipe programático, no scroll libre
              children: state.steps.map((step) => _buildStep(cubit, state, step)).toList(),
            ),
          );
        },
      ),
    );
  }

  Widget _buildStep(AddExpenseCubit cubit, AddExpenseState state, AddExpenseStep step) {
    switch (step) {
      case AddExpenseStep.fork:
        final busy = state.extractionStatus == ExtractionStatus.compressing ||
            state.extractionStatus == ExtractionStatus.uploading;
        return ReceiptSourceStep(
          isBusy: busy,
          busyMessage: state.extractionStatus == ExtractionStatus.compressing
              ? 'Preparando foto...'
              : (state.extractionStatus == ExtractionStatus.uploading ? 'Leyendo comprobante...' : null),
          infoMessage: state.ocrUnavailableForSession
              ? 'El escaneo automático no está disponible en este momento.'
              : null,
          onScanCamera: () => cubit.chooseScan(fromCamera: true),
          onScanGallery: () => cubit.chooseScan(fromCamera: false),
          onManual: cubit.chooseManual,
        );

      case AddExpenseStep.review:
        return const ExtractionReviewStep();

      case AddExpenseStep.category:
        return CategorySelector(
          selectedCategory: state.expense.category,
          onCategorySelected: cubit.updateCategory,
          onNextPressed: cubit.nextStep,
        );

      case AddExpenseStep.amount:
        return AmountInput(
          initialAmount: state.expense.amount,
          initialCurrency: state.expense.currency,
          initialDescription: state.expense.description,
          onAmountChanged: (amount, currency, description) {
            cubit.updateAmount(amount);
            cubit.updateCurrency(currency);
            cubit.updateDescription(description);
          },
          onNextPressed: cubit.nextStep,
        );

      case AddExpenseStep.confirm:
        return ConfirmExpense(
          expense: state.expense,
          localReceiptPath: state.expense.localReceiptPath,
          isLoading: state.isSubmitting,
          submitted: state.submitSucceeded,
          receiptUploadFailed: state.receiptUploadFailed,
          onConfirm: cubit.submit,
          onRetryUpload: cubit.submit,
        );
    }
  }
}

class _AppBarTitle extends StatelessWidget {
  final AddExpenseState state;

  const _AppBarTitle({required this.state});

  @override
  Widget build(BuildContext context) {
    if (state.isOnFork || state.expense.category.isEmpty) {
      return const Text('Nuevo Gasto');
    }

    final cubit = context.read<CategoriesCubit>();
    final categoriesState = cubit.state;
    final rawLabel = cubit.getLabel(state.expense.category);
    final label = rawLabel.isEmpty ? rawLabel : '${rawLabel[0].toUpperCase()}${rawLabel.substring(1).toLowerCase()}';
    final icon = categoriesState is CategoriesLoaded
        ? categoriesState.categories
            .firstWhere((c) => c.name == state.expense.category, orElse: () => categoriesState.categories.first)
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
            Text(label, style: const TextStyle(fontSize: 12, color: Colors.white70, fontWeight: FontWeight.normal)),
          ],
        ),
      ],
    );
  }
}
