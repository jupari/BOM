import 'package:flutter/material.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:go_router/go_router.dart';
import 'package:google_fonts/google_fonts.dart';
import 'package:intl/intl.dart';
import '../../../auth/presentation/auth_cubit.dart';
import '../../../expenses/data/expenses_repository.dart';
import '../../../../core/models/report_model.dart';
import '../../../../core/theme/app_colors.dart';
import '../../../../shared/widgets/report_card.dart';
import '../../../../shared/widgets/skeleton_loader.dart';

class HomePage extends StatefulWidget {
  const HomePage({super.key});

  @override
  State<HomePage> createState() => _HomePageState();
}

class _HomePageState extends State<HomePage> {
  late ExpensesRepository _expensesRepository;
  late Future<List<ReportModel>> _reportsFuture;

  @override
  void initState() {
    super.initState();
    _expensesRepository = context.read<ExpensesRepository>();
    _loadReports();
  }

  void _loadReports() {
    _reportsFuture = _expensesRepository.getMyReports();
  }

  Future<void> _handleRefresh() async {
    setState(() => _loadReports());
    await _reportsFuture;
  }

  Future<void> _handleNewExpense(List<ReportModel> reports) async {
    final draftReports = reports.where((r) => r.status == 'Draft').toList();

    if (draftReports.isEmpty) {
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(
          content: Text('No tienes reportes asignados disponibles. Contacta a tu administrador.'),
          duration: Duration(seconds: 3),
        ),
      );
      return;
    }

    if (draftReports.length == 1) {
      await context.pushNamed('add-expense', extra: draftReports.first.id);
      return;
    }

    final selected = await showModalBottomSheet<ReportModel>(
      context: context,
      builder: (ctx) => SafeArea(
        child: Column(
          mainAxisSize: MainAxisSize.min,
          children: [
            Padding(
              padding: const EdgeInsets.fromLTRB(20, 20, 20, 8),
              child: Text(
                'Selecciona el reporte',
                style: GoogleFonts.poppins(fontWeight: FontWeight.w700, fontSize: 16),
              ),
            ),
            ...draftReports.map(
              (report) => ListTile(
                title: Text(report.title, style: GoogleFonts.poppins(fontWeight: FontWeight.w600, fontSize: 14)),
                subtitle: Text(DateFormat('MMMM yyyy', 'es_CO').format(report.periodMonth)),
                onTap: () => Navigator.pop(ctx, report),
              ),
            ),
            const SizedBox(height: 8),
          ],
        ),
      ),
    );

    if (selected != null && mounted) {
      await context.pushNamed('add-expense', extra: selected.id);
    }
  }

  @override
  Widget build(BuildContext context) {
    return BlocBuilder<AuthCubit, AuthState>(
      builder: (context, state) {
        if (state is! AuthSuccess) {
          return const Scaffold(
            body: Center(child: CircularProgressIndicator()),
          );
        }

        final user = state.user;
        final isDark = Theme.of(context).brightness == Brightness.dark;

        return Scaffold(
          backgroundColor: isDark ? AppColors.darkBackground : AppColors.background,
          floatingActionButton: FloatingActionButton.extended(
            onPressed: () async {
              final reports = await _reportsFuture;
              if (!mounted) return;
              await _handleNewExpense(reports);
              if (mounted) _handleRefresh();
            },
            icon: const Icon(Icons.add_rounded),
            label: Text(
              'Nuevo Gasto',
              style: GoogleFonts.poppins(fontSize: 14, fontWeight: FontWeight.w600),
            ),
            backgroundColor: isDark ? AppColors.goldLight : AppColors.primary,
            foregroundColor: isDark ? AppColors.darkBackground : Colors.white,
          ),
          body: Column(
            children: [
              // ── Forest green header panel ───────────────────────────────
              _KcHomeHeader(
                userName: user.name,
                onRefresh: _handleRefresh,
                onLogout: () {
                  context.read<AuthCubit>().logout();
                  context.goNamed('login');
                },
              ),

              // ── Reports body ────────────────────────────────────────────
              Expanded(
                child: RefreshIndicator(
                  onRefresh: _handleRefresh,
                  color: AppColors.primary,
                  displacement: 20,
                  child: FutureBuilder<List<ReportModel>>(
                    future: _reportsFuture,
                    builder: (context, snapshot) {
                      if (snapshot.connectionState == ConnectionState.waiting) {
                        return ListView.builder(
                          itemCount: 3,
                          itemBuilder: (_, _) => const SizedBox(
                            height: 140,
                            child: ReportCardSkeleton(),
                          ),
                        );
                      }

                      if (snapshot.hasError) {
                        return _ErrorState(onRetry: _handleRefresh);
                      }

                      final reports = snapshot.data ?? [];

                      if (reports.isEmpty) {
                        return const _EmptyState();
                      }

                      final activeReports = reports.where((r) => r.status == 'Draft').toList();
                      final historyReports = reports.where((r) => r.status != 'Draft').toList();

                      return ListView(
                        padding: const EdgeInsets.only(bottom: 100),
                        children: [
                          if (activeReports.isNotEmpty) ...[
                            _SectionHeader('REPORTES ACTIVOS'),
                            ...activeReports.map(
                              (r) => ReportCard(
                                report: r,
                                onTap: () async {
                                  await context.pushNamed('report-detail', extra: r);
                                  if (mounted) _handleRefresh();
                                },
                              ),
                            ),
                          ],
                          if (historyReports.isNotEmpty) ...[
                            _SectionHeader('HISTÓRICO'),
                            ...historyReports.map(
                              (r) => ReportCard(
                                report: r,
                                onTap: () async {
                                  await context.pushNamed('report-detail', extra: r);
                                  if (mounted) _handleRefresh();
                                },
                              ),
                            ),
                          ],
                        ],
                      );
                    },
                  ),
                ),
              ),
            ],
          ),
        );
      },
    );
  }
}

