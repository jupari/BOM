import 'package:flutter/material.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:intl/intl.dart';
import '../field_session_cubit.dart';

class FieldSessionCard extends StatefulWidget {
  const FieldSessionCard({super.key});

  @override
  State<FieldSessionCard> createState() => _FieldSessionCardState();
}

class _FieldSessionCardState extends State<FieldSessionCard> {
  @override
  void initState() {
    super.initState();
    context.read<FieldSessionCubit>().checkCurrent();
  }

  @override
  Widget build(BuildContext context) {
    return BlocConsumer<FieldSessionCubit, FieldSessionState>(
      listener: (context, state) {
        if (state is FieldSessionError) {
          ScaffoldMessenger.of(context).showSnackBar(
            SnackBar(content: Text(state.message)),
          );
        }
      },
      builder: (context, state) {
        final loading = state is FieldSessionLoading;
        final active = state is FieldSessionActive;

        return Card(
          margin: const EdgeInsets.only(bottom: 16),
          color: active ? Colors.green.shade50 : null,
          child: Padding(
            padding: const EdgeInsets.all(16),
            child: Row(
              children: [
                CircleAvatar(
                  backgroundColor: active
                      ? Colors.green.withValues(alpha: 0.15)
                      : Theme.of(context).colorScheme.primary.withValues(alpha: 0.1),
                  child: Icon(
                    active ? Icons.play_circle_fill : Icons.pause_circle_filled,
                    color: active ? Colors.green : Theme.of(context).colorScheme.primary,
                  ),
                ),
                const SizedBox(width: 12),
                Expanded(
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      Text(
                        active ? 'Jornada en curso' : 'Sin jornada activa',
                        style: const TextStyle(fontWeight: FontWeight.w600),
                      ),
                      if (active)
                        Text(
                          'Desde ${DateFormat('HH:mm').format(state.session.startedAt.toLocal())}',
                          style: TextStyle(
                              fontSize: 12, color: Theme.of(context).colorScheme.outline),
                        )
                      else
                        Text(
                          'Regístrate al iniciar tu recorrido',
                          style: TextStyle(
                              fontSize: 12, color: Theme.of(context).colorScheme.outline),
                        ),
                    ],
                  ),
                ),
                if (loading)
                  const SizedBox(
                    height: 20,
                    width: 20,
                    child: CircularProgressIndicator(strokeWidth: 2),
                  )
                else
                  FilledButton(
                    onPressed: active
                        ? () => context.read<FieldSessionCubit>().endSession()
                        : () => context.read<FieldSessionCubit>().startSession(),
                    style: FilledButton.styleFrom(
                      backgroundColor: active ? Colors.red : Colors.green,
                    ),
                    child: Text(active ? 'Cerrar jornada' : 'Iniciar jornada'),
                  ),
              ],
            ),
          ),
        );
      },
    );
  }
}
