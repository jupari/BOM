import 'package:flutter/material.dart';

class StatusChip extends StatelessWidget {
  final String status;
  final EdgeInsetsGeometry padding;

  const StatusChip({
    Key? key,
    required this.status,
    this.padding = const EdgeInsets.symmetric(horizontal: 8, vertical: 4),
  }) : super(key: key);

  Color _getBackgroundColor() {
    switch (status.toUpperCase()) {
      case 'APPROVED':
        return const Color(0xFF16A34A).withValues(alpha: 0.2);
      case 'SUBMITTED':
        return const Color(0xFF0EA5E9).withValues(alpha: 0.2);
      case 'REJECTED':
        return const Color(0xFFDC2626).withValues(alpha: 0.2);
      case 'DRAFT':
      default:
        return const Color(0xFF9CA3AF).withValues(alpha: 0.2);
    }
  }

  Color _getTextColor() {
    switch (status.toUpperCase()) {
      case 'APPROVED':
        return const Color(0xFF16A34A);
      case 'SUBMITTED':
        return const Color(0xFF0EA5E9);
      case 'REJECTED':
        return const Color(0xFFDC2626);
      case 'DRAFT':
      default:
        return const Color(0xFF6B7280);
    }
  }

  IconData _getIcon() {
    switch (status.toUpperCase()) {
      case 'APPROVED':
        return Icons.check_circle;
      case 'SUBMITTED':
        return Icons.pending;
      case 'REJECTED':
        return Icons.cancel;
      case 'DRAFT':
      default:
        return Icons.description;
    }
  }

  String _getLabel() {
    switch (status.toUpperCase()) {
      case 'APPROVED':
        return 'Aprobado';
      case 'SUBMITTED':
        return 'Enviado';
      case 'REJECTED':
        return 'Rechazado';
      case 'DRAFT':
      default:
        return 'Borrador';
    }
  }

  @override
  Widget build(BuildContext context) {
    return Container(
      padding: padding,
      decoration: BoxDecoration(
        color: _getBackgroundColor(),
        borderRadius: BorderRadius.circular(12),
      ),
      child: Row(
        mainAxisSize: MainAxisSize.min,
        children: [
          Icon(
            _getIcon(),
            size: 14,
            color: _getTextColor(),
          ),
          const SizedBox(width: 4),
          Text(
            _getLabel(),
            style: TextStyle(
              color: _getTextColor(),
              fontSize: 12,
              fontWeight: FontWeight.w600,
            ),
          ),
        ],
      ),
    );
  }
}
