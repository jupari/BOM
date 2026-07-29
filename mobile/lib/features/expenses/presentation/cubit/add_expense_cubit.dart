import 'dart:convert';
import 'package:dio/dio.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import '../../../../core/models/ocr_extraction_model.dart';
import '../../../../core/services/image_preprocessor.dart';
import '../../../categories/presentation/categories_cubit.dart';
import '../../data/expenses_repository.dart';
import 'add_expense_state.dart';

/// Drives the receipt-first add-expense wizard. Owns the branch (scanned vs.
/// manual), the dynamic step list, the OCR call, and submission — replacing
/// the plain setState the wizard used before, which couldn't reasonably model
/// an async extraction with 6+ terminal states on top of a form.
class AddExpenseCubit extends Cubit<AddExpenseState> {
  final ExpensesRepository _repository;
  final CategoriesCubit _categoriesCubit;
  final ImagePreprocessor _imagePreprocessor;
  final String reportId;

  static const List<AddExpenseStep> _scannedSteps = [
    AddExpenseStep.fork,
    AddExpenseStep.review,
    AddExpenseStep.confirm,
  ];

  static const List<AddExpenseStep> _manualSteps = [
    AddExpenseStep.fork,
    AddExpenseStep.category,
    AddExpenseStep.amount,
    AddExpenseStep.confirm,
  ];

  AddExpenseCubit({
    required ExpensesRepository repository,
    required CategoriesCubit categoriesCubit,
    required this.reportId,
    ImagePreprocessor? imagePreprocessor,
  })  : _repository = repository,
        _categoriesCubit = categoriesCubit,
        _imagePreprocessor = imagePreprocessor ?? ImagePreprocessor(),
        super(AddExpenseState.initial(reportId));

  /// Categories are normally loaded lazily by CategorySelector.initState, but
  /// that widget never mounts on the scanned branch — without this call,
  /// category labels/icons silently fall back to raw codes on that path.
  void init() {
    _categoriesCubit.loadCategories();
  }

  // ---------------------------------------------------------------------
  // Fork
  // ---------------------------------------------------------------------

  Future<void> chooseScan({required bool fromCamera}) async {
    emit(state.copyWith(extractionStatus: ExtractionStatus.compressing, clearError: true));

    final captured = fromCamera
        ? await _imagePreprocessor.captureFromCamera()
        : await _imagePreprocessor.captureFromGallery();

    if (captured == null) {
      // User backed out of the camera/gallery picker — stay on the fork.
      emit(state.copyWith(extractionStatus: ExtractionStatus.idle));
      return;
    }

    emit(state.copyWith(
      receipt: captured.file,
      receiptBytes: captured.bytes,
      expense: state.expense.copyWith(localReceiptPath: captured.file.path),
    ));

    if (state.ocrUnavailableForSession) {
      _fallToManualWithPhoto();
      return;
    }

    await _runExtraction(captured);
  }

  void chooseManual() {
    emit(state.copyWith(
      flow: AddExpenseFlow.manual,
      steps: _manualSteps,
      stepIndex: 1,
      extractionStatus: ExtractionStatus.idle,
    ));
  }

  /// Discards the current extraction/photo and returns to the fork so the
  /// user can retake the photo or switch branch. Always available from the
  /// review screen — extraction never leaves the user without a way out.
  void rescan() {
    emit(state.copyWith(
      flow: AddExpenseFlow.undecided,
      steps: const [AddExpenseStep.fork],
      stepIndex: 0,
      extractionStatus: ExtractionStatus.idle,
      clearReceipt: true,
      extraction: null,
      editedFields: const {},
      confirmedFields: const {},
    ));
  }

  Future<void> _runExtraction(CapturedReceipt captured) async {
    emit(state.copyWith(extractionStatus: ExtractionStatus.uploading));

    try {
      final extraction = await _repository.extractFromReceipt(captured.bytes, captured.fileName);
      _applyExtraction(extraction);
    } on DioException catch (e) {
      final offline = e.type == DioExceptionType.connectionError ||
          e.type == DioExceptionType.connectionTimeout;
      emit(state.copyWith(
        extractionStatus: offline ? ExtractionStatus.offline : ExtractionStatus.failed,
      ));
      _fallToManualWithPhoto();
    } catch (_) {
      emit(state.copyWith(extractionStatus: ExtractionStatus.failed));
      _fallToManualWithPhoto();
    }
  }

  void _applyExtraction(OcrExtractionModel extraction) {
    if (!extraction.available) {
      emit(state.copyWith(
        extractionStatus: ExtractionStatus.unavailable,
        ocrUnavailableForSession: true,
      ));
      _fallToManualWithPhoto();
      return;
    }

    final updatedExpense = state.expense.copyWith(
      amount: extraction.amount ?? state.expense.amount,
      category: _validCategoryOrEmpty(extraction.suggestedCategory),
      date: extraction.expenseDate ?? state.expense.date,
      currency: extraction.currency ?? state.expense.currency,
      merchant: extraction.merchant,
      taxAmount: extraction.taxAmount,
    );

    final lowConfidence = extraction.overallConfidence < OcrExtractionModel.lowConfidenceThreshold ||
        extraction.amount == null;

    // Always land on the review screen — even a low-confidence extraction may
    // have gotten the merchant or date right, and the user can fill the rest.
    emit(state.copyWith(
      extractionStatus: lowConfidence ? ExtractionStatus.lowConfidence : ExtractionStatus.success,
      extraction: extraction,
      expense: updatedExpense,
      flow: AddExpenseFlow.scanned,
      steps: _scannedSteps,
      stepIndex: 1,
    ));
  }

