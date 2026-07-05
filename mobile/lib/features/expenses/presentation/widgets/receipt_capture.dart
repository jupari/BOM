import 'dart:io';
import 'package:flutter/foundation.dart' show kIsWeb;
import 'package:flutter/material.dart';
import 'package:image_picker/image_picker.dart';

class ReceiptCapture extends StatefulWidget {
  final Function(XFile?) onReceiptSelected;
  final bool isLoading;
  final VoidCallback onNextPressed;

  const ReceiptCapture({
    Key? key,
    required this.onReceiptSelected,
    required this.onNextPressed,
    this.isLoading = false,
  }) : super(key: key);

  @override
  State<ReceiptCapture> createState() => _ReceiptCaptureState();
}

class _ReceiptCaptureState extends State<ReceiptCapture> {
  final _imagePicker = ImagePicker();
  XFile? _selectedImage;
  bool _skipReceipt = false;

  Future<void> _takePhoto() async {
    try {
      final photo = await _imagePicker.pickImage(
        source: ImageSource.camera,
        imageQuality: 75,
      );
      if (photo != null) {
        setState(() {
          _selectedImage = photo;
          _skipReceipt = false;
        });
        widget.onReceiptSelected(photo);
      }
    } catch (e) {
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(
          content: Text('Error al capturar foto: $e'),
          backgroundColor: Theme.of(context).colorScheme.error,
        ),
      );
    }
  }

  Future<void> _pickFromGallery() async {
    try {
      final image = await _imagePicker.pickImage(
        source: ImageSource.gallery,
        imageQuality: 75,
      );
      if (image != null) {
        setState(() {
          _selectedImage = image;
          _skipReceipt = false;
        });
        widget.onReceiptSelected(image);
      }
    } catch (e) {
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(
          content: Text('Error al seleccionar imagen: $e'),
          backgroundColor: Theme.of(context).colorScheme.error,
        ),
      );
    }
  }

  void _skipReceiptAction() {
    setState(() {
      _skipReceipt = true;
      _selectedImage = null;
    });
    widget.onReceiptSelected(null);
  }

  @override
  Widget build(BuildContext context) {
    return SingleChildScrollView(
      child: Padding(
        padding: const EdgeInsets.all(24),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Text(
              'Comprobante de gasto',
              style: Theme.of(context).textTheme.headlineSmall?.copyWith(
                    fontWeight: FontWeight.bold,
                  ),
            ),
            const SizedBox(height: 8),
            Text(
              'Adjunta una foto del recibo o comprobante',
              style: Theme.of(context).textTheme.bodyMedium?.copyWith(
                    color: Colors.grey[600],
                  ),
            ),
            const SizedBox(height: 32),

            // Receipt Preview or Selection
            if (_selectedImage != null)
              Column(
                children: [
                  Container(
                    width: double.infinity,
                    height: 300,
                    decoration: BoxDecoration(
                      borderRadius: BorderRadius.circular(12),
                      color: Colors.grey[200],
                    ),
                    child: ClipRRect(
                      borderRadius: BorderRadius.circular(12),
                      child: kIsWeb
                          ? Image.network(
                              _selectedImage!.path,
                              fit: BoxFit.cover,
                            )
                          : Image.file(
                              File(_selectedImage!.path),
                              fit: BoxFit.cover,
                            ),
                    ),
                  ),
                  const SizedBox(height: 16),
                  Row(
                    mainAxisAlignment: MainAxisAlignment.spaceEvenly,
                    children: [
                      ElevatedButton.icon(
                        onPressed: _takePhoto,
                        icon: const Icon(Icons.photo_camera),
                        label: const Text('Cambiar foto'),
                      ),
                      OutlinedButton.icon(
                        onPressed: () {
                          setState(() {
                            _selectedImage = null;
                          });
                        },
                        icon: const Icon(Icons.delete),
                        label: const Text('Eliminar'),
                      ),
                    ],
                  ),
                ],
              )
            else if (_skipReceipt)
              Container(
                width: double.infinity,
                padding: const EdgeInsets.all(24),
                decoration: BoxDecoration(
                  color: Colors.orange[100],
                  borderRadius: BorderRadius.circular(12),
                  border: Border.all(color: Colors.orange[300]!),
                ),
                child: Column(
                  children: [
                    Icon(
                      Icons.warning_amber,
                      size: 32,
                      color: Colors.orange[700],
                    ),
                    const SizedBox(height: 8),
                    Text(
                      'Sin comprobante',
                      style: TextStyle(
                        fontWeight: FontWeight.bold,
                        color: Colors.orange[700],
                      ),
                    ),
                    const SizedBox(height: 4),
                    Text(
                      'Este gasto se registrará sin comprobante',
                      style: TextStyle(
                        fontSize: 12,
                        color: Colors.orange[600],
                      ),
                    ),
                    const SizedBox(height: 12),
                    OutlinedButton.icon(
                      onPressed: () {
                        setState(() {
                          _skipReceipt = false;
                        });
                      },
                      icon: const Icon(Icons.add_a_photo),
                      label: const Text('Agregar comprobante'),
                    ),
                  ],
                ),
              )
            else
              Column(
                children: [
                  _buildReceiptOption(
                    icon: Icons.photo_camera,
                    title: 'Tomar foto',
                    subtitle: 'Captura una foto con tu cámara',
                    onTap: widget.isLoading ? null : _takePhoto,
                  ),
                  const SizedBox(height: 16),
                  _buildReceiptOption(
                    icon: Icons.photo_library,
                    title: 'Galería',
                    subtitle: 'Selecciona una foto de tu galería',
                    onTap: widget.isLoading ? null : _pickFromGallery,
                  ),
                  const SizedBox(height: 16),
                  _buildReceiptOption(
                    icon: Icons.close,
                    title: 'Sin comprobante',
                    subtitle: 'Continúa sin adjuntar foto',
                    onTap: widget.isLoading ? null : _skipReceiptAction,
                    isDangerous: true,
                  ),
                ],
              ),
            const SizedBox(height: 32),

            // Next Button
            SizedBox(
              width: double.infinity,
              child: ElevatedButton(
                onPressed: widget.isLoading ? null : widget.onNextPressed,
                child: widget.isLoading
                    ? const SizedBox(
                        height: 20,
                        width: 20,
                        child: CircularProgressIndicator(
                          strokeWidth: 2,
                          valueColor: AlwaysStoppedAnimation<Color>(
                            Colors.white,
                          ),
                        ),
                      )
                    : const Text('Siguiente'),
              ),
            ),
          ],
        ),
      ),
    );
  }

  Widget _buildReceiptOption({
    required IconData icon,
    required String title,
    required String subtitle,
    required VoidCallback? onTap,
    bool isDangerous = false,
  }) {
    return Material(
      child: InkWell(
        onTap: onTap,
        borderRadius: BorderRadius.circular(12),
        child: Container(
          padding: const EdgeInsets.all(20),
          decoration: BoxDecoration(
            border: Border.all(
              color: isDangerous ? Colors.red[300]! : Colors.grey[300]!,
            ),
            borderRadius: BorderRadius.circular(12),
            color: isDangerous
                ? Colors.red[50]
                : Theme.of(context).colorScheme.primary.withValues(alpha: 0.05),
          ),
          child: Row(
            children: [
              Icon(
                icon,
                size: 40,
                color: isDangerous
                    ? Colors.red[400]
                    : Theme.of(context).colorScheme.primary,
              ),
              const SizedBox(width: 16),
              Expanded(
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Text(
                      title,
                      style: Theme.of(context).textTheme.titleMedium?.copyWith(
                            fontWeight: FontWeight.bold,
                            color: isDangerous ? Colors.red[400] : null,
                          ),
                    ),
                    const SizedBox(height: 4),
                    Text(
                      subtitle,
                      style: Theme.of(context).textTheme.bodySmall?.copyWith(
                            color: Colors.grey[600],
                          ),
                    ),
                  ],
                ),
              ),
              Icon(
                Icons.arrow_forward_ios,
                color: Colors.grey[400],
              ),
            ],
          ),
        ),
      ),
    );
  }
}
