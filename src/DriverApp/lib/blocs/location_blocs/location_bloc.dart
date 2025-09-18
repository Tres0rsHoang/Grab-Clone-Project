
import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:flutter_config/flutter_config.dart';
import 'package:flutter_polyline_points/flutter_polyline_points.dart';
import 'package:geolocator/geolocator.dart';
import 'package:google_maps_flutter/google_maps_flutter.dart';
import 'package:location/location.dart';
import 'package:src/blocs/location_blocs/location_event.dart';
import 'package:src/blocs/location_blocs/location_state.dart';
import 'package:src/logger.dart';
import 'package:src/services/order_services.dart';

class LocationBloc extends Bloc<LocationEvent, LocationState>{

  Future<Position> _determinePosition() async {
    bool serviceEnabled;
    LocationPermission permission;

    serviceEnabled = await Geolocator.isLocationServiceEnabled();
    if (!serviceEnabled) {
      return Future.error('Location services are disabled.');
    }
    permission = await Geolocator.checkPermission();
    if (permission == LocationPermission.denied) {
      permission = await Geolocator.requestPermission();
      if (permission == LocationPermission.denied) {
        return Future.error('Location permissions are denied');
      }
    }
    
    if (permission == LocationPermission.deniedForever) {
      return Future.error(
        'Location permissions are permanently denied, we cannot request permissions.');
    } 
    return await Geolocator.getCurrentPosition();
  }
                  
  LocationBloc(): super(InitLocationState()){

    on<GetFirstLocation>(((event, emmit) async {
      await _determinePosition();
      Location location = Location();
      LocationData currentPosition = await location.getLocation();
      state.currentLocation = LatLng(currentPosition.latitude!, currentPosition.longitude!);
      event.callback();

      emmit(LocationState(
        currentLocation: state.currentLocation, 
        customerLocation: state.customerLocation, 
        loadingNotification: state.loadingNotification,
        isLoading: state.isLoading,
        polylineCoordinates: state.polylineCoordinates,
        desLocation: state.desLocation,
        prices: state.prices,
        orderId: state.orderId
      ));
    }));

    on<AcceptNewOrder>((event, emmit) async {
      state.polylineCoordinates = [];
      state.customerLocation = event.customerLocation;
      state.desLocation = event.desLocation;
      state.prices = event.prices;
      state.orderId = event.orderId;
      state.isLoading = true;
      state.loadingNotification = 'Đang tải tuyến đường đến khách hàng';

      bool success = await OrderServices.setOrderStatus(state.orderId, 2);

      if (success) {
        logger.d("Accept order success");
        emmit(LocationState(
          currentLocation: state.currentLocation, 
          customerLocation: state.customerLocation, 
          loadingNotification: state.loadingNotification,
          isLoading: state.isLoading,
          polylineCoordinates: state.polylineCoordinates,
          desLocation: state.desLocation,
          prices: state.prices,
          orderId: state.orderId
        ));
      }
    });

    on<LoadingRoute>((event, emmit) async {
      PolylineResult result = await PolylinePoints().getRouteBetweenCoordinates(
        FlutterConfig.get('GOOGLEMAP_API_KEY'),
        PointLatLng(state.currentLocation.latitude, state.currentLocation.longitude), 
        PointLatLng(state.customerLocation.latitude, state.customerLocation.longitude)
      );
      state.polylineCoordinates = [];
      if (result.points.isNotEmpty){
        for (PointLatLng point in result.points) { 
          state.polylineCoordinates.add(LatLng(point.latitude, point.longitude));
        }
      }
      state.isLoading = false;

      emmit(LocationState(
        currentLocation: state.currentLocation, 
        customerLocation: state.customerLocation, 
        loadingNotification: state.loadingNotification,
        isLoading: state.isLoading,
        polylineCoordinates: state.polylineCoordinates,
        desLocation: state.desLocation,
        prices: state.prices,
        orderId: state.orderId
      ));
    });

    on<SetLoading>((event, emmit) {
      state.isLoading = event.isLoading;
      state.loadingNotification = event.loadingNotification;
      emmit(LocationState(
        currentLocation: state.currentLocation, 
        customerLocation: state.customerLocation, 
        loadingNotification: state.loadingNotification,
        isLoading: state.isLoading,
        polylineCoordinates: state.polylineCoordinates,
        desLocation: state.desLocation,
        prices: state.prices,
        orderId: state.orderId
      ));
    });

    on<SetCurrentLocation>((event, emmit){
      state.currentLocation = LatLng(event.currentLocation.latitude!, event.currentLocation.longitude!);
      event.callback();
      
      emmit(LocationState(
        currentLocation: state.currentLocation, 
        customerLocation: state.customerLocation, 
        loadingNotification: state.loadingNotification,
        isLoading: state.isLoading,
        polylineCoordinates: state.polylineCoordinates,
        desLocation: state.desLocation,
        prices: state.prices,
        orderId: state.orderId
      ));
    });

    on<StartOrder>((event, emmit){
      LatLng tempLatLng = state.customerLocation;
      state.customerLocation = state.desLocation;
      state.desLocation = tempLatLng;
      state.polylineCoordinates = [];

      state.isLoading = true;
      state.loadingNotification = "Đang tải tuyến đường đến điểm khách hàng muốn đến";
      
      emmit(LocationState(
        currentLocation: state.currentLocation, 
        customerLocation: state.customerLocation, 
        loadingNotification: state.loadingNotification,
        isLoading: state.isLoading,
        polylineCoordinates: state.polylineCoordinates,
        desLocation: state.desLocation,
        prices: state.prices,
        orderId: state.orderId
      ));
    });

    on<EndOrder>((event, emmit){
      emmit(LocationState(
        currentLocation: state.currentLocation, 
        customerLocation: const LatLng(0.00, 0.0), 
        loadingNotification: '',
        isLoading: false,
        polylineCoordinates: [],
        desLocation: const LatLng(0.00, 0.0),
        prices: 0,
        orderId: 0
      ));
    });
  }
}