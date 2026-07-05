import 'package:flutter/material.dart';

class AppColors {
  // Primary Palette
  static const Color primary = Color(0xFF1E40AF);
  static const Color primaryLight = Color(0xFF3B82F6);
  static const Color primaryDark = Color(0xFF1E3A8A);

  // Semantic Colors
  static const Color success = Color(0xFF16A34A);
  static const Color warning = Color(0xFFD97706);
  static const Color error = Color(0xFFDC2626);
  static const Color info = Color(0xFF0EA5E9);

  // Neutral Palette
  static const Color surface = Color(0xFFF8FAFC);
  static const Color onSurface = Color(0xFF1F2937);
  static const Color surfaceVariant = Color(0xFFE2E8F0);
  static const Color onSurfaceVariant = Color(0xFF6B7280);

  // Status Specific
  static const Color approved = success;
  static const Color pending = warning;
  static const Color rejected = error;
  static const Color draft = Color(0xFF9CA3AF);

  // Transparency
  static const Color shadowColor = Color(0x1F000000);
}
