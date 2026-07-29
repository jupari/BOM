import 'package:flutter/material.dart';

enum ConfidenceLevel { exact, high, medium, low }

/// ≥0.85 auto-accepted (green), 0.60-0.85 needs a tap to accept (amber),
/// below that renders as empty/required with no badge at all.
ConfidenceLevel confidenceLevelFor(double confidence) {
  if (confidence >= 0.85) return ConfidenceLevel.high;
  if (confidence >= 0.6) return ConfidenceLevel.medium;
  return ConfidenceLevel.low;
}

class ConfidenceBadge extends StatelessWidget {
  final ConfidenceLevel level;
  final double? confidence;
  final VoidCallback? onTap;

  const ConfidenceBadge({super.key, required this.level, this.confidence, this.onTap});

  @override
  Widget build(BuildContext context) {
    if (level == ConfidenceLevel.low) return const SizedBox.shrink();

    final IconData icon;
    final Color color;
    final String label;
    switch (level) {
      case ConfidenceLevel.exact:
        icon = Icons.verified;
        color = Colors.blue;
        label = 'Exacto';
        break;
      case ConfidenceLevel.high:
        icon = Icons.check_circle;
        color = Colors.green;
        label = confidence != null ? '${(confidence! * 100).round()}%' : 'Ok';
        break;
      case ConfidenceLevel.medium:
        icon = Icons.error_outline;
        color = Colors.orange;
        label = 'Verificar';
        break;
      case ConfidenceLevel.low:
        icon = Icons.circle_outlined;
        color = Colors.grey;
        label = '';
        break;
    }

    final badge = Container(
      padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 4),
      decoration: BoxDecoration(
        color: color.withValues(alpha: 0.12),
        borderRadius: BorderRadius.circular(12),
      ),
      child: Row(
        mainAxisSize: MainAxisSize.min,
        children: [
          Icon(icon, size: 14, color: color),
          if (label.isNotEmpty) ...[
            const SizedBox(width: 4),
            Text(label, style: TextStyle(fontSize: 11, fontWeight: FontWeight.w600, color: color)),
          ],
        ],
      ),
    );

    if (onTap == null) return badge;
    return InkWell(borderRadius: BorderRadius.circular(12), onTap: onTap, child: badge);
  }
}
