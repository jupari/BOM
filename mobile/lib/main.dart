import 'package:flutter/material.dart';
import 'package:flutter_localizations/flutter_localizations.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:hive_flutter/hive_flutter.dart';
import 'package:intl/date_symbol_data_local.dart';
import 'core/network/dio_client.dart';
import 'core/router/app_router.dart';
import 'core/storage/secure_storage_service.dart';
import 'core/theme/app_theme.dart';
import 'features/auth/data/auth_repository.dart';
import 'features/auth/presentation/auth_cubit.dart';
import 'features/expenses/data/expenses_repository.dart';
import 'features/customers/data/customers_repository.dart';
import 'features/customers/presentation/customers_cubit.dart';
import 'features/products/data/products_repository.dart';
import 'features/products/presentation/products_cubit.dart';
import 'features/visits/data/visits_repository.dart';
import 'features/visits/presentation/visits_cubit.dart';
import 'features/orders/data/orders_repository.dart';
import 'features/orders/presentation/orders_cubit.dart';
import 'features/portfolio/data/portfolio_repository.dart';
import 'features/portfolio/presentation/portfolio_cubit.dart';
import 'features/surveys/data/surveys_repository.dart';
import 'features/surveys/presentation/surveys_cubit.dart';
import 'features/ai/data/ai_repository.dart';
import 'features/categories/data/categories_repository.dart';
import 'features/categories/presentation/categories_cubit.dart';
import 'features/field_session/data/field_session_repository.dart';
import 'features/field_session/presentation/field_session_cubit.dart';
import 'core/services/location_tracking_service.dart';

void main() async {
  await Hive.initFlutter();
  await initializeDateFormatting('es_ES');
  await ServiceLocator.setup();
  runApp(const MyApp());
}

class MyApp extends StatelessWidget {
  const MyApp({super.key});

  @override
  Widget build(BuildContext context) {
    return MultiRepositoryProvider(
      providers: [
        RepositoryProvider<AuthRepository>(
          create: (_) => AuthRepository(
            dioClient: ServiceLocator.dioClient,
            secureStorage: ServiceLocator.secureStorage,
          ),
        ),
        RepositoryProvider<ExpensesRepository>(
          create: (_) =>
              ExpensesRepository(dioClient: ServiceLocator.dioClient),
        ),
        RepositoryProvider<CustomersRepository>(
          create: (_) =>
              CustomersRepository(dioClient: ServiceLocator.dioClient),
        ),
        RepositoryProvider<ProductsRepository>(
          create: (_) =>
              ProductsRepository(dioClient: ServiceLocator.dioClient),
        ),
        RepositoryProvider<VisitsRepository>(
          create: (_) =>
              VisitsRepository(dioClient: ServiceLocator.dioClient),
        ),
        RepositoryProvider<OrdersRepository>(
          create: (_) =>
              OrdersRepository(dioClient: ServiceLocator.dioClient),
        ),
        RepositoryProvider<PortfolioRepository>(
          create: (_) =>
              PortfolioRepository(ServiceLocator.dioClient),
        ),
        RepositoryProvider<SurveysRepository>(
          create: (_) =>
              SurveysRepository(ServiceLocator.dioClient),
        ),
        RepositoryProvider<AiRepository>(
          create: (_) =>
              AiRepository(ServiceLocator.dioClient),
        ),
        RepositoryProvider<CategoriesRepository>(
          create: (_) =>
              CategoriesRepository(dioClient: ServiceLocator.dioClient),
        ),
        RepositoryProvider<FieldSessionRepository>(
          create: (_) =>
              FieldSessionRepository(dioClient: ServiceLocator.dioClient),
        ),
      ],
      child: MultiBlocProvider(
        providers: [
          BlocProvider<AuthCubit>(
            create: (context) =>
                AuthCubit(authRepository: context.read<AuthRepository>()),
          ),
          BlocProvider<CustomersCubit>(
            create: (context) => CustomersCubit(
                repository: context.read<CustomersRepository>()),
          ),
          BlocProvider<ProductsCubit>(
            create: (context) =>
                ProductsCubit(repository: context.read<ProductsRepository>()),
          ),
          BlocProvider<VisitsCubit>(
            create: (context) =>
                VisitsCubit(repository: context.read<VisitsRepository>()),
          ),
          BlocProvider<OrdersCubit>(
            create: (context) =>
                OrdersCubit(repository: context.read<OrdersRepository>()),
          ),
          BlocProvider<PortfolioCubit>(
            create: (context) =>
                PortfolioCubit(context.read<PortfolioRepository>()),
          ),
          BlocProvider<SurveysCubit>(
            create: (context) =>
                SurveysCubit(context.read<SurveysRepository>()),
          ),
          BlocProvider<CategoriesCubit>(
            create: (context) =>
                CategoriesCubit(repository: context.read<CategoriesRepository>()),
          ),
          BlocProvider<FieldSessionCubit>(
            create: (context) => FieldSessionCubit(
              repository: context.read<FieldSessionRepository>(),
              trackingService: LocationTrackingService(
                repository: context.read<FieldSessionRepository>(),
              ),
            ),
          ),
        ],
        child: MaterialApp.router(
          title: 'BOM',
          theme: AppTheme.lightTheme,
          darkTheme: AppTheme.darkTheme,
          themeMode: ThemeMode.system,
          routerConfig: AppRouter.router,
          localizationsDelegates: const [
            GlobalMaterialLocalizations.delegate,
            GlobalWidgetsLocalizations.delegate,
            GlobalCupertinoLocalizations.delegate,
          ],
          supportedLocales: const [
            Locale('es', 'CO'),
            Locale('es'),
          ],
          locale: const Locale('es', 'CO'),
        ),
      ),
    );
  }
}

// Service Locator - Future: use get_it package
class ServiceLocator {
  static late final SecureStorageService _secureStorage;
  static late final DioClient _dioClient;

  static Future<void> setup() async {
    _secureStorage = SecureStorageService();
    _dioClient = DioClient(secureStorage: _secureStorage);
  }

  static SecureStorageService get secureStorage => _secureStorage;
  static DioClient get dioClient => _dioClient;
}
