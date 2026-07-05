import 'dart:convert';
import 'package:flutter/material.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:image_picker/image_picker.dart';
import 'package:signature/signature.dart';
import '../surveys_cubit.dart';
import '../../../../core/models/survey_model.dart';

bool _isValidEmail(String value) {
  return RegExp(r'^[\w\.\-\+]+@[\w\-]+\.[\w\-\.]+$').hasMatch(value);
}

bool _isBlankAnswer(String? value) {
  return value == null || value.isEmpty || value == '[]';
}

List<String> _parseUrls(String? value) {
  if (value == null || value.isEmpty) return [];
  try {
    final decoded = jsonDecode(value);
    if (decoded is List) return decoded.cast<String>();
  } catch (_) {
    // Not a JSON array — treat the raw value as a single URL.
  }
  return [value];
}

typedef MediaUploader = Future<String?> Function(
    List<int> bytes, String fileName, String contentType);

class SurveyDetailPage extends StatefulWidget {
  final String surveyId;
  final String? customerId;
  final String? visitId;

  const SurveyDetailPage({
    super.key,
    required this.surveyId,
    this.customerId,
    this.visitId,
  });

  @override
  State<SurveyDetailPage> createState() => _SurveyDetailPageState();
}

class _SurveyDetailPageState extends State<SurveyDetailPage> {
  late SurveysCubit _cubit;
  SurveyModel? _lastSurvey;
  Map<String, String?>? _lastAnswers;

  @override
  void didChangeDependencies() {
    super.didChangeDependencies();
    _cubit = context.read<SurveysCubit>();
  }

  @override
  void initState() {
    super.initState();
    WidgetsBinding.instance
        .addPostFrameCallback((_) => _cubit.loadSurvey(widget.surveyId));
  }

  Future<void> _submit(SurveyDetailLoaded state, BuildContext ctx) async {
    final unanswered = state.survey.questions
        .where((q) => q.isRequired && _isBlankAnswer(state.answers[q.id]))
        .map((q) => q.text)
        .toList();

    if (unanswered.isNotEmpty) {
      ScaffoldMessenger.of(ctx).showSnackBar(SnackBar(
        content: Text('Responde las preguntas requeridas: ${unanswered.first}'),
        backgroundColor: Colors.red,
      ));
      return;
    }

    final invalidEmail = state.survey.questions.where((q) =>
        q.type == 'Email' &&
        !_isBlankAnswer(state.answers[q.id]) &&
        !_isValidEmail(state.answers[q.id]!));

    if (invalidEmail.isNotEmpty) {
      ScaffoldMessenger.of(ctx).showSnackBar(SnackBar(
        content: Text('Formato de correo inválido: ${invalidEmail.first.text}'),
        backgroundColor: Colors.red,
      ));
      return;
    }

    _lastSurvey = state.survey;
    _lastAnswers = state.answers;

    await _cubit.submitSurvey(
      surveyId: widget.surveyId,
      customerId: widget.customerId,
      visitId: widget.visitId,
      answers: state.answers,
    );
  }

  String? _findFirstEmailAnswer() {
    final survey = _lastSurvey;
    final answers = _lastAnswers;
    if (survey == null || answers == null) return null;
    for (final q in survey.questions) {
      if (q.type == 'Email' && !_isBlankAnswer(answers[q.id])) {
        return answers[q.id];
      }
    }
    return null;
  }

