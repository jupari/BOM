import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:equatable/equatable.dart';
import '../../../core/models/user_model.dart';
import '../data/auth_repository.dart';

// Events
abstract class AuthEvent extends Equatable {
  const AuthEvent();
}

class AuthCheckStatusEvent extends AuthEvent {
  @override
  List<Object?> get props => [];
}

class AuthLoginEvent extends AuthEvent {
  final String email;
  final String password;

  const AuthLoginEvent({required this.email, required this.password});

  @override
  List<Object?> get props => [email, password];
}

class AuthLogoutEvent extends AuthEvent {
  @override
  List<Object?> get props => [];
}

// States
abstract class AuthState extends Equatable {
  const AuthState();
}

class AuthInitial extends AuthState {
  @override
  List<Object?> get props => [];
}

class AuthSplash extends AuthState {
  @override
  List<Object?> get props => [];
}

class AuthLoading extends AuthState {
  @override
  List<Object?> get props => [];
}

class AuthSuccess extends AuthState {
  final UserModel user;

  const AuthSuccess({required this.user});

  @override
  List<Object?> get props => [user];
}

class AuthRequiresTwoFactor extends AuthState {
  final String challengeId;
  final String email;

  const AuthRequiresTwoFactor({required this.challengeId, required this.email});

  @override
  List<Object?> get props => [challengeId, email];
}

class AuthMustChangePassword extends AuthState {
  final UserModel user;

  const AuthMustChangePassword({required this.user});

  @override
  List<Object?> get props => [user];
}

class AuthError extends AuthState {
  final String message;

  const AuthError({required this.message});

  @override
  List<Object?> get props => [message];
}

class AuthUnauthenticated extends AuthState {
  @override
  List<Object?> get props => [];
}

// Cubit
class AuthCubit extends Cubit<AuthState> {
  final AuthRepository _authRepository;

  AuthCubit({required AuthRepository authRepository})
      : _authRepository = authRepository,
        super(AuthSplash());

  Future<void> checkAuthStatus() async {
    emit(AuthSplash());
    await Future.delayed(const Duration(milliseconds: 1500));

    try {
      final user = await _authRepository.getStoredUser();
      if (user != null) {
        emit(AuthSuccess(user: user));
      } else {
        emit(AuthUnauthenticated());
      }
    } catch (e) {
      emit(AuthUnauthenticated());
    }
  }

  Future<void> login({
    required String email,
    required String password,
  }) async {
    emit(AuthLoading());

    try {
      final result = await _authRepository.login(
        email: email,
        password: password,
      );
      _emitLoginResult(result);
    } catch (e) {
      emit(AuthError(message: e.toString()));
    }
  }

  Future<void> verifyTwoFactor({
    required String challengeId,
    required String code,
  }) async {
    emit(AuthLoading());

    try {
      final result = await _authRepository.verifyTwoFactor(
        challengeId: challengeId,
        code: code,
      );
      _emitLoginResult(result);
    } catch (e) {
      emit(AuthError(message: e.toString()));
    }
  }

  Future<void> changePassword({
    required String currentPassword,
    required String newPassword,
  }) async {
    emit(AuthLoading());

    try {
      await _authRepository.changePassword(
        currentPassword: currentPassword,
        newPassword: newPassword,
      );
      final user = await _authRepository.getStoredUser();
      if (user != null) {
        emit(AuthSuccess(user: user));
      } else {
        emit(AuthUnauthenticated());
      }
    } catch (e) {
      emit(AuthError(message: e.toString()));
    }
  }

  void _emitLoginResult(LoginResult result) {
    if (result.requiresTwoFactor) {
      emit(AuthRequiresTwoFactor(challengeId: result.challengeId!, email: result.email ?? ''));
    } else if (result.mustChangePassword) {
      emit(AuthMustChangePassword(user: result.user!));
    } else {
      emit(AuthSuccess(user: result.user!));
    }
  }

  Future<void> logout() async {
    emit(AuthLoading());

    try {
      await _authRepository.logout();
      emit(AuthUnauthenticated());
    } catch (e) {
      emit(AuthError(message: 'Error al cerrar sesión'));
    }
  }
}
