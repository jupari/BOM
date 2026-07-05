import 'package:flutter/material.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:go_router/go_router.dart';
import '../../../auth/presentation/auth_cubit.dart';
import '../../../../core/models/user_model.dart';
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
          appBar: AppBar(
            title: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                const Text('Fuerza de Campo'),
                Text(userName,
                    style: const TextStyle(
                        fontSize: 12, fontWeight: FontWeight.w400)),
              ],
            ),
            actions: [
              IconButton(
                icon: const Icon(Icons.logout),
                tooltip: 'Cerrar sesión',
                onPressed: () {
                  context.read<AuthCubit>().logout();
                  context.goNamed('login');
                },
              ),
            ],
          ),
          body: ListView(
            padding: const EdgeInsets.all(16),
            children: [
              if (userRole == 'FieldAgent') const FieldSessionCard(),
              if (enabledModules.contains('Visits') ||
                  enabledModules.contains('Customers')) ...[
                _SectionTitle('Gestión de Visitas'),
                if (enabledModules.contains('Visits'))
                  _MenuCard(
                    icon: Icons.map,
                    title: 'Mis Visitas',
                    subtitle: 'Check-in y seguimiento de visitas',
                    color: Colors.orange,
                    onTap: () => context.goNamed('visits'),
                  ),
                if (enabledModules.contains('Customers'))
                  _MenuCard(
                    icon: Icons.people,
                    title: 'Clientes',
                    subtitle: 'Consulta tu cartera de clientes',
                    color: Colors.teal,
                    onTap: () => context.goNamed('customers'),
                  ),
                if (enabledModules.contains('Visits'))
                  _MenuCard(
                    icon: Icons.alt_route,
                    title: 'Ruta del día',
                    subtitle: 'Ruta optimizada de clientes',
                    color: Colors.cyan,
                    onTap: () => context.goNamed('route-suggestion'),
                  ),
                const SizedBox(height: 8),
              ],
              if (enabledModules.contains('Orders') ||
                  enabledModules.contains('Portfolio') ||
                  enabledModules.contains('Surveys')) ...[
                _SectionTitle('Operaciones de Campo'),
                if (enabledModules.contains('Orders'))
                  _MenuCard(
                    icon: Icons.shopping_cart,
                    title: 'Toma de Pedidos',
                    subtitle: 'Registra pedidos de clientes',
                    color: Colors.green,
                    onTap: () => context.goNamed('orders'),
                  ),
                if (enabledModules.contains('Portfolio'))
                  _MenuCard(
                    icon: Icons.account_balance_wallet,
                    title: 'Pago de Cartera',
                    subtitle: 'Registra abonos de clientes',
                    color: Colors.purple,
                    onTap: () => context.goNamed('portfolio'),
                  ),
                if (enabledModules.contains('Surveys'))
                  _MenuCard(
                    icon: Icons.assignment,
                    title: 'Encuestas',
                    subtitle: 'Completa encuestas de visita',
                    color: Colors.red,
                    onTap: () => context.goNamed('surveys'),
                  ),
                const SizedBox(height: 8),
              ],
              if (enabledModules.contains('Expenses')) ...[
                _SectionTitle('Gastos'),
                _MenuCard(
                  icon: Icons.receipt_long,
                  title: 'Legalización de Gastos',
                  subtitle: 'Registra y gestiona tus gastos',
                  color: Colors.blue,
                  onTap: () => context.goNamed('home'),
                ),
              ],
              if (isAdmin && enabledModules.contains('Products')) ...[
                const SizedBox(height: 8),
                _SectionTitle('Administración'),
                _MenuCard(
                  icon: Icons.inventory_2,
                  title: 'Catálogo de Productos',
                  subtitle: 'Consulta el catálogo de productos',
                  color: Colors.indigo,
                  onTap: () => context.goNamed('products'),
                ),
              ],
            ],
          ),
        );
      },
    );
  }
}

class _SectionTitle extends StatelessWidget {
  final String title;
  const _SectionTitle(this.title);

  @override
  Widget build(BuildContext context) {
    return Padding(
      padding: const EdgeInsets.symmetric(vertical: 8),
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

class _MenuCard extends StatelessWidget {
  final IconData icon;
  final String title;
  final String subtitle;
  final Color color;
  final VoidCallback onTap;

  const _MenuCard({
    required this.icon,
    required this.title,
    required this.subtitle,
    required this.color,
    required this.onTap,
  });

  @override
  Widget build(BuildContext context) {
    return Card(
      margin: const EdgeInsets.only(bottom: 8),
      child: ListTile(
        leading: Container(
          padding: const EdgeInsets.all(8),
          decoration: BoxDecoration(
            color: color.withValues(alpha: 0.1),
            borderRadius: BorderRadius.circular(8),
          ),
          child: Icon(icon, color: color),
        ),
        title: Text(title, style: const TextStyle(fontWeight: FontWeight.w600)),
        subtitle: Text(subtitle),
        trailing: const Icon(Icons.chevron_right),
        onTap: onTap,
      ),
    );
  }
}
