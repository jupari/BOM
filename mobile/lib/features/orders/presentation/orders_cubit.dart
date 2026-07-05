import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:equatable/equatable.dart';
import '../../../core/models/order_model.dart';
import '../../../core/models/product_model.dart';
import '../data/orders_repository.dart';

// States
abstract class OrdersState extends Equatable {
  const OrdersState();
}

class OrdersInitial extends OrdersState {
  const OrdersInitial();
  @override
  List<Object?> get props => [];
}

class OrdersLoading extends OrdersState {
  const OrdersLoading();
  @override
  List<Object?> get props => [];
}

class OrdersLoaded extends OrdersState {
  final List<OrderModel> orders;
  const OrdersLoaded({required this.orders});
  @override
  List<Object?> get props => [orders];
}

class OrdersError extends OrdersState {
  final String message;
  const OrdersError({required this.message});
  @override
  List<Object?> get props => [message];
}

class CartState extends OrdersState {
  final List<CartItem> items;
  final bool submitting;
  final String? error;
  final String? editingOrderId;

  const CartState({
    required this.items,
    this.submitting = false,
    this.error,
    this.editingOrderId,
  });

  bool get isEditing => editingOrderId != null;

  double get total => items.fold(0, (sum, i) => sum + i.subtotal);

  CartState copyWith({
    List<CartItem>? items,
    bool? submitting,
    String? error,
    String? editingOrderId,
  }) =>
      CartState(
        items: items ?? this.items,
        submitting: submitting ?? this.submitting,
        error: error,
        editingOrderId: editingOrderId ?? this.editingOrderId,
      );

  @override
  List<Object?> get props => [items, submitting, error, editingOrderId];
}

// Cubit
class OrdersCubit extends Cubit<OrdersState> {
  final OrdersRepository _repository;

  OrdersCubit({required OrdersRepository repository})
      : _repository = repository,
        super(const OrdersInitial());

  Future<void> loadOrders({
    String? status,
    String? visitId,
    DateTime? fromDate,
    DateTime? toDate,
  }) async {
    emit(const OrdersLoading());
    try {
      final orders = await _repository.getOrders(
        status: status,
        visitId: visitId,
        fromDate: fromDate,
        toDate: toDate,
      );
      emit(OrdersLoaded(orders: orders));
    } catch (e) {
      emit(OrdersError(message: e.toString()));
    }
  }

  Future<OrderModel> getOrderDetail(String orderId) =>
      _repository.getOrderById(orderId);

  Future<OrderModel?> cancelOrder(String orderId) async {
    try {
      return await _repository.cancelOrder(orderId);
    } catch (_) {
      return null;
    }
  }

  void startCart() => emit(const CartState(items: []));

  void startEditCart(OrderModel order) {
    emit(CartState(
      editingOrderId: order.id,
      items: order.items
          .map((i) => CartItem(
                productId: i.productId,
                productVariantId: i.productVariantId,
                productName: i.productName,
                sku: i.sku,
                variantLabel: i.variantLabel,
                unitPrice: i.unitPrice,
                quantity: i.quantity,
              ))
          .toList(),
    ));
  }

  void addToCart(ProductModel product, {ProductVariantModel? variant, int quantity = 1}) {
    final current = state;
    if (current is! CartState) return;

    final existing = current.items.indexWhere(
      (i) => i.productId == product.id && i.productVariantId == variant?.id,
    );

    if (existing >= 0) {
      final updated = List.of(current.items);
      updated[existing] =
          updated[existing].copyWith(quantity: updated[existing].quantity + quantity);
      emit(current.copyWith(items: updated));
    } else {
      emit(current.copyWith(items: [
        ...current.items,
        CartItem(
          productId: product.id,
          productVariantId: variant?.id,
          productName: product.name,
          sku: variant?.sku ?? product.sku,
          variantLabel: variant != null ? buildVariantLabel(product, variant) : null,
          unitPrice: variant?.price ?? product.price,
          quantity: quantity,
        ),
      ]));
    }
  }

  static String buildVariantLabel(ProductModel product, ProductVariantModel variant) {
    final parts = product.options
        .map((o) => variant.attributes[o])
        .where((v) => v != null && v.isNotEmpty)
        .toList();
    return parts.isNotEmpty ? parts.join(' / ') : variant.sku;
  }

  void removeFromCart(String productId, {String? variantId}) {
    final current = state;
    if (current is! CartState) return;
    emit(current.copyWith(
      items: current.items
          .where((i) => !(i.productId == productId && i.productVariantId == variantId))
          .toList(),
    ));
  }

  void updateQuantity(String productId, int quantity, {String? variantId}) {
    final current = state;
    if (current is! CartState) return;
    if (quantity <= 0) {
      removeFromCart(productId, variantId: variantId);
      return;
    }
    final updated = current.items
        .map((i) =>
            (i.productId == productId && i.productVariantId == variantId)
                ? i.copyWith(quantity: quantity)
                : i)
        .toList();
    emit(current.copyWith(items: updated));
  }

  Future<OrderModel?> confirmOrder({
    required String customerId,
    String? visitId,
    String? notes,
  }) async {
    final current = state;
    if (current is! CartState || current.items.isEmpty) return null;

    emit(current.copyWith(submitting: true));
    try {
      final order = current.isEditing
          ? await _repository.updateOrder(
              orderId: current.editingOrderId!,
              customerId: customerId,
              visitId: visitId,
              notes: notes,
              items: current.items,
            )
          : await _repository.createOrder(
              customerId: customerId,
              visitId: visitId,
              notes: notes,
              items: current.items,
            );
      emit(OrdersLoaded(orders: [order]));
      return order;
    } catch (e) {
      emit(current.copyWith(submitting: false, error: e.toString()));
      return null;
    }
  }
}
