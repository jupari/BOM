import 'package:flutter/material.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:go_router/go_router.dart';
import 'package:intl/intl.dart';
import '../../../auth/presentation/auth_cubit.dart';
import '../../../expenses/data/expenses_repository.dart';
import '../../../../core/models/report_model.dart';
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
    setState(() {
      _loadReports();
    });
    await _reportsFuture;
  }

  Future<void> _handleNewExpense(List<ReportModel> reports) async {
    final draftReports =
        reports.where((r) => r.status == 'Draft').toList();

    if (draftReports.isEmpty) {
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(
          content: Text(
            'No tienes reportes asignados disponibles. Contacta a tu administrador.',
          ),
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
      builder: (context) {
        return SafeArea(
          child: Column(
            mainAxisSize: MainAxisSize.min,
            children: [
              const Padding(
                padding: EdgeInsets.all(16),
                child: Text(
                  'Selecciona el reporte',
                  style: TextStyle(fontWeight: FontWeight.bold, fontSize: 16),
                ),
              ),
              ...draftReports.map(
                (report) => ListTile(
                  title: Text(report.title),
                  subtitle: Text(
                    DateFormat('MMMM yyyy', 'es_CO').format(report.periodMonth),
                  ),
                  onTap: () => Navigator.pop(context, report),
                ),
              ),
            ],
          ),
        );
      },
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
          return Scaffold(
            body: Center(
              child: CircularProgressIndicator(
                valueColor: AlwaysStoppedAnimation<Color>(
                  Theme.of(context).colorScheme.primary,
                ),
              ),
            ),
          );
        }

        final user = state.user;

        return Scaffold(
          appBar: AppBar(
            title: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                const Text('Inicio'),
                Text(
                  user.name,
                  style: const TextStyle(
                    fontSize: 12,
                    fontWeight: FontWeight.w400,
                  ),
                ),
              ],
            ),
            actions: [
              IconButton(
                icon: const Icon(Icons.sync),
                onPressed: _handleRefresh,
                tooltip: 'Sincronizar',
              ),
              IconButton(
                icon: const Icon(Icons.logout),
                onPressed: () {
                  context.read<AuthCubit>().logout();
                  context.goNamed('login');
                },
                tooltip: 'Cerrar sesión',
              ),
            ],
          ),
          body: RefreshIndicator(
            onRefresh: _handleRefresh,
            displacement: 40,
            child: FutureBuilder<List<ReportModel>>(
              future: _reportsFuture,
              builder: (context, snapshot) {
                if (snapshot.connectionState == ConnectionState.waiting) {
                  return ListView.builder(
                    itemCount: 3,
                    itemBuilder: (context, index) =>
                        const SizedBox(height: 140, child: ReportCardSkeleton()),
                  );
                }

                if (snapshot.hasError) {
                  return Center(
                    child: Column(
                      mainAxisAlignment: MainAxisAlignment.center,
                      children: [
                        Icon(
                          Icons.error_outline,
                          size: 48,
                          color: Theme.of(context).colorScheme.error,
                        ),
                        const SizedBox(height: 16),
                        Text(
                          'Error al cargar reportes',
                          style: Theme.of(context).textTheme.titleMedium,
                        ),
                        const SizedBox(height: 8),
                        Text(
                          'Desliza hacia abajo para reintentar',
                          style: Theme.of(context).textTheme.bodySmall,
                        ),
                      ],
                    ),
                  );
                }

                final reports = snapshot.data ?? [];

                if (reports.isEmpty) {
                  return Center(
                    child: Column(
                      mainAxisAlignment: MainAxisAlignment.center,
                      children: [
                        Icon(
                          Icons.receipt_long,
                          size: 64,
                          color: Colors.grey[400],
                        ),
                        const SizedBox(height: 16),
                        Text(
                          'Aún no tienes reportes asignados',
                          style: Theme.of(context).textTheme.titleMedium,
                        ),
                        const SizedBox(height: 8),
                        Text(
                          'Tu administrador debe asignarte un reporte para que puedas registrar gastos',
                          textAlign: TextAlign.center,
                          style: Theme.of(context).textTheme.bodySmall,
                        ),
                      ],
                    ),
                  );
                }

                final activeReports =
                    reports.where((r) => r.status == 'Draft').toList();
                final historyReports =
                    reports.where((r) => r.status != 'Draft').toList();

                return ListView(
                  children: [
                    if (activeReports.isNotEmpty) ...[
                      const _SectionHeader('Reportes Activos'),
                      ...activeReports.map(
                        (report) => ReportCard(
                          report: report,
                          onTap: () async {
                            await context.pushNamed('report-detail',
                                extra: report);
                            if (mounted) _handleRefresh();
                          },
                        ),
                      ),
                    ],
                    if (historyReports.isNotEmpty) ...[
                      const _SectionHeader('Histórico'),
                      ...historyReports.map(
                        (report) => ReportCard(
                          report: report,
                          onTap: () async {
                            await context.pushNamed('report-detail',
                                extra: report);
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
          floatingActionButton: FloatingActionButton.extended(
            onPressed: () async {
              final reports = await _reportsFuture;
              if (!mounted) return;
              await _handleNewExpense(reports);
              if (mounted) _handleRefresh();
            },
            icon: const Icon(Icons.add),
            label: const Text('Nuevo Gasto'),
            tooltip: 'Registrar nuevo gasto',
          ),
        );
      },
    );
  }
}

class _SectionHeader extends StatelessWidget {
  final String title;
  const _SectionHeader(this.title);

  @override
  Widget build(BuildContext context) {
    return Padding(
      padding: const EdgeInsets.fromLTRB(16, 16, 16, 4),
      child: Text(
        title,
        style: Theme.of(context).textTheme.labelLarge?.copyWith(
              color: Theme.of(context).colorScheme.primary,
              fontWeight: FontWeight.bold,
            ),
      ),
    );
  }
}
