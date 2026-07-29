import 'package:flutter/material.dart';
import 'confidence_badge.dart';

/// One row in the extraction review screen: label, value, confidence badge.
/// Tapping the row opens whatever editor the field needs (amount pad, date
/// picker, category sheet, inline text); tapping the badge itself — when
/// [onConfirm] is given — is the "one-tap fix" that accepts an amber field
/// without editing it.
class ExtractionFieldTile extends StatelessWidget {
  final String label;
  final String value;
  final ConfidenceLevel level;
  final double? confidence;
  final bool required;
  final String placeholder;
  final VoidCallback onTap;
  final VoidCallback? onConfirm;

  const ExtractionFieldTile({
    super.key,
    required this.label,
    required this.value,
    required this.level,
    required this.onTap,
    this.confidence,
    this.required = false,
    this.placeholder = 'Toca para ingresar',
    this.onConfirm,
  });

  @override
  Widget build(BuildContext context) {
    final isEmpty = value.isEmpty;
    return InkWell(
      onTap: onTap,
      borderRadius: BorderRadius.circular(8),
      child: Padding(
        padding: const EdgeInsets.symmetric(vertical: 12, horizontal: 4),
        child: Row(
          children: [
            SizedBox(
              width: 84,
              child: Text(label, style: TextStyle(color: Colors.grey[600], fontSize: 13)),
            ),
            Expanded(
              child: Text(
                isEmpty ? placeholder : value,
                style: TextStyle(
                  fontWeight: FontWeight.w600,
                  color: isEmpty ? (required ? Colors.red[400] : Colors.grey[400]) : Colors.black87,
                ),
                overflow: TextOverflow.ellipsis,
              ),
            ),
            const SizedBox(width: 8),
            ConfidenceBadge(level: level, confidence: confidence, onTap: onConfirm),
          ],
        ),
      ),
    );
  }
}
