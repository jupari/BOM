import 'package:flutter/material.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:go_router/go_router.dart';
import 'package:google_fonts/google_fonts.dart';
import 'package:local_auth/local_auth.dart';
import '../auth_cubit.dart';
import '../../../../core/router/module_routes.dart';
import '../../../../core/theme/app_colors.dart';
import '../../../../core/widgets/kc_icon_mark.dart';

class LoginPage extends StatefulWidget {
  const LoginPage({super.key});

  @override
  State<LoginPage> createState() => _LoginPageState();
}

class _LoginPageState extends State<LoginPage> {
  late final TextEditingController _emailController;
  late final TextEditingController _passwordController;
  final LocalAuthentication _localAuth = LocalAuthentication();
  bool _passwordVisible = false;
  bool _hasBiometrics = false;

  @override
  void initState() {
    super.initState();
    _emailController = TextEditingController();
    _passwordController = TextEditingController();
    _checkBiometrics();
  }

  @override
  void dispose() {
    _emailController.dispose();
    _passwordController.dispose();
    super.dispose();
  }

  Future<void> _checkBiometrics() async {
    try {
      final canCheck = await _localAuth.canCheckBiometrics;
      final isSupported = await _localAuth.isDeviceSupported();
      if (mounted) setState(() => _hasBiometrics = canCheck && isSupported);
    } catch (_) {
      // Device does not support biometrics — hide button silently
    }
  }

  Future<void> _authenticateWithBiometrics() async {
    try {
      final authenticated = await _localAuth.authenticate(
        localizedReason: 'Verifica tu identidad para ingresar a Kapital Control',
        options: const AuthenticationOptions(biometricOnly: true, stickyAuth: true),
      );
      if (authenticated && mounted) {
        context.read<AuthCubit>().checkAuthStatus();
      }
    } catch (_) {
      // Auth failed or cancelled — stay on login page
    }
  }

  bool _isValidEmail(String email) =>
      RegExp(r'^[^\s@]+@[^\s@]+\.[^\s@]+$').hasMatch(email);

  bool _isFormValid() =>
      _isValidEmail(_emailController.text) && _passwordController.text.length >= 6;

  void _handleLogin() {
    if (!_isFormValid()) return;
    context.read<AuthCubit>().login(
      email: _emailController.text.trim(),
      password: _passwordController.text,
    );
  }