  Future<void> _showPostSubmitDialog(BuildContext ctx, String responseId) async {
    final controller = TextEditingController(text: _findFirstEmailAnswer() ?? '');
    var sending = false;

    await showDialog(
      context: ctx,
      barrierDismissible: false,
      builder: (dialogCtx) => StatefulBuilder(
        builder: (dialogCtx, setDialogState) => AlertDialog(
          title: const Text('Encuesta enviada'),
          content: Column(
            mainAxisSize: MainAxisSize.min,
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              const Text('¿Deseas recibir el PDF de esta encuesta por correo?'),
              const SizedBox(height: 12),
              TextField(
                controller: controller,
                keyboardType: TextInputType.emailAddress,
                decoration: const InputDecoration(
                  labelText: 'Correo destino',
                  border: OutlineInputBorder(),
                ),
              ),
            ],
          ),
          actions: [
            TextButton(
              onPressed: sending
                  ? null
                  : () {
                      Navigator.of(dialogCtx).pop();
                      if (mounted) Navigator.of(ctx).pop();
                    },
              child: const Text('Cerrar'),
            ),
            ElevatedButton(
              onPressed: sending
                  ? null
                  : () async {
                      final email = controller.text.trim();
                      if (email.isEmpty || !_isValidEmail(email)) {
                        ScaffoldMessenger.of(dialogCtx).showSnackBar(const SnackBar(
                          content: Text('Ingresa un correo válido'),
                          backgroundColor: Colors.red,
                        ));
                        return;
                      }
                      setDialogState(() => sending = true);
                      final sent = await _cubit.emailResponse(
                        responseId: responseId,
                        toEmail: email,
                      );
                      setDialogState(() => sending = false);
                      if (!dialogCtx.mounted) return;
                      ScaffoldMessenger.of(dialogCtx).showSnackBar(SnackBar(
                        content: Text(sent ? 'Correo enviado' : 'No se pudo enviar el correo'),
                        backgroundColor: sent ? Colors.green : Colors.red,
                      ));
                      if (sent) {
                        Navigator.of(dialogCtx).pop();
                        if (mounted) Navigator.of(ctx).pop();
                      }
                    },
              child: sending
                  ? const SizedBox(
                      width: 16,
                      height: 16,
                      child: CircularProgressIndicator(
                        strokeWidth: 2,
                        valueColor: AlwaysStoppedAnimation<Color>(Colors.white),
                      ),
                    )
                  : const Text('Enviar por email'),
            ),
          ],
        ),
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    return BlocConsumer<SurveysCubit, SurveysState>(
      listener: (ctx, state) {
        if (state is SurveySubmitted) {
          _showPostSubmitDialog(ctx, state.responseId);
        }
        if (state is SurveysError) {
          ScaffoldMessenger.of(ctx).showSnackBar(SnackBar(
            content: Text(state.message),
            backgroundColor: Colors.red,
          ));
        }
      },
      builder: (ctx, state) {
        if (state is SurveyDetailLoading || state is SurveysInitial) {
          return Scaffold(
            appBar: AppBar(title: const Text('Encuesta')),
            body: const Center(child: CircularProgressIndicator()),
          );
        }
        if (state is SurveySubmitting) {
          return Scaffold(
            appBar: AppBar(title: const Text('Enviando...')),
            body: const Center(child: CircularProgressIndicator()),
          );
        }
        if (state is! SurveyDetailLoaded) {
          return Scaffold(
            appBar: AppBar(),
            body: const Center(child: Text('Error cargando encuesta')),
          );
        }
        return Scaffold(
          appBar: AppBar(title: Text(state.survey.title)),
          body: ListView(
            padding: const EdgeInsets.all(16),
            children: [
              if (state.survey.description != null) ...[
                Text(state.survey.description!,
                    style: Theme.of(ctx).textTheme.bodyMedium),
                const SizedBox(height: 16),
              ],
              ...state.survey.questions.map((q) => _QuestionCard(
                    question: q,
                    answer: state.answers[q.id],
                    onChanged: (v) => _cubit.setAnswer(q.id, v),
                    onUploadMedia: (bytes, fileName, contentType) => _cubit.uploadMedia(
                      surveyId: widget.surveyId,
                      fileBytes: bytes,
                      fileName: fileName,
                      contentType: contentType,
                    ),
                  )),
              const SizedBox(height: 24),
              ElevatedButton.icon(
                onPressed: () => _submit(state, ctx),
                icon: const Icon(Icons.send),
                label: const Text('Enviar encuesta'),
                style: ElevatedButton.styleFrom(
                    minimumSize: const Size.fromHeight(48)),
              ),
            ],
          ),
        );
      },
    );
  }
}

class _QuestionCard extends StatelessWidget {
  final SurveyQuestionModel question;
  final String? answer;
  final ValueChanged<String?> onChanged;
  final MediaUploader onUploadMedia;

  const _QuestionCard({
    required this.question,
    required this.answer,
    required this.onChanged,
    required this.onUploadMedia,
  });

