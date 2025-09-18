import 'package:src/models/order_models.dart';

class OrderState {
  List<Order> orders;
  int currentPage;

  OrderState({required this.orders, required this.currentPage});

}

class InitOrderState extends OrderState{
  InitOrderState():super(orders: [], currentPage: 0);
}