  @override
  Widget build(BuildContext context) {
    final isDark = Theme.of(context).brightness == Brightness.dark;
    final bgColor = isDark ? AppColors.darkBackground : AppColors.backgroundAlt;
    final textColor = isDark ? AppColors.darkTextPrimary : AppColors.textPrimary;
    final mutedColor = isDark ? AppColors.darkTextMuted : AppColors.textMuted;

    return BlocListener<AuthCubit, AuthState>(
      listener: (context, state) {
        if (state is AuthSuccess) {
          context.goNamed(resolveInitialRoute(state.user.enabledModules));
        } else if (state is AuthRequiresTwoFactor) {
          context.pushNamed('otp-verification', extra: {
            'challengeId': state.challengeId,
            'email': state.email,
          });
        } else if (state is AuthMustChangePassword) {
          context.goNamed('change-password');
        } else if (state is AuthError) {
          ScaffoldMessenger.of(context).showSnackBar(
            SnackBar(
              content: Text(state.message),
              backgroundColor: AppColors.error,
              duration: const Duration(seconds: 3),
            ),
          );
        }
      },
      child: Scaffold(
        backgroundColor: bgColor,
        body: SafeArea(
          child: Center(
            child: SingleChildScrollView(
              padding: const EdgeInsets.symmetric(horizontal: 28, vertical: 32),
              child: Column(
                mainAxisAlignment: MainAxisAlignment.center,
                crossAxisAlignment: CrossAxisAlignment.stretch,
                children: [
                  // ── Icon badge ──────────────────────────────────────────────
                  const Center(child: KcIconMark(size: 64)),
                  const SizedBox(height: 24),

                  // ── Heading ─────────────────────────────────────────────────
                  Center(
                    child: Text(
                      'Bienvenido de nuevo',
                      style: GoogleFonts.poppins(
                        fontSize: 22,
                        fontWeight: FontWeight.w700,
                        color: textColor,
                      ),
                    ),
                  ),
                  const SizedBox(height: 6),
                  Center(
                    child: Text(
                      'Ingresa a tu cuenta de Kapital Control',
                      textAlign: TextAlign.center,
                      style: GoogleFonts.workSans(
                        fontSize: 14,
                        color: mutedColor,
                      ),
                    ),
                  ),
                  const SizedBox(height: 36),

                  // ── Email field ─────────────────────────────────────────────
                  Text(
                    'Correo electrónico',
                    style: GoogleFonts.poppins(
                      fontSize: 13,
                      fontWeight: FontWeight.w600,
                      color: textColor,
                    ),
                  ),
                  const SizedBox(height: 8),
                  TextField(
                    controller: _emailController,
                    keyboardType: TextInputType.emailAddress,
                    style: GoogleFonts.workSans(color: textColor, fontSize: 14),
                    decoration: const InputDecoration(
                      hintText: 'tu@email.com',
                      prefixIcon: Icon(Icons.email_outlined, size: 20),
                    ),
                    onChanged: (_) => setState(() {}),
                  ),
                  const SizedBox(height: 20),

                  // ── Password field ──────────────────────────────────────────
                  Text(
                    'Contraseña',
                    style: GoogleFonts.poppins(
                      fontSize: 13,
                      fontWeight: FontWeight.w600,
                      color: textColor,
                    ),
                  ),
                  const SizedBox(height: 8),
                  TextField(
                    controller: _passwordController,
                    obscureText: !_passwordVisible,
                    style: GoogleFonts.workSans(color: textColor, fontSize: 14),
                    decoration: InputDecoration(
                      hintText: 'Mínimo 6 caracteres',
                      prefixIcon: const Icon(Icons.lock_outlined, size: 20),
                      suffixIcon: IconButton(
                        icon: Icon(
                          _passwordVisible
                              ? Icons.visibility_outlined
                              : Icons.visibility_off_outlined,
                          size: 20,
                        ),
                        onPressed: () => setState(() => _passwordVisible = !_passwordVisible),
                      ),
                    ),
                    onChanged: (_) => setState(() {}),
                    onSubmitted: (_) => _handleLogin(),
                  ),
                  const SizedBox(height: 28),

                  // ── CTA button ──────────────────────────────────────────────
                  BlocBuilder<AuthCubit, AuthState>(
                    builder: (context, state) {
                      final isLoading = state is AuthLoading;
                      return SizedBox(
                        height: 52,
                        child: ElevatedButton(
                          onPressed: (isLoading || !_isFormValid()) ? null : _handleLogin,
                          child: isLoading
                              ? const SizedBox(
                                  width: 22,
                                  height: 22,
                                  child: CircularProgressIndicator(
                                    strokeWidth: 2.5,
                                    valueColor: AlwaysStoppedAnimation<Color>(Colors.white),
                                  ),
                                )
                              : Text(
                                  'Iniciar sesión',
                                  style: GoogleFonts.poppins(
                                    fontSize: 15,
                                    fontWeight: FontWeight.w600,
                                  ),
                                ),
                        ),
                      );
                    },
                  ),

                  // ── Biometric divider + button ──────────────────────────────
                  if (_hasBiometrics) ...[
                    const SizedBox(height: 28),
                    Row(
                      children: [
                        Expanded(child: Divider(color: mutedColor.withValues(alpha: 0.35))),
                        Padding(
                          padding: const EdgeInsets.symmetric(horizontal: 14),
                          child: Text(
                            'O INGRESA CON',
                            style: GoogleFonts.poppins(
                              fontSize: 11,
                              fontWeight: FontWeight.w600,
                              color: mutedColor,
                              letterSpacing: 0.8,
                            ),
                          ),
                        ),
                        Expanded(child: Divider(color: mutedColor.withValues(alpha: 0.35))),
                      ],
                    ),
                    const SizedBox(height: 20),
                    Center(
                      child: _BiometricButton(onTap: _authenticateWithBiometrics),
                    ),
                  ],
                ],
              ),
            ),
          ),
        ),
      ),
    );
  }
}

class _BiometricButton extends StatelessWidget {
  final VoidCallback onTap;
  const _BiometricButton({required this.onTap});

  @override
  Widget build(BuildContext context) {
    final isDark = Theme.of(context).brightness == Brightness.dark;
    return GestureDetector(
      onTap: onTap,
      child: Container(
        width: 56,
        height: 56,
        decoration: BoxDecoration(
          shape: BoxShape.circle,
          border: Border.all(
            color: isDark ? AppColors.darkCardBorder : AppColors.cardBorder,
            width: 1.5,
          ),
          color: isDark ? AppColors.darkSurface : AppColors.surface,
        ),
        child: Icon(
          Icons.fingerprint_rounded,
          size: 30,
          color: isDark ? AppColors.goldLight : AppColors.primary,
        ),
      ),
    );
  }
}
