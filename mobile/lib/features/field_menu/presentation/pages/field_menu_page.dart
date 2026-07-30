import 'package:flutter/material.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:go_router/go_router.dart';
import 'package:google_fonts/google_fonts.dart';
import '../../../auth/presentation/auth_cubit.dart';
import '../../../../core/models/user_model.dart';
import '../../../../core/theme/app_colors.dart';
import '../../../field_session/presentation/widgets/field_session_card.dart';

class FieldMenuPage extends StatelessWidget {
  const FieldMenuPage({super.key});

  @override
  Widget build(BuildContext context) {
    return BlocBuilder<AuthCubit, AuthState>(
      builder: (context, state) {
        final userName = state is AuthSuccess ? state.user.name : 'Agente';
        final userRole = state is AuthSuccess ? state.user.role : '';
        final isAdmin = userRole == 'Admin' || userRole == 'Approver';
        final enabledModules =
            state is AuthSuccess ? state.user.enabledModules : kAllAppModules;

        return Scaffold(
          backgroundColor: Theme.of(context).brightness == Brightness.dark
              ? AppColors.darkBackground
              : AppColors.background,
          body: Column(
            children: [
              // ── Forest green header panel ─────────────────────────────────
              _KcFieldHeader(
                userName: userName,
                userRole: _roleLabel(userRole),
                onLogout: () {
                  context.read<AuthCubit>().logout();
                  context.goNamed('login');
                },
              ),

              // ── Body ─────────────────────────────────────────────────────
              Expanded(
                child: ListView(
                  padding: const EdgeInsets.fromLTRB(16, 16, 16, 32),
                  children: [
                    if (userRole == 'FieldAgent') ...[
                      const FieldSessionCard(),
                      const SizedBox(height: 12),
                    ],

                    // 1. GASTOS — first, full-width
                    if (enabledModules.contains('Expenses')) ...[
                      _SectionLabel('GASTOS'),
                      const SizedBox(height: 10),
                      _FullWidthModuleCard(
                        icon: Icons.receipt_long_rounded,
                        iconColor: AppColors.gold,
                        title: 'Legalización de Gastos',
                        subtitle: 'Registra y gestiona tus gastos',
                        onTap: () => context.goNamed('home'),
                      ),
                      const SizedBox(height: 20),
                    ],

                    // 2. GESTIÓN DE VISITAS — 2-column grid
                    if (enabledModules.contains('Visits') || enabledModules.contains('Customers')) ...[
                      _SectionLabel('GESTIÓN DE VISITAS'),
                      const SizedBox(height: 10),
                      Row(
                        children: [
                          if (enabledModules.contains('Visits'))
                            Expanded(
                              child: _GridModuleCard(
                                icon: Icons.map_rounded,
                                iconColor: AppColors.info,
                                title: 'Mis Visitas',
                                subtitle: 'Check-in y seguimiento',
                                onTap: () => context.goNamed('visits'),
                              ),
                            ),
                          if (enabledModules.contains('Visits') && enabledModules.contains('Customers'))
                            const SizedBox(width: 10),
                          if (enabledModules.contains('Customers'))
                            Expanded(
                              child: _GridModuleCard(
                                icon: Icons.people_alt_rounded,
                                iconColor: AppColors.olive,
                                title: 'Clientes',
                                subtitle: 'Cartera de clientes',
                                onTap: () => context.goNamed('customers'),
                              ),
                            ),
                        ],
                      ),
                      if (enabledModules.contains('Visits')) ...[
                        const SizedBox(height: 10),
                        _FullWidthModuleCard(
                          icon: Icons.alt_route_rounded,
                          iconColor: AppColors.gold,
                          title: 'Ruta del día',
                          subtitle: 'Ruta optimizada por IA',
                          onTap: () => context.goNamed('route-suggestion'),
                        ),
                      ],
                      const SizedBox(height: 20),
                    ],

                    // 3. OPERACIONES DE CAMPO — 2-column grid
                    if (enabledModules.contains('Orders') ||
                        enabledModules.contains('Portfolio') ||
                        enabledModules.contains('Surveys')) ...[
                      _SectionLabel('OPERACIONES DE CAMPO'),
                      const SizedBox(height: 10),
                      Row(
                        children: [
                          if (enabledModules.contains('Orders'))
                            Expanded(
                              child: _GridModuleCard(
                                icon: Icons.shopping_cart_rounded,
                                iconColor: AppColors.success,
                                title: 'Toma de Pedidos',
                                subtitle: 'Pedidos de clientes',
                                onTap: () => context.goNamed('orders'),
                              ),
                            ),
                          if (enabledModules.contains('Orders') && enabledModules.contains('Portfolio'))
                            const SizedBox(width: 10),
                          if (enabledModules.contains('Portfolio'))
                            Expanded(
                              child: _GridModuleCard(
                                icon: Icons.account_balance_wallet_rounded,
                                iconColor: AppColors.error,
                                title: 'Pago de Cartera',
                                subtitle: 'Abonos de clientes',
                                onTap: () => context.goNamed('portfolio'),
                              ),
                            ),
                        ],
                      ),
                      if (enabledModules.contains('Surveys')) ...[
                        const SizedBox(height: 10),
                        _FullWidthModuleCard(
                          icon: Icons.assignment_rounded,
                          iconColor: AppColors.ochre,
                          title: 'Encuestas',
                          subtitle: 'Completa encuestas de visita',
                          onTap: () => context.goNamed('surveys'),
                        ),
                      ],
                      const SizedBox(height: 20),
                    ],

                    // 4. ADMINISTRACIÓN (admin only)
                    if (isAdmin && enabledModules.contains('Products')) ...[
                      _SectionLabel('ADMINISTRACIÓN'),
                      const SizedBox(height: 10),
                      _FullWidthModuleCard(
                        icon: Icons.inventory_2_rounded,
                        iconColor: AppColors.info,
                        title: 'Catálogo de Productos',
                        subtitle: 'Consulta el catálogo de productos',
                        onTap: () => context.goNamed('products'),
                      ),
                    ],
                  ],
                ),
              ),
            ],
          ),
        );
      },
    );
  }

