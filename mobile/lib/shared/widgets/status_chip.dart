import 'package:flutter/material.dart';
import 'package:google_fonts/google_fonts.dart';
import '../../core/theme/app_colors.dart';

class StatusChip extends StatelessWidget {
  final String status;
  final EdgeInsetsGeometry padding;

  const StatusChip({
    Key? key,
    required this.status,
    this.padding = const EdgeInsets.symmetric(horizontal: 10, vertical: 5),
  }) : super(key: key);

  Color _bgColor(bool isDark) {
    switch (status.toUpperCase()) {
      case 'APPROVED':
        return (isDark ? AppColors.darkSuccess : AppColors.success).withValues(alpha: 0.15);
      case 'SUBMITTED':
        return (isDark ? AppColors.darkInfo : AppColors.info).withValues(alpha: 0.15);
      case 'REJECTED':
        return (isDark ? AppColors.darkError : AppColors.error).withValues(alpha: 0.12);
      case 'DRAFT':
      default:
        return AppColors.draft.withValues(alpha: 0.18);
    }
  }

  Color _fgColor(bool isDark) {
    switch (status.toUpperCase()) {
      case 'APPROVED':
        return isDark ? AppColors.darkSuccess : AppColors.success;
      case 'SUBMITTED':
        return isDark ? AppColors.darkInfo : AppColors.info;
      case 'REJECTED':
        return isDark ? AppColors.darkError : AppColors.error;
      case 'DRAFT':
      default:
        return AppColors.draft;
    }
  }

  String _label() {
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
    final isDark = Theme.of(context).brightness == Brightness.dark;
    final fg = _fgColor(isDark);

    return Container(
      padding: padding,
      decoration: BoxDecoration(
        color: _bgColor(isDark),
        borderRadius: BorderRadius.circular(100),
      ),
      child: Text(
        _label(),
        style: GoogleFonts.poppins(
          fontSize: 11,
          fontWeight: FontWeight.w600,
          color: fg,
        ),
      ),
    );
  }
}
