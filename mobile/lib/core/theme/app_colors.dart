import 'package:flutter/material.dart';

class AppColors {
  // ── Brand / Primary ─────────────────────────────────────────────────────────
  static const Color primary = Color(0xFF1F4D3A);      // forest green
  static const Color primaryDark = Color(0xFF1B3327);  // dark header variant

  // ── Background ──────────────────────────────────────────────────────────────
  static const Color background = Color(0xFFF3EEDF);   // warm cream (screens)
  static const Color backgroundAlt = Color(0xFFFAF6EE); // lighter cream (login/splash)

  // ── Surface / Cards ─────────────────────────────────────────────────────────
  static const Color surface = Color(0xFFFFFFFB);
  static const Color cardBorder = Color(0xFFEFE8D8);

  // ── Text ────────────────────────────────────────────────────────────────────
  static const Color textPrimary = Color(0xFF24312B);
  static const Color textMuted = Color(0xFF6B7660);
  static const Color textMutedAlt = Color(0xFF8A9384);

  // ── Accent ──────────────────────────────────────────────────────────────────
  static const Color gold = Color(0xFFC99A3C);
  static const Color goldLight = Color(0xFFDBB65C);

  // ── Semantic (light mode) ───────────────────────────────────────────────────
  static const Color info = Color(0xFF4A7A8C);         // teal
  static const Color infoBackground = Color(0x264A7A8C);
  static const Color olive = Color(0xFF7C8C4A);
  static const Color success = Color(0xFF3D7A5C);
  static const Color error = Color(0xFFB3452F);        // terracotta
  static const Color ochre = Color(0xFF8A6A22);
  static const Color ochreBackground = Color(0x28C99A3C); // rgba(201,154,60,0.16)

  // ── Status aliases ───────────────────────────────────────────────────────────
  static const Color approved = success;
  static const Color pending = gold;
  static const Color rejected = error;
  static const Color draft = Color(0xFF9CA3AF);

  // ── Dark mode ───────────────────────────────────────────────────────────────
  static const Color darkBackground = Color(0xFF14201B);
  static const Color darkSurface = Color(0xFF1E2B24);
  static const Color darkCardBorder = Color(0xFF2C3D33);
  static const Color darkTextPrimary = Color(0xFFF3EEDF);
  static const Color darkTextMuted = Color(0xFF8FA396);
  static const Color darkInfo = Color(0xFF7BAFC2);
  static const Color darkOlive = Color(0xFFA8BC7C);
  static const Color darkSuccess = Color(0xFF7FBE9E);
  static const Color darkError = Color(0xFFD98D74);
  static const Color darkOchre = Color(0xFFDBB65C);

  // ── Backwards-compat aliases ─────────────────────────────────────────────────
  static const Color primaryLight = Color(0xFF2D6B52);
  static const Color onSurface = textPrimary;
  static const Color surfaceVariant = background;
  static const Color onSurfaceVariant = textMuted;
  static const Color warning = gold;
  static const Color shadowColor = Color(0x1F000000);
}