  @override
  Widget build(BuildContext context) {
    return Card(
      margin: const EdgeInsets.only(bottom: 16),
      child: Padding(
        padding: const EdgeInsets.all(16),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Row(
              children: [
                Expanded(
                  child: Text(
                    question.text,
                    style: Theme.of(context)
                        .textTheme
                        .bodyLarge
                        ?.copyWith(fontWeight: FontWeight.w600),
                  ),
                ),
                if (question.isRequired)
                  const Text(' *',
                      style: TextStyle(color: Colors.red, fontSize: 16)),
              ],
            ),
            const SizedBox(height: 12),
            _buildInput(context),
          ],
        ),
      ),
    );
  }

  Widget _buildInput(BuildContext context) {
    switch (question.type) {
      case 'Text':
        return TextFormField(
          initialValue: answer,
          decoration: const InputDecoration(
            hintText: 'Escribe tu respuesta...',
            border: OutlineInputBorder(),
          ),
          maxLines: 3,
          onChanged: onChanged,
        );

      case 'Email':
        return _EmailField(answer: answer, onChanged: onChanged);

      case 'YesNo':
        return Row(
          children: [
            _RadioOption(label: 'Sí', value: 'Sí', groupValue: answer, onChanged: onChanged),
            const SizedBox(width: 16),
            _RadioOption(label: 'No', value: 'No', groupValue: answer, onChanged: onChanged),
          ],
        );

      case 'SingleChoice':
        final opts = question.options ?? [];
        return Column(
          children: opts
              .map((o) => _RadioOption(
                  label: o, value: o, groupValue: answer, onChanged: onChanged))
              .toList(),
        );

      case 'MultipleChoice':
        final opts = question.options ?? [];
        final selected = answer?.split('|') ?? [];
        return Column(
          children: opts.map((o) {
            final checked = selected.contains(o);
            return CheckboxListTile(
              title: Text(o),
              value: checked,
              contentPadding: EdgeInsets.zero,
              onChanged: (v) {
                final list = List<String>.from(selected);
                if (v == true) {
                  list.add(o);
                } else {
                  list.remove(o);
                }
                onChanged(list.isEmpty ? null : list.join('|'));
              },
            );
          }).toList(),
        );

      case 'Scale':
        final min = question.scaleMin ?? 1;
        final max = question.scaleMax ?? 5;
        final current = double.tryParse(answer ?? '') ?? min.toDouble();
        return Column(
          children: [
            Slider(
              value: current,
              min: min.toDouble(),
              max: max.toDouble(),
              divisions: max - min,
              label: current.toInt().toString(),
              onChanged: (v) => onChanged(v.toInt().toString()),
            ),
            Row(
              mainAxisAlignment: MainAxisAlignment.spaceBetween,
              children: [Text('$min'), Text(current.toInt().toString(), style: const TextStyle(fontWeight: FontWeight.bold)), Text('$max')],
            ),
          ],
        );

      case 'PhotoCapture':
        return _PhotoCaptureField(answer: answer, onChanged: onChanged, onUpload: onUploadMedia);

      case 'VideoCapture':
        return _VideoCaptureField(answer: answer, onChanged: onChanged, onUpload: onUploadMedia);

      case 'Signature':
        return _SignatureField(answer: answer, onChanged: onChanged, onUpload: onUploadMedia);

      default:
        return Text('Tipo de pregunta desconocido: ${question.type}');
    }
  }
}

class _RadioOption extends StatelessWidget {
  final String label;
  final String value;
  final String? groupValue;
  final ValueChanged<String?> onChanged;

  const _RadioOption({
    required this.label,
    required this.value,
    required this.groupValue,
    required this.onChanged,
  });

  @override
  Widget build(BuildContext context) {
    return Row(
      mainAxisSize: MainAxisSize.min,
      children: [
        Radio<String>(
          value: value,
          groupValue: groupValue,
          onChanged: onChanged,
        ),
        Text(label),
      ],
    );
  }
}

class _EmailField extends StatelessWidget {
  final String? answer;
  final ValueChanged<String?> onChanged;

  const _EmailField({required this.answer, required this.onChanged});

  @override
  Widget build(BuildContext context) {
    final isValid = answer == null || answer!.isEmpty || _isValidEmail(answer!);
    return TextFormField(
      initialValue: answer,
      keyboardType: TextInputType.emailAddress,
      decoration: InputDecoration(
        hintText: 'correo@ejemplo.com',
        border: const OutlineInputBorder(),
        errorText: isValid ? null : 'Formato de correo inválido',
      ),
      onChanged: onChanged,
    );
  }
}

