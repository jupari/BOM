import 'package:flutter/material.dart';
import 'package:google_fonts/google_fonts.dart';
import '../../../../core/theme/app_colors.dart';
import 'amount_pad_sheet.dart';

class AmountInput extends StatefulWidget {
  final double initialAmount;
  final String initialCurrency;
  final String initialDescription;
  final Function(double, String, String) onAmountChanged;
  final VoidCallback onNextPressed;

  const AmountInput({
    Key? key,
    required this.initialAmount,
    required this.initialCurrency,
    required this.initialDescription,
    required this.onAmountChanged,
    required this.onNextPressed,
  }) : super(key: key);

  @override
  State<AmountInput> createState() => _AmountInputState();
}

class _AmountInputState extends State<AmountInput> {
  late TextEditingController _descriptionController;
  late String _selectedCurrency;

  /// Amount as integer cents — avoids floating-point parse issues from free-text.
  late int _cents;

  final _currencies = ['COP', 'USD', 'EUR'];

  @override
  void initState() {
    super.initState();
    _cents = (widget.initialAmount * 100).round();
    _descriptionController = TextEditingController(text: widget.initialDescription);
    _selectedCurrency = widget.initialCurrency;
  }

  @override
  void dispose() {
    _descriptionController.dispose();
    super.dispose();
  }

  void _addDigit(int digit) {
    setState(() => _cents = _cents * 10 + digit);
    _notifyChange();
  }

  void _backspace() {
    setState(() => _cents = _cents ~/ 10);
    _notifyChange();
  }

  void _notifyChange() {
    widget.onAmountChanged(_cents / 100, _selectedCurrency, _descriptionController.text);
  }

  @override
  Widget build(BuildContext context) {
    final isDark = Theme.of(context).brightness == Brightness.dark;
    final textColor = isDark ? AppColors.darkTextPrimary : AppColors.textPrimary;
    final mutedColor = isDark ? AppColors.darkTextMuted : AppColors.textMuted;
    final cardColor = isDark ? AppColors.darkSurface : AppColors.surface;
    final borderColor = isDark ? AppColors.darkCardBorder : AppColors.cardBorder;

    return SingleChildScrollView(
      padding: const EdgeInsets.fromLTRB(20, 24, 20, 32),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          // ── Amount display ──────────────────────────────────────────────
          Container(
            width: double.infinity,
            padding: const EdgeInsets.symmetric(vertical: 28, horizontal: 20),
            decoration: BoxDecoration(
              color: cardColor,
              borderRadius: BorderRadius.circular(18),
              border: Border.all(color: borderColor),
            ),
            child: Column(
              children: [
                Text(
                  formatCents(_cents),
                  style: GoogleFonts.poppins(
                    fontSize: 40,
                    fontWeight: FontWeight.w800,
                    color: isDark ? AppColors.goldLight : AppColors.primary,
                    height: 1,
                  ),
                  textAlign: TextAlign.center,
                ),
                const SizedBox(height: 12),
                // Currency chips row
                Row(
                  mainAxisAlignment: MainAxisAlignment.center,
                  children: _currencies.map((c) {
                    final selected = c == _selectedCurrency;
                    return GestureDetector(
                      onTap: () {
                        setState(() => _selectedCurrency = c);
                        _notifyChange();
                      },
                      child: AnimatedContainer(
                        duration: const Duration(milliseconds: 150),
                        margin: const EdgeInsets.symmetric(horizontal: 4),
                        padding: const EdgeInsets.symmetric(horizontal: 16, vertical: 6),
                        decoration: BoxDecoration(
                          color: selected
                              ? (isDark ? AppColors.goldLight : AppColors.primary)
                              : borderColor,
                          borderRadius: BorderRadius.circular(100),
                        ),
                        child: Text(
                          c,
                          style: GoogleFonts.poppins(
                            fontSize: 13,
                            fontWeight: FontWeight.w600,
                            color: selected
                                ? (isDark ? AppColors.darkBackground : Colors.white)
                                : mutedColor,
                          ),
                        ),
                      ),
                    );
                  }).toList(),
                ),
              ],
            ),
          ),
          const SizedBox(height: 20),

          // ── Number pad ──────────────────────────────────────────────────
          NumberPadGrid(
            cents: _cents,
            onDigit: _addDigit,
            onBackspace: _backspace,
          ),
          const SizedBox(height: 20),

          // ── Description field ───────────────────────────────────────────
          Text(
            'Descripción (opcional)',
            style: GoogleFonts.poppins(
              fontSize: 13,
              fontWeight: FontWeight.w600,
              color: textColor,
            ),
          ),
          const SizedBox(height: 8),
          TextField(
            controller: _descriptionController,
            maxLines: 3,
            style: GoogleFonts.workSans(fontSize: 14, color: textColor),
            decoration: const InputDecoration(
              hintText: 'Ej: Combustible gasolina extra',
            ),
            onChanged: (_) => _notifyChange(),
          ),
          const SizedBox(height: 20),

          // ── Policy notice ───────────────────────────────────────────────
          if (_cents > 0)
            Container(
              padding: const EdgeInsets.all(14),
              decoration: BoxDecoration(
                color: AppColors.ochreBackground,
                borderRadius: BorderRadius.circular(12),
                border: Border.all(
                  color: AppColors.gold.withValues(alpha: 0.45),
                  width: 1.5,
                  style: BorderStyle.solid,
                ),
              ),
              child: Row(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Icon(Icons.info_outline_rounded, size: 16, color: AppColors.ochre),
                  const SizedBox(width: 10),
                  Expanded(
                    child: Text(
                      'Verifica que el monto cumpla con la política de gastos de tu empresa antes de continuar.',
                      style: GoogleFonts.workSans(
                        fontSize: 12,
                        color: isDark ? AppColors.darkOchre : AppColors.ochre,
                        height: 1.4,
                      ),
                    ),
                  ),
                ],
              ),
            ),
          const SizedBox(height: 28),

          // ── CTA button ──────────────────────────────────────────────────
          SizedBox(
            width: double.infinity,
            height: 52,
            child: ElevatedButton(
              onPressed: _cents == 0 ? null : widget.onNextPressed,
              child: Text(
                'Continuar',
                style: GoogleFonts.poppins(fontSize: 15, fontWeight: FontWeight.w600),
              ),
            ),
          ),
        ],
      ),
    );
  }
}
