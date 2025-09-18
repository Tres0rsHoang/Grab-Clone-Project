// ignore_for_file: public_member_api_docs, sort_constructors_first
import 'package:google_maps_flutter/google_maps_flutter.dart';
import 'package:location/location.dart';

abstract class LocationEvent{}

class AcceptNewOrder extends LocationEvent {
  LatLng customerLocation;
  LatLng desLocation;
  int prices;
  int orderId;

  AcceptNewOrder({
    required this.customerLocation,
    required this.desLocation,
    required this.prices,
    required this.orderId
  });
}

class LoadingRoute extends LocationEvent{}

class SetLoading extends LocationEvent{
  bool isLoading;
  String loadingNotification;
  SetLoading({required this.isLoading, required this.loadingNotification});
}

class SetCurrentLocation extends LocationEvent {
  LocationData currentLocation;
  Function callback;
  SetCurrentLocation({required this.currentLocation, required this.callback});
}

class GetFirstLocation extends LocationEvent {
  Function callback;

  GetFirstLocation({
    required this.callback,
  });
}

class StartOrder extends LocationEvent {}

class EndOrder extends LocationEvent {}