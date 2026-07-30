import 'package:flutter/material.dart';
import 'package:google_fonts/google_fonts.dart';
import '../theme/app_colors.dart';

/// The KC brand mark: a forest-green rounded square with a gold ring + white
/// checkmark inside.  Used on the app icon, splash screen, and login badge.
class KcIconMark extends StatelessWidget {
  final double size;

  const KcIconMark({super.key, this.size = 64});

  @override
  Widget build(BuildContext context) {
    final isDark = Theme.of(context).brightness == Brightness.dark;
    return Container(
      width: size,
      height: size,
      decoration: BoxDecoration(
        color: isDark ? AppColors.primaryDark : AppColors.primary,
        borderRadius: BorderRadius.circular(size * 0.226),
      ),
      child: Center(
        child: CustomPaint(
          size: Size(size * 0.54, size * 0.54),
          painter: _RingCheckPainter(),
        ),
      ),
    );
  }
}

/// Larger mark used on the splash screen: icon + "KAPITAL" / "CONTROL" stacked.
class KcSplashMark extends StatelessWidget {
  const KcSplashMark({super.key});

  @override
  Widget build(BuildContext context) {
    return Column(
      mainAxisSize: MainAxisSize.min,
      children: [
        const KcIconMark(size: 88),
        const SizedBox(height: 20),
        Text(
          'KAPITAL',
          style: GoogleFonts.poppins(
            fontSize: 26,
            fontWeight: FontWeight.w800,
            color: const Color(0xFFFAF6EE),
            letterSpacing: 4,
          ),
        ),
        const SizedBox(height: 2),
        Text(
          'CONTROL',
          style: GoogleFonts.poppins(
            fontSize: 14,
            fontWeight: FontWeight.w600,
            color: AppColors.goldLight,
            letterSpacing: 6,
          ),
        ),
      ],
    );
  }
}

class _RingCheckPainter extends CustomPainter {
  @override
  void paint(Canvas canvas, Size size) {
    final center = Offset(size.width / 2, size.height / 2);
    final radius = size.width / 2 - 2;

    final ringPaint = Paint()
      ..color = AppColors.gold
      ..style = PaintingStyle.stroke
      ..strokeWidth = 2.5;
    canvas.drawCircle(center, radius, ringPaint);

    final checkPaint = Paint()
      ..color = Colors.white
      ..style = PaintingStyle.stroke
      ..strokeWidth = 2.2
      ..strokeCap = StrokeCap.round
      ..strokeJoin = StrokeJoin.round;

    final path = Path()
      ..moveTo(size.width * 0.24, size.height * 0.50)
      ..lineTo(size.width * 0.43, size.height * 0.68)
      ..lineTo(size.width * 0.76, size.height * 0.33);
    canvas.drawPath(path, checkPaint);
  }

  @override
  bool shouldRepaint(covariant CustomPainter oldDelegate) => false;
}
