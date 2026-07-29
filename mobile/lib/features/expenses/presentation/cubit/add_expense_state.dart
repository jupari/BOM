import 'dart:typed_data';
import 'package:equatable/equatable.dart';
import 'package:image_picker/image_picker.dart';
import '../../../../core/models/expense_model.dart';
import '../../../../core/models/ocr_extraction_model.dart';

/// Which branch the wizard is on. `undecided` is only the very first screen
/// (the fork itself); everything after that is one of the other two.
enum AddExpenseFlow { undecided, scanned, manual }

/// Where the OCR call is, so the UI can show the right feedback without the
/// wizard ever being stuck on a state whose only way out is "retry".
enum ExtractionStatus {
  idle,
  compressing,
  uploading,
  success,
  lowConfidence,
  failed,
  unavailable,
  offline,
}

enum AddExpenseStep { fork, review, category, amount, confirm }

class AddExpenseState extends Equatable {
  final AddExpenseFlow flow;
  final ExtractionStatus extractionStatus;
  final List<AddExpenseStep> steps;
  final int stepIndex;
  final ExpenseModel expense;
  final XFile? receipt;

  /// Compressed once in ImagePreprocessor, reused for both the OCR call and
  /// the receipt upload — the user photographs a receipt exactly once.
  final Uint8List? receiptBytes;

  final OcrExtractionModel? extraction;

  /// Fields the user manually edited after extraction — becomes
  /// OcrDataJson.userEdited server-side, the accuracy telemetry that lets
  /// confidence thresholds get tuned from real data instead of guesses.
  final Set<String> editedFields;

  /// Amber (0.60-0.85 confidence) fields the user explicitly tapped to accept
  /// without editing — the "one-tap fix" from the confidence UX survey.
  final Set<String> confirmedFields;

  final bool isSubmitting;

  /// Set once POST /expenses succeeds. If the follow-up receipt upload then
  /// fails, retrying must call uploadReceipt(createdExpenseId, ...) only —
  /// never createExpense again, or the user ends up with two expenses.
  final String? createdExpenseId;

  final bool ocrUnavailableForSession;
  final String? errorMessage;
  final bool submitSucceeded;
  final bool receiptUploadFailed;

  const AddExpenseState({
    this.flow = AddExpenseFlow.undecided,
    this.extractionStatus = ExtractionStatus.idle,
    this.steps = const [AddExpenseStep.fork],
    this.stepIndex = 0,
    required this.expense,
    this.receipt,
    this.receiptBytes,
    this.extraction,
    this.editedFields = const {},
    this.confirmedFields = const {},
    this.isSubmitting = false,
    this.createdExpenseId,
    this.ocrUnavailableForSession = false,
    this.errorMessage,
    this.submitSucceeded = false,
    this.receiptUploadFailed = false,
  });

  factory AddExpenseState.initial(String reportId) => AddExpenseState(
        expense: ExpenseModel.empty().copyWith(reportId: reportId),
      );

  AddExpenseStep get currentStep => steps[stepIndex.clamp(0, steps.length - 1)];

  bool get isOnFork => steps.length == 1;

  /// Amber fields (0.60-0.85) the user hasn't yet edited or explicitly confirmed.
  Set<String> get pendingAmberFields {
    final extraction = this.extraction;
    if (extraction == null) return const {};
    return extraction.fieldConfidence.entries
        .where((e) =>
            e.value >= OcrExtractionModel.lowConfidenceThreshold &&
            e.value < OcrExtractionModel.highConfidenceThreshold)
        .map((e) => e.key)
        .where((field) => !editedFields.contains(field) && !confirmedFields.contains(field))
        .toSet();
  }

  /// Computed purely from local field validity, independent of extractionStatus —
  /// a weird extraction state must never be able to trap a user who already has
  /// valid data on screen.
  bool get canContinueFromReview {
    if (expense.amount <= 0) return false;
    if (expense.category.isEmpty) return false;
    if (expense.date.isAfter(DateTime.now())) return false;
    if (pendingAmberFields.isNotEmpty) return false;
    return true;
  }

  AddExpenseState copyWith({
    AddExpenseFlow? flow,
    ExtractionStatus? extractionStatus,
    List<AddExpenseStep>? steps,
    int? stepIndex,
    ExpenseModel? expense,
    XFile? receipt,
    bool clearReceipt = false,
    Uint8List? receiptBytes,
    OcrExtractionModel? extraction,
    Set<String>? editedFields,
    Set<String>? confirmedFields,
    bool? isSubmitting,
    String? createdExpenseId,
    bool? ocrUnavailableForSession,
    String? errorMessage,
    bool clearError = false,
    bool? submitSucceeded,
    bool? receiptUploadFailed,
  }) {
    return AddExpenseState(
      flow: flow ?? this.flow,
      extractionStatus: extractionStatus ?? this.extractionStatus,
      steps: steps ?? this.steps,
      stepIndex: stepIndex ?? this.stepIndex,
      expense: expense ?? this.expense,
      receipt: clearReceipt ? null : (receipt ?? this.receipt),
      receiptBytes: clearReceipt ? null : (receiptBytes ?? this.receiptBytes),
      extraction: extraction ?? this.extraction,
      editedFields: editedFields ?? this.editedFields,
      confirmedFields: confirmedFields ?? this.confirmedFields,
      isSubmitting: isSubmitting ?? this.isSubmitting,
      createdExpenseId: createdExpenseId ?? this.createdExpenseId,
      ocrUnavailableForSession: ocrUnavailableForSession ?? this.ocrUnavailableForSession,
      errorMessage: clearError ? null : (errorMessage ?? this.errorMessage),
      submitSucceeded: submitSucceeded ?? this.submitSucceeded,
      receiptUploadFailed: receiptUploadFailed ?? this.receiptUploadFailed,
    );
  }

  @override
  List<Object?> get props => [
        flow,
        extractionStatus,
        steps,
        stepIndex,
        expense,
        receipt,
        receiptBytes,
        extraction,
        editedFields,
        confirmedFields,
        isSubmitting,
        createdExpenseId,
        ocrUnavailableForSession,
        errorMessage,
        submitSucceeded,
        receiptUploadFailed,
      ];
}
