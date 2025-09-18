import 'package:google_maps_flutter/google_maps_flutter.dart';

class LocationState {
  LatLng currentLocation;
  LatLng customerLocation;
  List<LatLng> polylineCoordinates;
  bool isLoading;
  String loadingNotification;
  LatLng desLocation;
  int prices;
  int orderId;

  LocationState({
    required this.currentLocation, 
    required this.customerLocation, 
    required this.isLoading, 
    required this.loadingNotification, 
    required this.polylineCoordinates,
    required this.desLocation,
    required this.prices,
    required this.orderId
  });
   

}

class InitLocationState extends LocationState{
  InitLocationState():super(
    currentLocation: const LatLng(0.0, 0.0), 
    customerLocation: const LatLng(0.0, 0.0),
    polylineCoordinates: [],
    isLoading: false,
    loadingNotification: '',
    desLocation: const LatLng(0.0, 0.0),
    prices: 0,
    orderId: 0
  );
}