  String _roleLabel(String role) {
    switch (role) {
      case 'FieldAgent':
        return 'Agente de campo';
      case 'Admin':
        return 'Administrador';
      case 'Approver':
        return 'Aprobador';
      default:
        return role;
    }
  }
}

// ── Header ───────────────────────────────────────────────────────────────────

class _KcFieldHeader extends StatelessWidget {
  final String userName;
  final String userRole;
  final VoidCallback onLogout;

  const _KcFieldHeader({
    required this.userName,
    required this.userRole,
    required this.onLogout,
  });

  @override
  Widget build(BuildContext context) {
    final isDark = Theme.of(context).brightness == Brightness.dark;
    final headerColor = isDark ? AppColors.primaryDark : AppColors.primary;

    return Container(
      width: double.infinity,
      decoration: BoxDecoration(
        color: headerColor,
        borderRadius: const BorderRadius.only(
          bottomLeft: Radius.circular(32),
          bottomRight: Radius.circular(32),
        ),
      ),
      child: SafeArea(
        bottom: false,
        child: Padding(
          padding: const EdgeInsets.fromLTRB(20, 16, 12, 24),
          child: Row(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Expanded(
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Text(
                      'FUERZA DE CAMPO',
                      style: GoogleFonts.poppins(
                        fontSize: 11,
                        fontWeight: FontWeight.w600,
                        color: AppColors.goldLight,
                        letterSpacing: 1.6,
                      ),
                    ),
                    const SizedBox(height: 4),
                    Text(
                      'Hola, $userName',
                      style: GoogleFonts.poppins(
                        fontSize: 20,
                        fontWeight: FontWeight.w700,
                        color: Colors.white,
                      ),
                    ),
                    if (userRole.isNotEmpty) ...[
                      const SizedBox(height: 2),
                      Text(
                        userRole,
                        style: GoogleFonts.workSans(
                          fontSize: 13,
                          color: Colors.white.withValues(alpha: 0.7),
                        ),
                      ),
                    ],
                  ],
                ),
              ),
              IconButton(
                icon: const Icon(Icons.logout_rounded, color: Colors.white70, size: 22),
                tooltip: 'Cerrar sesión',
                onPressed: onLogout,
              ),
            ],
          ),
        ),
      ),
    );
  }
}

// ── Section label ─────────────────────────────────────────────────────────────

class _SectionLabel extends StatelessWidget {
  final String text;
  const _SectionLabel(this.text);

