// ignore_for_file: public_member_api_docs, sort_constructors_first

import 'package:google_maps_flutter/google_maps_flutter.dart';
import 'package:src/services/googlemap_services.dart';

class Order {
  DateTime time;
  String customerName;
  String phoneNumber;
  int amount;
  LatLng fromLocation;
  LatLng toLocation;

  String fromAddress = "";
  String toAddress = "";

  Order({
    required this.time,
    required this.customerName,
    required this.phoneNumber,
    required this.amount,
    required this.fromLocation,
    required this.toLocation
  });
  
  Future<Order> setAddress() async {
    fromAddress = await GoogleMapServices.fromLatLngToAddress(fromLocation);
    toAddress = await GoogleMapServices.fromLatLngToAddress(toLocation);
    return this;
  }

  factory Order.fromJson(Map<String, dynamic> json) {
    return Order(
      time: DateTime.tryParse(json["createdAt"]) ?? DateTime.now(),
      customerName: json["customerName"],
      phoneNumber: json["phoneNumber"],
      amount: json["price"],
      fromLocation: LatLng(json["pickupPoint"]["latitude"], json["pickupPoint"]["longitude"]),
      toLocation: LatLng(json["destinationPoint"]["latitude"], json["destinationPoint"]["longitude"]),
    );
  }
}
