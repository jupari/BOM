import 'dart:typed_data';
import 'package:image_picker/image_picker.dart';

/// Centralizes receipt photo capture + compression so the parameters are
/// tunable/testable in one place, and so the same bytes can be reused for both
/// the OCR call and the receipt upload — the user photographs once.
///
/// Uses image_picker's native resize/re-encode (off the UI thread) instead of
/// the `image` package: decoding a 12MP JPEG in pure Dart would jank the UI.
class ImagePreprocessor {
  final ImagePicker _picker;

  ImagePreprocessor({ImagePicker? picker}) : _picker = picker ?? ImagePicker();

  static const double maxWidth = 1600;
  static const int quality = 70;

  Future<CapturedReceipt?> captureFromCamera() => _pick(ImageSource.camera);

  Future<CapturedReceipt?> captureFromGallery() => _pick(ImageSource.gallery);

  Future<CapturedReceipt?> _pick(ImageSource source) async {
    final file = await _picker.pickImage(
      source: source,
      maxWidth: maxWidth,
      imageQuality: quality,
    );
    if (file == null) return null;

    final bytes = await file.readAsBytes();
    return CapturedReceipt(file: file, bytes: bytes);
  }
}

class CapturedReceipt {
  final XFile file;
  final Uint8List bytes;

  const CapturedReceipt({required this.file, required this.bytes});

  String get fileName => file.name;

  String get mimeType {
    final lower = file.name.toLowerCase();
    if (lower.endsWith('.png')) return 'image/png';
    if (lower.endsWith('.webp')) return 'image/webp';
    if (lower.endsWith('.gif')) return 'image/gif';
    return 'image/jpeg';
  }
}
