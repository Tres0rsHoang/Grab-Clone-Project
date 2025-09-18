// ignore_for_file: public_member_api_docs, sort_constructors_first
import 'package:google_maps_flutter/google_maps_flutter.dart';

class User {
  String name;
  String phone;
  LatLng location;
  LatLng desLocation;
  int prices;
  int orderId;

  User({
    required this.name,
    required this.phone,
    required this.location,
    required this.desLocation,
    required this.prices,
    required this.orderId
  });

}
