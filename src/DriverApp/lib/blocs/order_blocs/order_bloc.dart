
import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:src/models/order_models.dart';
import 'package:src/services/order_services.dart';

import 'order_event.dart';
import 'order_state.dart';

class OrderBloc extends Bloc<OrderEvent, OrderState> {
  OrderBloc(): super(InitOrderState()){
    on<FetchOrder>((event, emmit) async {
      state.currentPage += 1;
      List<Order> newOrders = await OrderServices.getOrderList(state.currentPage);

      for (Order element in newOrders) {
        await element.setAddress();
        state.orders.add(element);
      }
      emmit(state);
    });
  }
}