class _PhotoCaptureField extends StatefulWidget {
  final String? answer;
  final ValueChanged<String?> onChanged;
  final MediaUploader onUpload;

  const _PhotoCaptureField({
    required this.answer,
    required this.onChanged,
    required this.onUpload,
  });

  @override
  State<_PhotoCaptureField> createState() => _PhotoCaptureFieldState();
}

class _PhotoCaptureFieldState extends State<_PhotoCaptureField> {
  bool _uploading = false;

  List<String> get _urls => _parseUrls(widget.answer);

  Future<void> _pick(ImageSource source) async {
    final file = await ImagePicker().pickImage(source: source, imageQuality: 75);
    if (file == null) return;
    setState(() => _uploading = true);
    try {
      final bytes = await file.readAsBytes();
      final url = await widget.onUpload(bytes, file.name, 'image/jpeg');
      if (url != null) {
        widget.onChanged(jsonEncode([..._urls, url]));
      } else if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(const SnackBar(
          content: Text('Error al subir la imagen'),
          backgroundColor: Colors.red,
        ));
      }
    } finally {
      if (mounted) setState(() => _uploading = false);
    }
  }

  void _remove(String url) {
    widget.onChanged(jsonEncode(_urls.where((u) => u != url).toList()));
  }

  @override
  Widget build(BuildContext context) {
    return Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        if (_urls.isNotEmpty)
          Wrap(
            spacing: 8,
            runSpacing: 8,
            children: _urls
                .map((url) => Stack(
                      clipBehavior: Clip.none,
                      children: [
                        ClipRRect(
                          borderRadius: BorderRadius.circular(8),
                          child: Image.network(
                            url,
                            width: 90,
                            height: 90,
                            fit: BoxFit.cover,
                            errorBuilder: (_, __, ___) => Container(
                              width: 90,
                              height: 90,
                              color: Colors.grey[300],
                              child: const Icon(Icons.broken_image),
                            ),
                          ),
                        ),
                        Positioned(
                          right: -8,
                          top: -8,
                          child: IconButton(
                            icon: const Icon(Icons.cancel, color: Colors.red, size: 20),
                            onPressed: () => _remove(url),
                          ),
                        ),
                      ],
                    ))
                .toList(),
          ),
        const SizedBox(height: 8),
        Row(
          children: [
            OutlinedButton.icon(
              onPressed: _uploading ? null : () => _pick(ImageSource.camera),
              icon: const Icon(Icons.photo_camera),
              label: const Text('Cámara'),
            ),
            const SizedBox(width: 8),
            OutlinedButton.icon(
              onPressed: _uploading ? null : () => _pick(ImageSource.gallery),
              icon: const Icon(Icons.photo_library),
              label: const Text('Galería'),
            ),
            if (_uploading) ...[
              const SizedBox(width: 12),
              const SizedBox(
                width: 16,
                height: 16,
                child: CircularProgressIndicator(strokeWidth: 2),
              ),
            ],
          ],
        ),
      ],
    );
  }
}

class _VideoCaptureField extends StatefulWidget {
  final String? answer;
  final ValueChanged<String?> onChanged;
  final MediaUploader onUpload;

  const _VideoCaptureField({
    required this.answer,
    required this.onChanged,
    required this.onUpload,
  });

  @override
  State<_VideoCaptureField> createState() => _VideoCaptureFieldState();
}

class _VideoCaptureFieldState extends State<_VideoCaptureField> {
  bool _uploading = false;

  String? get _url {
    final urls = _parseUrls(widget.answer);
    return urls.isEmpty ? null : urls.first;
  }