  @override
  Widget build(BuildContext context) {
    final isDark = Theme.of(context).brightness == Brightness.dark;
    return Text(
      text,
      style: GoogleFonts.poppins(
        fontSize: 11,
        fontWeight: FontWeight.w700,
        color: isDark ? AppColors.darkTextMuted : AppColors.textMuted,
        letterSpacing: 1.4,
      ),
    );
  }
}

// ── Module cards ──────────────────────────────────────────────────────────────

class _GridModuleCard extends StatelessWidget {
  final IconData icon;
  final Color iconColor;
  final String title;
  final String subtitle;
  final VoidCallback onTap;

  const _GridModuleCard({
    required this.icon,
    required this.iconColor,
    required this.title,
    required this.subtitle,
    required this.onTap,
  });

  @override
  Widget build(BuildContext context) {
    final isDark = Theme.of(context).brightness == Brightness.dark;
    final cardColor = isDark ? AppColors.darkSurface : AppColors.surface;
    final borderColor = isDark ? AppColors.darkCardBorder : AppColors.cardBorder;

    return GestureDetector(
      onTap: onTap,
      child: Container(
        padding: const EdgeInsets.all(14),
        decoration: BoxDecoration(
          color: cardColor,
          borderRadius: BorderRadius.circular(16),
          border: Border.all(color: borderColor),
        ),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            _IconChip(icon: icon, color: iconColor),
            const SizedBox(height: 10),
            Text(
              title,
              style: GoogleFonts.poppins(
                fontSize: 13.5,
                fontWeight: FontWeight.w700,
                color: isDark ? AppColors.darkTextPrimary : AppColors.textPrimary,
              ),
              maxLines: 2,
            ),
            const SizedBox(height: 2),
            Text(
              subtitle,
              style: GoogleFonts.workSans(
                fontSize: 11.5,
                color: isDark ? AppColors.darkTextMuted : AppColors.textMuted,
              ),
              maxLines: 2,
            ),
          ],
        ),
      ),
    );
  }
}

class _FullWidthModuleCard extends StatelessWidget {
  final IconData icon;
  final Color iconColor;
  final String title;
  final String subtitle;
  final VoidCallback onTap;

  const _FullWidthModuleCard({
    required this.icon,
    required this.iconColor,
    required this.title,
    required this.subtitle,
    required this.onTap,
  });

  @override
  Widget build(BuildContext context) {
    final isDark = Theme.of(context).brightness == Brightness.dark;
    final cardColor = isDark ? AppColors.darkSurface : AppColors.surface;
    final borderColor = isDark ? AppColors.darkCardBorder : AppColors.cardBorder;

    return GestureDetector(
      onTap: onTap,
      child: Container(
        padding: const EdgeInsets.symmetric(horizontal: 16, vertical: 14),
        decoration: BoxDecoration(
          color: cardColor,
          borderRadius: BorderRadius.circular(16),
          border: Border.all(color: borderColor),
        ),
        child: Row(
          children: [
            _IconChip(icon: icon, color: iconColor),
            const SizedBox(width: 14),
            Expanded(
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Text(
                    title,
                    style: GoogleFonts.poppins(
                      fontSize: 13.5,
                      fontWeight: FontWeight.w700,
                      color: isDark ? AppColors.darkTextPrimary : AppColors.textPrimary,
                    ),
                  ),
                  const SizedBox(height: 2),
                  Text(
                    subtitle,
                    style: GoogleFonts.workSans(
                      fontSize: 11.5,
                      color: isDark ? AppColors.darkTextMuted : AppColors.textMuted,
                    ),
                  ),
                ],
              ),
            ),
            Icon(
              Icons.chevron_right_rounded,
              color: isDark ? AppColors.darkTextMuted : AppColors.textMuted,
              size: 20,
            ),
          ],
        ),
      ),
    );
  }
}

class _IconChip extends StatelessWidget {
  final IconData icon;
  final Color color;

  const _IconChip({required this.icon, required this.color});

  @override
  Widget build(BuildContext context) {
    return Container(
      width: 38,
      height: 38,
      decoration: BoxDecoration(
        color: color.withValues(alpha: 0.14),
        borderRadius: BorderRadius.circular(10),
      ),
      child: Icon(icon, color: color, size: 20),
    );
  }
}
