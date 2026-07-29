import 'dart:convert';
import 'package:dio/dio.dart';
import 'package:flutter/foundation.dart';
import '../storage/secure_storage_service.dart';

class DioClient {
  late final Dio _dio;
  final SecureStorageService _secureStorage;

  // Emulador Android: 10.0.2.2 | Dispositivo físico: IP local de tu PC (ipconfig)
  static const String _baseUrl = 'http://192.168.1.6:5216/api';
  // static const String _baseUrl = 'http://192.168.1.37:5216/api';
  static const int _timeout = 30000;

  DioClient({required SecureStorageService secureStorage})
      : _secureStorage = secureStorage {
    _dio = Dio(
      BaseOptions(
        baseUrl: _baseUrl,
        connectTimeout: const Duration(milliseconds: _timeout),
        receiveTimeout: const Duration(milliseconds: _timeout),
        sendTimeout: const Duration(milliseconds: _timeout),
        headers: {
          'Content-Type': 'application/json',
          'Accept': 'application/json',
        },
      ),
    );

    // Add interceptors
    _dio.interceptors.add(AuthInterceptor(_secureStorage, _dio, _baseUrl));
    _dio.interceptors.add(LoggingInterceptor());
  }

  Dio get dio => _dio;

  Future<T> get<T>(
    String path, {
    Map<String, dynamic>? queryParameters,
    Options? options,
    CancelToken? cancelToken,
    ProgressCallback? onReceiveProgress,
  }) async {
    final response = await _dio.get<T>(
      path,
      queryParameters: queryParameters,
      options: options,
      cancelToken: cancelToken,
      onReceiveProgress: onReceiveProgress,
    );
    return response.data ?? {} as T;
  }

  Future<T> post<T>(
    String path, {
    dynamic data,
    Map<String, dynamic>? queryParameters,
    Options? options,
    CancelToken? cancelToken,
    ProgressCallback? onSendProgress,
    ProgressCallback? onReceiveProgress,
  }) async {
    final response = await _dio.post<T>(
      path,
      data: data,
      queryParameters: queryParameters,
      options: options,
      cancelToken: cancelToken,
      onSendProgress: onSendProgress,
      onReceiveProgress: onReceiveProgress,
    );
    return response.data ?? {} as T;
  }

  Future<T> put<T>(
    String path, {
    dynamic data,
    Map<String, dynamic>? queryParameters,
    Options? options,
    CancelToken? cancelToken,
  }) async {
    final response = await _dio.put<T>(
      path,
      data: data,
      queryParameters: queryParameters,
      options: options,
      cancelToken: cancelToken,
    );
    return response.data ?? {} as T;
  }

  Future<T> patch<T>(
    String path, {
    dynamic data,
    Map<String, dynamic>? queryParameters,
    Options? options,
    CancelToken? cancelToken,
  }) async {
    final response = await _dio.patch<T>(
      path,
      data: data,
      queryParameters: queryParameters,
      options: options,
      cancelToken: cancelToken,
    );
    return response.data ?? {} as T;
  }

  Future<T> delete<T>(
    String path, {
    Map<String, dynamic>? queryParameters,
    Options? options,
    CancelToken? cancelToken,
  }) async {
    final response = await _dio.delete<T>(
      path,
      queryParameters: queryParameters,
      options: options,
      cancelToken: cancelToken,
    );
    return response.data ?? {} as T;
  }
}

class AuthInterceptor extends Interceptor {
  final SecureStorageService _secureStorage;
  final Dio _dio;
  final String _baseUrl;
  Future<bool>? _refreshing;

  AuthInterceptor(this._secureStorage, this._dio, this._baseUrl);

  @override
  Future<void> onRequest(
    RequestOptions options,
    RequestInterceptorHandler handler,
  ) async {
    final token = await _secureStorage.getToken();
    if (token != null) {
      options.headers['Authorization'] = 'Bearer $token';
    }
    return handler.next(options);
  }

  @override
  Future<void> onError(
    DioException err,
    ErrorInterceptorHandler handler,
  ) async {
    final path = err.requestOptions.path;
    final isAuthEndpoint = path.contains('/auth/login') ||
        path.contains('/auth/refresh') ||
        path.contains('/auth/register') ||
        path.contains('/auth/verify-2fa');

    if (err.response?.statusCode == 401 && !isAuthEndpoint) {
      final refreshed = await _refreshAndRetry();
      if (refreshed) {
        try {
          final response = await _dio.fetch(err.requestOptions);
          return handler.resolve(response);
        } catch (_) {
          // Falls through to propagate the original error below.
        }
      } else {
        await _secureStorage.clearAll();
      }
    }
    return handler.next(err);
  }

  // Coalesce concurrent 401s into a single refresh call.
  Future<bool> _refreshAndRetry() {
    _refreshing ??= _doRefresh().whenComplete(() => _refreshing = null);
    return _refreshing!;
  }

  Future<bool> _doRefresh() async {
    try {
      final refreshToken = await _secureStorage.getRefreshToken();
      if (refreshToken == null) return false;

      final refreshDio = Dio(BaseOptions(baseUrl: _baseUrl));
      final response = await refreshDio.post<Map<String, dynamic>>(
        '/auth/refresh',
        data: {'refreshToken': refreshToken},
      );

      final data = response.data;
      if (data == null) return false;

      await _secureStorage.setToken(data['accessToken'] as String);
      await _secureStorage.setRefreshToken(data['refreshToken'] as String);
      await _secureStorage.setUser(jsonEncode(data));
      return true;
    } catch (_) {
      return false;
    }
  }
}

class LoggingInterceptor extends Interceptor {
  @override
  Future<void> onRequest(
    RequestOptions options,
    RequestInterceptorHandler handler,
  ) async {
    if (kDebugMode) {
      debugPrint('🔵 [REQUEST] ${options.method} ${options.path}');
      debugPrint('Headers: ${_redactedHeaders(options.headers)}');
      if (options.data != null) {
        debugPrint('Body: ${_describeBody(options.data)}');
      }
    }
    return handler.next(options);
  }

  @override
  Future<void> onResponse(
    Response response,
    ResponseInterceptorHandler handler,
  ) async {
    if (kDebugMode) {
      debugPrint('🟢 [RESPONSE] ${response.statusCode} ${response.requestOptions.path}');
      debugPrint('Response Body: ${_describeBody(response.data)}');
    }
    return handler.next(response);
  }

  @override
  Future<void> onError(
    DioException err,
    ErrorInterceptorHandler handler,
  ) async {
    if (kDebugMode) {
      debugPrint('🔴 [ERROR] ${err.message}');
      debugPrint('Error Status: ${err.response?.statusCode}');
      debugPrint('Error Body: ${_describeBody(err.response?.data)}');
    }
    return handler.next(err);
  }

  // Never print the Authorization header — it's a live Bearer JWT.
  Map<String, dynamic> _redactedHeaders(Map<String, dynamic> headers) {
    return {
      for (final entry in headers.entries)
        entry.key: entry.key.toLowerCase() == 'authorization' ? '<redacted>' : entry.value,
    };
  }

  // Multipart bodies (receipt photos, OCR uploads) can be hundreds of KB of
  // base64-ish bytes and full receipt text — never dump those to the console.
  String _describeBody(dynamic data) {
    if (data == null) return 'null';
    if (data is FormData) {
      final fileNames = data.files.map((f) => f.value.filename ?? 'file').join(', ');
      return 'FormData(fields: ${data.fields.length}, files: [$fileNames])';
    }
    return data.toString();
  }
}