  Future<void> _pick(ImageSource source) async {
    final file = await ImagePicker().pickVideo(
      source: source,
      maxDuration: const Duration(minutes: 3),
    );
    if (file == null) return;
    setState(() => _uploading = true);
    try {
      final bytes = await file.readAsBytes();
      final url = await widget.onUpload(bytes, file.name, 'video/mp4');
      if (url != null) {
        widget.onChanged(jsonEncode([url]));
      } else if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(const SnackBar(
          content: Text('Error al subir el video'),
          backgroundColor: Colors.red,
        ));
      }
    } finally {
      if (mounted) setState(() => _uploading = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    return Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        if (_url != null) ...[
          Chip(
            avatar: const Icon(Icons.videocam, size: 18),
            label: const Text('Video adjunto'),
            onDeleted: () => widget.onChanged(null),
          ),
          const SizedBox(height: 8),
        ],
        Row(
          children: [
            OutlinedButton.icon(
              onPressed: _uploading ? null : () => _pick(ImageSource.camera),
              icon: const Icon(Icons.videocam),
              label: const Text('Grabar'),
            ),
            const SizedBox(width: 8),
            OutlinedButton.icon(
              onPressed: _uploading ? null : () => _pick(ImageSource.gallery),
              icon: const Icon(Icons.video_library),
              label: const Text('Galería'),
            ),
            if (_uploading) ...[
              const SizedBox(width: 12),
              const SizedBox(
                width: 16,
                height: 16,
                child: CircularProgressIndicator(strokeWidth: 2),
              ),
            ],
          ],
        ),
      ],
    );
  }
}

class _SignatureField extends StatefulWidget {
  final String? answer;
  final ValueChanged<String?> onChanged;
  final MediaUploader onUpload;

  const _SignatureField({
    required this.answer,
    required this.onChanged,
    required this.onUpload,
  });

  @override
  State<_SignatureField> createState() => _SignatureFieldState();
}

class _SignatureFieldState extends State<_SignatureField> {
  late final SignatureController _controller;
  bool _uploading = false;

  @override
  void initState() {
    super.initState();
    _controller = SignatureController(
      penStrokeWidth: 2,
      penColor: Colors.black,
      exportBackgroundColor: Colors.white,
    );
  }

  @override
  void dispose() {
    _controller.dispose();
    super.dispose();
  }

  String? get _savedUrl {
    final urls = _parseUrls(widget.answer);
    return urls.isEmpty ? null : urls.first;
  }

  Future<void> _save() async {
    if (_controller.isEmpty) return;
    setState(() => _uploading = true);
    try {
      final bytes = await _controller.toPngBytes();
      if (bytes == null) return;
      final url = await widget.onUpload(bytes, 'signature.png', 'image/png');
      if (url != null) {
        widget.onChanged(jsonEncode([url]));
      } else if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(const SnackBar(
          content: Text('Error al subir la firma'),
          backgroundColor: Colors.red,
        ));
      }
    } finally {
      if (mounted) setState(() => _uploading = false);
    }
  }

  void _clear() {
    _controller.clear();
    widget.onChanged(null);
  }

  @override
  Widget build(BuildContext context) {
    final savedUrl = _savedUrl;
    if (savedUrl != null) {
      return Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          ClipRRect(
            borderRadius: BorderRadius.circular(8),
            child: Image.network(
              savedUrl,
              height: 120,
              fit: BoxFit.contain,
              errorBuilder: (_, __, ___) => Container(
                height: 120,
                color: Colors.grey[200],
                child: const Icon(Icons.check_circle, color: Colors.green),
              ),
            ),
          ),
          TextButton.icon(
            onPressed: _clear,
            icon: const Icon(Icons.refresh),
            label: const Text('Firmar de nuevo'),
          ),
        ],
      );
    }
    return Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        Container(
          decoration: BoxDecoration(
            border: Border.all(color: Colors.grey[400]!),
            borderRadius: BorderRadius.circular(8),
          ),
          height: 160,
          child: Signature(controller: _controller, backgroundColor: Colors.white),
        ),
        const SizedBox(height: 8),
        Row(
          children: [
            OutlinedButton.icon(
              onPressed: () => _controller.clear(),
              icon: const Icon(Icons.clear),
              label: const Text('Borrar'),
            ),
            const SizedBox(width: 8),
            ElevatedButton.icon(
              onPressed: _uploading ? null : _save,
              icon: const Icon(Icons.check),
              label: const Text('Guardar firma'),
            ),
            if (_uploading) ...[
              const SizedBox(width: 12),
              const SizedBox(
                width: 16,
                height: 16,
                child: CircularProgressIndicator(strokeWidth: 2),
              ),
            ],
          ],
        ),
      ],
    );
  }
}
