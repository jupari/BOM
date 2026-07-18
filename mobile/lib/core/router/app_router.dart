import 'package:go_router/go_router.dart';
import '../../features/auth/presentation/pages/splash_page.dart';
import '../../features/auth/presentation/pages/login_page.dart';
import '../../features/auth/presentation/pages/otp_verification_page.dart';
import '../../features/auth/presentation/pages/change_password_page.dart';
import '../../features/home/presentation/pages/home_page.dart';
import '../../features/expenses/presentation/pages/add_expense_page.dart';
import '../../features/field_menu/presentation/pages/field_menu_page.dart';
import '../../features/customers/presentation/pages/customers_page.dart';
import '../../features/products/presentation/pages/products_page.dart';
import '../../features/visits/presentation/pages/visits_page.dart';
import '../../features/visits/presentation/pages/visit_detail_page.dart';
import '../../features/orders/presentation/pages/orders_page.dart';
import '../../features/orders/presentation/pages/cart_page.dart';
import '../../features/orders/presentation/pages/order_detail_page.dart';
import '../models/order_model.dart';
import '../../features/portfolio/presentation/pages/portfolio_page.dart';
import '../../features/surveys/presentation/pages/surveys_page.dart';
import '../../features/surveys/presentation/pages/survey_detail_page.dart';
import '../../features/ai/presentation/route_suggestion_page.dart';
import '../../features/reports/presentation/pages/report_detail_page.dart';
import '../../features/reports/presentation/pages/receipt_viewer_page.dart';
import '../models/report_model.dart';

class AppRouter {
  static final GoRouter router = GoRouter(
    initialLocation: '/splash',
    routes: [
      GoRoute(
        path: '/splash',
        name: 'splash',
        builder: (context, state) => const SplashPage(),
      ),
      GoRoute(
        path: '/login',
        name: 'login',
        builder: (context, state) => const LoginPage(),
      ),
      GoRoute(
        path: '/otp-verification',
        name: 'otp-verification',
        builder: (context, state) {
          final extra = state.extra as Map<String, dynamic>? ?? {};
          return OtpVerificationPage(
            challengeId: extra['challengeId'] as String,
            email: extra['email'] as String? ?? '',
          );
        },
      ),
      GoRoute(
        path: '/change-password',
        name: 'change-password',
        builder: (context, state) => const ChangePasswordPage(),
      ),
      GoRoute(
        path: '/home',
        name: 'home',
        builder: (context, state) => const HomePage(),
      ),
      GoRoute(
        path: '/add-expense',
        name: 'add-expense',
        builder: (context, state) {
          final reportId = state.extra as String?;
          return AddExpensePage(reportId: reportId);
        },
      ),
      GoRoute(
        path: '/report-detail',
        name: 'report-detail',
        builder: (context, state) {
          final report = state.extra as ReportModel;
          return ReportDetailPage(report: report);
        },
      ),
      GoRoute(
        path: '/receipt-viewer',
        name: 'receipt-viewer',
        builder: (context, state) {
          final imageUrl = state.extra as String;
          return ReceiptViewerPage(imageUrl: imageUrl);
        },
      ),
      GoRoute(
        path: '/field-menu',
        name: 'field-menu',
        builder: (context, state) => const FieldMenuPage(),
      ),
      GoRoute(
        path: '/customers',
        name: 'customers',
        builder: (context, state) => const CustomersPage(),
      ),
      GoRoute(
        path: '/products',
        name: 'products',
        builder: (context, state) => const ProductsPage(),
      ),
      GoRoute(
        path: '/visits',
        name: 'visits',
        builder: (context, state) => const VisitsPage(),
      ),
      GoRoute(
        path: '/visits/:id',
        name: 'visit-detail',
        builder: (context, state) {
          final visitId = state.pathParameters['id']!;
          return VisitDetailPage(visitId: visitId);
        },
      ),
      GoRoute(
        path: '/orders',
        name: 'orders',
        builder: (context, state) => const OrdersPage(),
      ),
      GoRoute(
        path: '/orders/cart',
        name: 'orders-cart',
        builder: (context, state) {
          final extra = state.extra as Map<String, dynamic>? ?? {};
          return CartPage(
            customerId: extra['customerId'] as String? ?? '',
            customerName: extra['customerName'] as String? ?? 'Cliente',
            visitId: extra['visitId'] as String?,
            editingOrder: extra['editingOrder'] as OrderModel?,
          );
        },
      ),
      GoRoute(
        path: '/orders/:id',
        name: 'order-detail',
        builder: (context, state) {
          final orderId = state.pathParameters['id']!;
          return OrderDetailPage(orderId: orderId);
        },
      ),
      GoRoute(
        path: '/portfolio',
        name: 'portfolio',
        builder: (context, state) => const PortfolioPage(),
      ),
      GoRoute(
        path: '/surveys',
        name: 'surveys',
        builder: (context, state) => const SurveysPage(),
      ),
      GoRoute(
        path: '/surveys/:id',
        name: 'survey-detail',
        builder: (context, state) {
          final surveyId = state.pathParameters['id']!;
          final extra = state.extra as Map<String, dynamic>? ?? {};
          return SurveyDetailPage(
            surveyId: surveyId,
            customerId: extra['customerId'] as String?,
            visitId: extra['visitId'] as String?,
          );
        },
      ),
      GoRoute(
        path: '/route-suggestion',
        name: 'route-suggestion',
        builder: (context, state) => const RouteSuggestionPage(),
      ),
    ],
  );
}