  String _validCategoryOrEmpty(String? suggested) {
    if (suggested == null || suggested.isEmpty) return '';
    final categoriesState = _categoriesCubit.state;
    if (categoriesState is CategoriesLoaded &&
        categoriesState.categories.any((c) => c.name == suggested)) {
      return suggested;
    }
    return '';
  }

  void _fallToManualWithPhoto() {
    emit(state.copyWith(
      flow: AddExpenseFlow.manual,
      steps: _manualSteps,
      stepIndex: 1,
    ));
  }

  // ---------------------------------------------------------------------
  // Review step field edits
  // ---------------------------------------------------------------------

  void updateAmount(double amount) {
    emit(state.copyWith(
      expense: state.expense.copyWith(amount: amount),
      editedFields: {...state.editedFields, 'amount'},
    ));
  }

  void updateDate(DateTime date) {
    emit(state.copyWith(
      expense: state.expense.copyWith(date: date),
      editedFields: {...state.editedFields, 'expenseDate'},
    ));
  }

  void updateMerchant(String merchant) {
    emit(state.copyWith(
      expense: state.expense.copyWith(merchant: merchant),
      editedFields: {...state.editedFields, 'merchant'},
    ));
  }

  void updateTaxAmount(double taxAmount) {
    emit(state.copyWith(
      expense: state.expense.copyWith(taxAmount: taxAmount),
      editedFields: {...state.editedFields, 'taxAmount'},
    ));
  }

  void updateCategory(String category) {
    emit(state.copyWith(
      expense: state.expense.copyWith(category: category),
      editedFields: {...state.editedFields, 'suggestedCategory'},
    ));
  }

  void updateDescription(String description) {
    emit(state.copyWith(expense: state.expense.copyWith(description: description)));
  }

  void updateCurrency(String currency) {
    emit(state.copyWith(expense: state.expense.copyWith(currency: currency)));
  }

  /// One-tap acceptance of an amber (0.60-0.85 confidence) field without
  /// editing it — the "good apps make this a one-tap fix" affordance.
  void confirmField(String field) {
    emit(state.copyWith(confirmedFields: {...state.confirmedFields, field}));
  }

  // ---------------------------------------------------------------------
  // Navigation
  // ---------------------------------------------------------------------

  void nextStep() {
    if (state.stepIndex < state.steps.length - 1) {
      emit(state.copyWith(stepIndex: state.stepIndex + 1));
    }
  }

  /// Returns false when already on the first step (the fork) — the caller
  /// should pop the page in that case instead of stepping back further.
  bool previousStep() {
    if (state.stepIndex > 0) {
      emit(state.copyWith(stepIndex: state.stepIndex - 1));
      return true;
    }
    return false;
  }

  // ---------------------------------------------------------------------
  // Submit
  // ---------------------------------------------------------------------

  Future<void> submit() async {
    final existingId = state.createdExpenseId;
    if (existingId != null) {
      // Retry path: the expense already exists, only the receipt failed.
      await _retryUploadOnly(existingId);
      return;
    }

    emit(state.copyWith(isSubmitting: true, clearError: true, receiptUploadFailed: false));

    try {
      final created = await _repository.createExpense(
        state.expense.copyWith(ocrDataJson: _buildOcrDataJson()),
      );

      // The server doesn't echo localReceiptPath back — keep it so the confirm
      // screen's preview doesn't flicker to "no attachment" while the receipt
      // upload below is still in flight.
      emit(state.copyWith(
        createdExpenseId: created.id,
        expense: created.copyWith(localReceiptPath: state.expense.localReceiptPath),
      ));

      final bytes = state.receiptBytes;
      final receiptFile = state.receipt;
      if (bytes != null && receiptFile != null && created.id != null) {
        try {
          await _repository.uploadReceipt(created.id!, bytes, receiptFile.name);
        } catch (_) {
          // The expense is already saved — never re-create it on retry.
          emit(state.copyWith(isSubmitting: false, receiptUploadFailed: true));
          return;
        }
      }

      emit(state.copyWith(isSubmitting: false, submitSucceeded: true));
    } catch (e) {
      emit(state.copyWith(isSubmitting: false, errorMessage: e.toString()));
    }
  }

  Future<void> _retryUploadOnly(String expenseId) async {
    final bytes = state.receiptBytes;
    final receiptFile = state.receipt;
    if (bytes == null || receiptFile == null) {
      emit(state.copyWith(submitSucceeded: true, receiptUploadFailed: false));
      return;
    }

    emit(state.copyWith(isSubmitting: true, clearError: true));
    try {
      await _repository.uploadReceipt(expenseId, bytes, receiptFile.name);
      emit(state.copyWith(isSubmitting: false, submitSucceeded: true, receiptUploadFailed: false));
    } catch (_) {
      emit(state.copyWith(isSubmitting: false, receiptUploadFailed: true));
    }
  }

  String? _buildOcrDataJson() {
    final extraction = state.extraction;
    if (extraction == null) return null;

    final fields = <String, dynamic>{};
    void addField(String name, Object? value) {
      if (value == null) return;
      fields[name] = {'value': value, 'confidence': extraction.confidenceFor(name)};
    }

    addField('amount', extraction.amount);
    addField('merchant', extraction.merchant);
    addField('taxAmount', extraction.taxAmount);
    addField('expenseDate', extraction.expenseDate?.toIso8601String());
    addField('suggestedCategory', extraction.suggestedCategory);

    final payload = <String, dynamic>{
      'provider': extraction.provider,
      'overallConfidence': extraction.overallConfidence,
      'fields': fields,
      'userEdited': state.editedFields.toList(),
      if (extraction.merchantTaxId != null) 'merchantTaxId': extraction.merchantTaxId,
      if (extraction.rawText.isNotEmpty) 'rawText': extraction.rawText,
    };

    return jsonEncode(payload);
  }
}
