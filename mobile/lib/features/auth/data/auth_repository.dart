import 'dart:convert';
import 'package:dio/dio.dart';
import '../../../core/models/user_model.dart';
import '../../../core/network/dio_client.dart';
import '../../../core/storage/secure_storage_service.dart';

class LoginResult {
  final UserModel? user;
  final String? challengeId;
  final String? email;
  final bool mustChangePassword;

  const LoginResult({
    this.user,
    this.challengeId,
    this.email,
    this.mustChangePassword = false,
  });

  bool get requiresTwoFactor => challengeId != null;
}

class AuthRepository {
  final DioClient _dioClient;
  final SecureStorageService _secureStorage;

  AuthRepository({
    required DioClient dioClient,
    required SecureStorageService secureStorage,
  })  : _dioClient = dioClient,
        _secureStorage = secureStorage;

  Future<LoginResult> login({
    required String email,
    required String password,
  }) async {
    try {
      final deviceId = await _secureStorage.getOrCreateDeviceId();

      final response = await _dioClient.post<Map<String, dynamic>>(
        '/auth/login',
        data: {
          'email': email,
          'password': password,
          'deviceId': deviceId,
          'clientType': 'mobile',
        },
      );

      if (response['requiresTwoFactor'] == true) {
        return LoginResult(
          challengeId: response['challengeId'] as String,
          email: response['email'] as String?,
        );
      }

      return await _persistAuthResponse(response);
    } on DioException catch (e) {
      throw _handleDioException(e);
    }
  }

  Future<LoginResult> verifyTwoFactor({
    required String challengeId,
    required String code,
  }) async {
    try {
      final deviceId = await _secureStorage.getOrCreateDeviceId();

      final response = await _dioClient.post<Map<String, dynamic>>(
        '/auth/verify-2fa',
        data: {
          'challengeId': challengeId,
          'code': code,
          'deviceId': deviceId,
        },
      );

      return await _persistAuthResponse(response);
    } on DioException catch (e) {
      throw _handleDioException(e);
    }
  }

  Future<void> changePassword({
    required String currentPassword,
    required String newPassword,
  }) async {
    try {
      await _dioClient.post<void>(
        '/auth/change-password',
        data: {
          'currentPassword': currentPassword,
          'newPassword': newPassword,
        },
      );
    } on DioException catch (e) {
      throw _handleDioException(e);
    }
  }

  Future<LoginResult> _persistAuthResponse(Map<String, dynamic> response) async {
    final token = response['accessToken'] as String;
    final refreshToken = response['refreshToken'] as String;

    final user = UserModel.fromJson(response);
    await _secureStorage.setToken(token);
    await _secureStorage.setRefreshToken(refreshToken);
    await _secureStorage.setUser(jsonEncode(response));

    return LoginResult(
      user: user,
      mustChangePassword: response['mustChangePassword'] == true,
    );
  }

  Future<UserModel?> getStoredUser() async {
    try {
      final token = await _secureStorage.getToken();
      final userJson = await _secureStorage.getUser();

      if (token == null || userJson == null) {
        return null;
      }

      // El backend no expone /auth/me: la sesión se restaura localmente
      // a partir del JWT guardado, sin requerir una llamada de red.
      if (_isJwtExpired(token)) {
        return await _refreshToken();
      }

      return UserModel.fromJson(jsonDecode(userJson) as Map<String, dynamic>);
    } catch (e) {
      return null;
    }
  }

  bool _isJwtExpired(String token) {
    try {
      final parts = token.split('.');
      if (parts.length != 3) return true;

      final payload = utf8.decode(base64Url.decode(base64Url.normalize(parts[1])));
      final claims = jsonDecode(payload) as Map<String, dynamic>;
      final exp = claims['exp'] as int?;
      if (exp == null) return false;

      final expiresAt = DateTime.fromMillisecondsSinceEpoch(exp * 1000, isUtc: true);
      return DateTime.now().toUtc().isAfter(expiresAt.subtract(const Duration(seconds: 30)));
    } catch (_) {
      return true;
    }
  }

  Future<UserModel?> _refreshToken() async {
    try {
      final refreshToken = await _secureStorage.getRefreshToken();
      if (refreshToken == null) return null;

      final deviceId = await _secureStorage.getOrCreateDeviceId();

      final response = await _dioClient.post<Map<String, dynamic>>(
        '/auth/refresh',
        data: {'refreshToken': refreshToken, 'deviceId': deviceId},
      );

      final newToken = response['accessToken'] as String;
      final newRefreshToken = response['refreshToken'] as String;

      await _secureStorage.setToken(newToken);
      await _secureStorage.setRefreshToken(newRefreshToken);
      await _secureStorage.setUser(jsonEncode(response));

      return UserModel.fromJson(response);
    } catch (e) {
      await logout();
      return null;
    }
  }

  Future<void> logout() async {
    try {
      await _dioClient.post<void>('/auth/logout');
    } catch (e) {
      // Ignore errors during logout
    }
    await _secureStorage.clearAll();
  }

  String _handleDioException(DioException e) {
    if (e.response?.statusCode == 401) {
      return 'Email o contraseña inválidos';
    } else if (e.response?.statusCode == 400) {
      return 'Por favor verifica tus datos';
    } else if (e.type == DioExceptionType.connectionTimeout) {
      return 'Conexión expirada. Intenta de nuevo';
    } else if (e.type == DioExceptionType.unknown) {
      return 'No hay conexión. Intenta de nuevo';
    }
    return 'Error al conectar. Intenta de nuevo';
  }
}
