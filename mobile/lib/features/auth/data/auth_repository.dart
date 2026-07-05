import 'dart:convert';
import 'package:dio/dio.dart';
import '../../../core/models/user_model.dart';
import '../../../core/network/dio_client.dart';
import '../../../core/storage/secure_storage_service.dart';

class AuthRepository {
  final DioClient _dioClient;
  final SecureStorageService _secureStorage;

  AuthRepository({
    required DioClient dioClient,
    required SecureStorageService secureStorage,
  })  : _dioClient = dioClient,
        _secureStorage = secureStorage;

  Future<UserModel> login({
    required String email,
    required String password,
  }) async {
    try {
      final response = await _dioClient.post<Map<String, dynamic>>(
        '/auth/login',
        data: {
          'email': email,
          'password': password,
        },
      );

      final token = response['accessToken'] as String;
      final refreshToken = response['refreshToken'] as String;

      // Parse and save user
      final user = UserModel.fromJson(response);
      await _secureStorage.setToken(token);
      await _secureStorage.setRefreshToken(refreshToken);
      await _secureStorage.setUser(jsonEncode(response));

      return user;
    } on DioException catch (e) {
      throw _handleDioException(e);
    }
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

      final response = await _dioClient.post<Map<String, dynamic>>(
        '/auth/refresh',
        data: {'refreshToken': refreshToken},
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
