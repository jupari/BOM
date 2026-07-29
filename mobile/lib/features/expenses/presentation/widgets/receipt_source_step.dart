import 'package:flutter/material.dart';

/// The wizard's fork: "¿Tienes factura o recibo?" — scan (camera/gallery) as
/// the dominant action, manual entry as an always-visible but secondary escape.
/// Replaces the old three-equal-weight ReceiptCapture cards and moves the
/// "sin comprobante" decision to the front of the flow.
class ReceiptSourceStep extends StatelessWidget {
  final bool isBusy;
  final String? busyMessage;
  final String? infoMessage;
  final VoidCallback onScanCamera;
  final VoidCallback onScanGallery;
  final VoidCallback onManual;

  const ReceiptSourceStep({
    super.key,
    required this.onScanCamera,
    required this.onScanGallery,
    required this.onManual,
    this.isBusy = false,
    this.busyMessage,
    this.infoMessage,
  });

  @override
  Widget build(BuildContext context) {
    return SingleChildScrollView(
      child: Padding(
        padding: const EdgeInsets.all(24),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Text(
              '¿Tienes factura o recibo?',
              style: Theme.of(context).textTheme.headlineSmall?.copyWith(fontWeight: FontWeight.bold),
            ),
            const SizedBox(height: 8),
            Text(
              'Si tienes el comprobante, tomamos una foto y completamos los datos automáticamente.',
              style: Theme.of(context).textTheme.bodyMedium?.copyWith(color: Colors.grey[600]),
            ),
            if (infoMessage != null) ...[
              const SizedBox(height: 16),
              Container(
                width: double.infinity,
                padding: const EdgeInsets.all(12),
                decoration: BoxDecoration(
                  color: Colors.orange[50],
                  border: Border.all(color: Colors.orange[200]!),
                  borderRadius: BorderRadius.circular(8),
                ),
                child: Row(
                  children: [
                    Icon(Icons.info_outline, size: 18, color: Colors.orange[700]),
                    const SizedBox(width: 8),
                    Expanded(
                      child: Text(infoMessage!, style: TextStyle(fontSize: 12, color: Colors.orange[800])),
                    ),
                  ],
                ),
              ),
            ],
            const SizedBox(height: 32),
            if (isBusy) ...[
              const SizedBox(height: 32),
              const Center(child: CircularProgressIndicator()),
              if (busyMessage != null) ...[
                const SizedBox(height: 16),
                Center(
                  child: Text(busyMessage!, style: TextStyle(color: Colors.grey[600])),
                ),
              ],
              const SizedBox(height: 32),
            ] else ...[
              _OptionCard(
                icon: Icons.photo_camera,
                title: 'Escanear factura o recibo',
                subtitle: 'Leemos monto, fecha y comercio automáticamente',
                primary: true,
                onTap: onScanCamera,
              ),
              const SizedBox(height: 16),
              _OptionCard(
                icon: Icons.photo_library,
                title: 'Elegir de la galería',
                subtitle: 'Usa una foto que ya tienes guardada',
                onTap: onScanGallery,
              ),
              const SizedBox(height: 32),
              Center(
                child: TextButton(
                  onPressed: onManual,
                  child: Column(
                    children: [
                      Text(
                        'No tengo comprobante',
                        style: TextStyle(fontWeight: FontWeight.w600, color: Colors.grey[700]),
                      ),
                      const SizedBox(height: 2),
                      Text(
                        'Ingresar los datos manualmente',
                        style: TextStyle(fontSize: 12, color: Colors.grey[500]),
                      ),
                    ],
                  ),
                ),
              ),
            ],
          ],
        ),
      ),
    );
  }
}

class _OptionCard extends StatelessWidget {
  final IconData icon;
  final String title;
  final String subtitle;
  final VoidCallback onTap;
  final bool primary;

  const _OptionCard({
    required this.icon,
    required this.title,
    required this.subtitle,
    required this.onTap,
    this.primary = false,
  });

  @override
  Widget build(BuildContext context) {
    final color = Theme.of(context).colorScheme.primary;
    return Material(
      color: primary ? color.withValues(alpha: 0.08) : Colors.white,
      borderRadius: BorderRadius.circular(16),
      child: InkWell(
        onTap: onTap,
        borderRadius: BorderRadius.circular(16),
        child: Container(
          padding: const EdgeInsets.all(20),
          decoration: BoxDecoration(
            border: Border.all(color: primary ? color : Colors.grey[300]!, width: primary ? 2 : 1),
            borderRadius: BorderRadius.circular(16),
          ),
          child: Row(
            children: [
              Icon(icon, size: 40, color: color),
              const SizedBox(width: 16),
              Expanded(
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Text(
                      title,
                      style: Theme.of(context).textTheme.titleMedium?.copyWith(fontWeight: FontWeight.bold),
                    ),
                    const SizedBox(height: 4),
                    Text(
                      subtitle,
                      style: Theme.of(context).textTheme.bodySmall?.copyWith(color: Colors.grey[600]),
                    ),
                  ],
                ),
              ),
              Icon(Icons.arrow_forward_ios, color: Colors.grey[400], size: 16),
            ],
          ),
        ),
      ),
    );
  }
}