// ── Header ────────────────────────────────────────────────────────────────────

class _KcHomeHeader extends StatelessWidget {
  final String userName;
  final VoidCallback onRefresh;
  final VoidCallback onLogout;

  const _KcHomeHeader({
    required this.userName,
    required this.onRefresh,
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
          bottomLeft: Radius.circular(28),
          bottomRight: Radius.circular(28),
        ),
      ),
      child: SafeArea(
        bottom: false,
        child: Padding(
          padding: const EdgeInsets.fromLTRB(20, 16, 8, 24),
          child: Row(
            crossAxisAlignment: CrossAxisAlignment.center,
            children: [
              Expanded(
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Text(
                      'Inicio',
                      style: GoogleFonts.poppins(
                        fontSize: 20,
                        fontWeight: FontWeight.w700,
                        color: Colors.white,
                      ),
                    ),
                    Text(
                      userName,
                      style: GoogleFonts.workSans(
                        fontSize: 13,
                        color: Colors.white.withValues(alpha: 0.7),
                      ),
                    ),
                  ],
                ),
              ),
              IconButton(
                icon: const Icon(Icons.sync_rounded, color: Colors.white70, size: 22),
                tooltip: 'Sincronizar',
                onPressed: onRefresh,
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

// ── Section header ─────────────────────────────────────────────────────────────

class _SectionHeader extends StatelessWidget {
  final String title;
  const _SectionHeader(this.title);

  @override
  Widget build(BuildContext context) {
    final isDark = Theme.of(context).brightness == Brightness.dark;
    return Padding(
      padding: const EdgeInsets.fromLTRB(16, 20, 16, 8),
      child: Text(
        title,
        style: GoogleFonts.poppins(
          fontSize: 11,
          fontWeight: FontWeight.w700,
          letterSpacing: 1.4,
          color: isDark ? AppColors.darkTextMuted : AppColors.textMuted,
        ),
      ),
    );
  }
}

// ── States ────────────────────────────────────────────────────────────────────

class _EmptyState extends StatelessWidget {
  const _EmptyState();

  @override
  Widget build(BuildContext context) {
    final isDark = Theme.of(context).brightness == Brightness.dark;
    return Center(
      child: Padding(
        padding: const EdgeInsets.all(32),
        child: Column(
          mainAxisAlignment: MainAxisAlignment.center,
          children: [
            Icon(
              Icons.receipt_long_rounded,
              size: 64,
              color: isDark ? AppColors.darkTextMuted : AppColors.textMutedAlt,
            ),
            const SizedBox(height: 16),
            Text(
              'Aún no tienes reportes asignados',
              style: GoogleFonts.poppins(
                fontWeight: FontWeight.w600,
                fontSize: 16,
                color: isDark ? AppColors.darkTextPrimary : AppColors.textPrimary,
              ),
              textAlign: TextAlign.center,
            ),
            const SizedBox(height: 8),
            Text(
              'Tu administrador debe asignarte un reporte para que puedas registrar gastos.',
              textAlign: TextAlign.center,
              style: GoogleFonts.workSans(
                fontSize: 13,
                color: isDark ? AppColors.darkTextMuted : AppColors.textMuted,
              ),
            ),
          ],
        ),
      ),
    );
  }
}

class _ErrorState extends StatelessWidget {
  final VoidCallback onRetry;
  const _ErrorState({required this.onRetry});

  @override
  Widget build(BuildContext context) {
    final isDark = Theme.of(context).brightness == Brightness.dark;
    return Center(
      child: Padding(
        padding: const EdgeInsets.all(32),
        child: Column(
          mainAxisAlignment: MainAxisAlignment.center,
          children: [
            Icon(Icons.error_outline_rounded, size: 48, color: AppColors.error),
            const SizedBox(height: 16),
            Text(
              'Error al cargar reportes',
              style: GoogleFonts.poppins(fontWeight: FontWeight.w600, fontSize: 16),
            ),
            const SizedBox(height: 8),
            Text(
              'Desliza hacia abajo para reintentar',
              style: GoogleFonts.workSans(
                fontSize: 13,
                color: isDark ? AppColors.darkTextMuted : AppColors.textMuted,
              ),
            ),
          ],
        ),
      ),
    );
  }
}
