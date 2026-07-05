import 'package:flutter/material.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:go_router/go_router.dart';
import '../surveys_cubit.dart';
import '../../../../core/models/survey_model.dart';
import '../../../../core/widgets/main_menu_back_button.dart';

class SurveysPage extends StatefulWidget {
  const SurveysPage({super.key});

  @override
  State<SurveysPage> createState() => _SurveysPageState();
}

class _SurveysPageState extends State<SurveysPage> {
  late SurveysCubit _cubit;

  @override
  void didChangeDependencies() {
    super.didChangeDependencies();
    _cubit = context.read<SurveysCubit>();
  }

  @override
  void initState() {
    super.initState();
    WidgetsBinding.instance.addPostFrameCallback((_) => _cubit.loadSurveys());
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        leading: const MainMenuBackButton(),
        title: const Text('Encuestas'),
      ),
      body: BlocBuilder<SurveysCubit, SurveysState>(
        builder: (context, state) {
          if (state is SurveysLoading || state is SurveysInitial) {
            return const Center(child: CircularProgressIndicator());
          }
          if (state is SurveysError) {
            return Center(
              child: Column(
                mainAxisAlignment: MainAxisAlignment.center,
                children: [
                  Text(state.message),
                  ElevatedButton(
                      onPressed: _cubit.loadSurveys,
                      child: const Text('Reintentar')),
                ],
              ),
            );
          }
          final surveys =
              state is SurveysLoaded ? state.surveys : <SurveyModel>[];
          return RefreshIndicator(
            onRefresh: _cubit.loadSurveys,
            child: surveys.isEmpty
                ? const Center(child: Text('No hay encuestas activas'))
                : ListView.builder(
                    itemCount: surveys.length,
                    itemBuilder: (_, i) => _SurveyCard(survey: surveys[i]),
                  ),
          );
        },
      ),
    );
  }
}

class _SurveyCard extends StatelessWidget {
  final SurveyModel survey;
  const _SurveyCard({required this.survey});

  @override
  Widget build(BuildContext context) {
    return Card(
      margin: const EdgeInsets.symmetric(horizontal: 12, vertical: 6),
      child: ListTile(
        leading: Container(
          padding: const EdgeInsets.all(8),
          decoration: BoxDecoration(
            color: Colors.red.withValues(alpha: 0.1),
            borderRadius: BorderRadius.circular(8),
          ),
          child: const Icon(Icons.assignment, color: Colors.red),
        ),
        title: Text(survey.title,
            style: const TextStyle(fontWeight: FontWeight.w600)),
        subtitle: survey.description != null ? Text(survey.description!) : null,
        trailing: Column(
          mainAxisAlignment: MainAxisAlignment.center,
          children: [
            Text('${survey.questions.length}',
                style: const TextStyle(
                    fontSize: 18, fontWeight: FontWeight.bold)),
            const Text('preguntas', style: TextStyle(fontSize: 10)),
          ],
        ),
        onTap: () => context.pushNamed('survey-detail',
            pathParameters: {'id': survey.id}),
      ),
    );
  }
}
