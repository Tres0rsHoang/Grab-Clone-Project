import 'package:flutter/material.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:font_awesome_flutter/font_awesome_flutter.dart';
import 'package:src/blocs/order_blocs/order_bloc.dart';
import 'package:src/blocs/order_blocs/order_event.dart';
import 'package:src/blocs/order_blocs/order_state.dart';
import 'package:src/models/order_models.dart';
import 'package:src/utils/number_utils.dart';

class OrderScreen extends StatefulWidget{
  const OrderScreen({super.key});

  @override
  State<StatefulWidget> createState() => OrderScreenState();
}

class OrderScreenState extends State<OrderScreen>{
  ScrollController listViewController = ScrollController();
  
  @override
  void initState() {
    super.initState();
    BlocProvider.of<OrderBloc>(context).add(FetchOrder());

    listViewController.addListener(() {
      if (listViewController.position.maxScrollExtent == listViewController.offset) {
        BlocProvider.of<OrderBloc>(context).add(FetchOrder());
      }
    });
  }

  @override
  void dispose() {
    listViewController.dispose();
    super.dispose();
  }

  Widget listViewItem(BuildContext context, int index) {
    List<Order> orders = BlocProvider.of<OrderBloc>(context).state.orders;
    if (index < orders.length){
      Order order = orders[index];
      String time = '${order.time.day}/${order.time.month}/${order.time.year} ${order.time.hour}:${order.time.minute}';
      return Padding(
        padding: EdgeInsets.all(MediaQuery.of(context).size.width * 0.05),
        child: Card(
          child: SizedBox(
            child: Padding(
              padding: EdgeInsets.all(MediaQuery.of(context).size.width * 0.05),
              child: Column(
                children: <Widget>[
                  Row(
                    mainAxisAlignment: MainAxisAlignment.spaceBetween,
                    children: [
                      Text(
                        order.customerName,
                        style: const TextStyle(fontSize: 20, fontWeight: FontWeight.bold),
                      ),
                      Text(time)
                    ],
                  ),
                  Row(
                    mainAxisAlignment: MainAxisAlignment.spaceBetween,
                    children: [
                      Expanded(child: Text(order.fromAddress, overflow: TextOverflow.clip,)),
                      const Expanded(child: Center(child: FaIcon(FontAwesomeIcons.arrowRight),)),
                      Expanded(child: Text(order.toAddress, overflow: TextOverflow.clip,))
                    ],
                  ),
                  Row(
                    mainAxisAlignment: MainAxisAlignment.spaceBetween,
                    children: [
                      Text(order.phoneNumber),
                      Text("+ ${NumberUtils.standardizeDecimalNumber(order.amount)} VND", style: const TextStyle(color: Colors.green, fontWeight: FontWeight.bold, fontSize: 15),)
                    ],
                  )
                ].map((element){
                  return Padding(
                    padding: EdgeInsets.symmetric(vertical: MediaQuery.of(context).size.height * 0.02),
                    child: element,
                  );
                }).toList(),
              ),
            ),
          )
        ),
      );
    }
    else {
      return Padding(
        padding: EdgeInsets.symmetric(vertical: MediaQuery.of(context).size.height * 0.05),  
        child: const Center(
          child: CircularProgressIndicator(),
        ),
      );
    }
  }

  @override
  Widget build(BuildContext context) {
    return SafeArea(
      child: Scaffold(
        body: BlocBuilder<OrderBloc, OrderState>(
          builder: (context, state) {
            return ListView.builder(
              controller: listViewController,
              itemCount: state.orders.length + 1,
              itemBuilder: listViewItem
            );
          }
        ),
      ),
    );
  }
}