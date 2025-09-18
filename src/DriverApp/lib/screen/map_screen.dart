import 'dart:async';
import 'dart:ui' as ui;

import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:font_awesome_flutter/font_awesome_flutter.dart';
import 'package:google_maps_flutter/google_maps_flutter.dart';
import 'package:http/http.dart' as http;
import 'package:location/location.dart';
import 'package:src/blocs/location_blocs/location_bloc.dart';
import 'package:src/blocs/location_blocs/location_event.dart';
import 'package:src/blocs/location_blocs/location_state.dart';
import 'package:src/logger.dart';
import 'package:src/services/authen_services.dart';
import 'package:src/services/location_services.dart';
import 'package:src/services/order_services.dart';
import 'package:src/utils/number_utils.dart';

class MapScreen extends StatefulWidget{
  const MapScreen({super.key});

  @override
  State<StatefulWidget> createState() => MapScreenState();
}

class MapScreenState extends State<MapScreen>{
  late GoogleMapController controller;

  BitmapDescriptor driverMarker = BitmapDescriptor.defaultMarker;
  BitmapDescriptor customerMarker = BitmapDescriptor.defaultMarker;
  late StreamSubscription<LocationData> locationSubscription;

  final String driverAvt = '';
  final String customerAvt = '';

  DateTime lastSendLocationTime = DateTime.now();
  bool haveCustomer = false;
  bool locationStarted = false;

  Future<Uint8List> getBytesFromAsset(String path, int width) async {
    ByteData data = await rootBundle.load(path);
    ui.Codec codec = await ui.instantiateImageCodec(data.buffer.asUint8List(), targetWidth: width);
    ui.FrameInfo fi = await codec.getNextFrame();
    return (await fi.image.toByteData(format: ui.ImageByteFormat.png))!.buffer.asUint8List();
  }

  Future<void> showCompleteDialog() async {
    String prices = NumberUtils.standardizeDecimalNumber(BlocProvider.of<LocationBloc>(context).state.prices);
    return showDialog<void>(
      context: context,
      barrierDismissible: false, 
      builder: (BuildContext context) {
        return AlertDialog(
          title: const Text('Bạn đã hoàn thành đơn'),
          content: SingleChildScrollView(
            child: ListBody(
              children: <Widget>[
                Text('Bạn nhận được số tiền là: $prices VND'),
              ],
            ),
          ),
          actions: <Widget>[
            TextButton(
              child: const Text('Hoàn tất'),
              onPressed: () {
                Navigator.of(context).pop();
              },
            ),
          ],
        );
      },
    );
  }

  void setGeneralData() async {
    Location location = Location();

    BlocProvider.of<LocationBloc>(context).add(SetLoading(isLoading: true, loadingNotification: 'Đang lấy vị trí tài xế'));

    locationSubscription = location.onLocationChanged.listen((newLoc) {
      BlocProvider.of<LocationBloc>(context).add(SetCurrentLocation(currentLocation: newLoc, callback: () {
        //Loading Route when have customer
        if (BlocProvider.of<LocationBloc>(context).state.polylineCoordinates.isEmpty && 
          BlocProvider.of<LocationBloc>(context).state.customerLocation != const LatLng(0.0, 0.0)) {
          BlocProvider.of<LocationBloc>(context).add(LoadingRoute());
          haveCustomer = true;
        }
        //Come to get customer mode
        else if (
          (newLoc.latitude! - BlocProvider.of<LocationBloc>(context).state.customerLocation.latitude).abs() < 0.001 &&
          (newLoc.longitude! - BlocProvider.of<LocationBloc>(context).state.customerLocation.longitude).abs() < 0.001 &&
          customerMarker != BitmapDescriptor.defaultMarker
        ){
          customerMarker = BitmapDescriptor.defaultMarker;
          BlocProvider.of<LocationBloc>(context).add(StartOrder());
          OrderServices.setOrderStatus(BlocProvider.of<LocationBloc>(context).state.orderId, 3).then((value) {
            if (value){
              logger.d("Delivered success");
            }
            else {
              logger.d("Delivered fail");
              haveCustomer = false;
            }
          });
        }
        //Deliver customer to des location mode
        else if (
          (newLoc.latitude! - BlocProvider.of<LocationBloc>(context).state.customerLocation.latitude).abs() < 0.001 &&
          (newLoc.longitude! - BlocProvider.of<LocationBloc>(context).state.customerLocation.longitude).abs() < 0.001 &&
          customerMarker == BitmapDescriptor.defaultMarker
        ){
          BlocProvider.of<LocationBloc>(context).add(EndOrder());
          showCompleteDialog(); 
          OrderServices.setOrderStatus(BlocProvider.of<LocationBloc>(context).state.orderId, 5).then((value) {
            if (value){
              logger.d("Completed order success");
            }
            else {
              logger.d("Completed order fail");
            }
            haveCustomer = false;
          });
          getBytesFromAsset('lib/assets/images/customer_logo.png', 100).then((value){
            customerMarker = BitmapDescriptor.fromBytes(value);
            setState(() {
              BlocProvider.of<LocationBloc>(context).add(SetLoading(isLoading: false, loadingNotification: ''));
            });
          });
        }
      }));

      Duration duration = DateTime.now().difference(lastSendLocationTime);
      if (duration.inSeconds.abs() >= 15){
        logger.d("Sending location: ${newLoc.latitude}, ${newLoc.longitude}");
        lastSendLocationTime = DateTime.now();
        LocationServices().sendDriverLocation(LatLng(newLoc.latitude!, newLoc.longitude!));
      }
    });

    BlocProvider.of<LocationBloc>(context).add(SetLoading(isLoading: true, loadingNotification: 'Tải ảnh giao diện tài xế và khách hàng'));

    //Get driver Avt
    if (driverAvt != '') {
      var request = await http.get(Uri.parse(driverAvt));
      var bytes = request.bodyBytes;
      ui.Codec codec = await ui.instantiateImageCodec(bytes.buffer.asUint8List(), targetWidth: 100);
      ui.FrameInfo fi = await codec.getNextFrame();
      Uint8List? imageResult = (await fi.image.toByteData(format: ui.ImageByteFormat.png))?.buffer.asUint8List();
      setState((){driverMarker = BitmapDescriptor.fromBytes(imageResult!);});
    }
    else {
      getBytesFromAsset('lib/assets/images/driver_logo.png', 100).then((value) {
        driverMarker = BitmapDescriptor.fromBytes(value);
      });
      
    }

    //Get customer Avt
    if (customerAvt != '') {
      var request = await http.get(Uri.parse(customerAvt));
      var bytes = request.bodyBytes;
      ui.Codec codec = await ui.instantiateImageCodec(bytes.buffer.asUint8List(), targetWidth: 100);
      ui.FrameInfo fi = await codec.getNextFrame();
      Uint8List? imageResult = (await fi.image.toByteData(format: ui.ImageByteFormat.png))?.buffer.asUint8List();
      setState((){customerMarker = BitmapDescriptor.fromBytes(imageResult!);});
    }
    else {
      getBytesFromAsset('lib/assets/images/customer_logo.png', 100).then((value){
        customerMarker = BitmapDescriptor.fromBytes(value);
        setState(() {
          BlocProvider.of<LocationBloc>(context).add(SetLoading(isLoading: false, loadingNotification: ''));
        });
      });
    }
  }

  void resetCamera(LocationState state) async {
    controller.animateCamera(
      CameraUpdate.newCameraPosition(
        CameraPosition(
          zoom: 17.5,
          target: LatLng(state.currentLocation.latitude, state.currentLocation.longitude)
          )
        )
    );
  }

  void logout() async {
    AuthenticationServices.logout();
  }

  @override
  void initState() {
    super.initState();
    BlocProvider.of<LocationBloc>(context).add(GetFirstLocation(callback: () {
      resetCamera(BlocProvider.of<LocationBloc>(context).state);
    }));
    setGeneralData();
  }

  @override
  void dispose() {
    locationSubscription.cancel();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    return BlocBuilder<LocationBloc, LocationState>(
      builder: (context, state) {
        return SafeArea(
          child: Scaffold(
            body: Stack(
              children: [
                !state.isLoading ? GoogleMap(
                  initialCameraPosition: CameraPosition(
                    target: LatLng(state.currentLocation.latitude, state.currentLocation.longitude),
                    zoom: 15.5,
                  ),
                  onMapCreated: (mapController){
                    controller = mapController;
                  },
                  polylines: {
                    Polyline(
                      polylineId: const PolylineId('route'),
                      points: state.polylineCoordinates,
                      color: Colors.blue,
                      width: 6
                    ),
                  },
                  markers: {
                    Marker(
                      markerId: const MarkerId('driver'), 
                      icon: driverMarker,
                      position: LatLng(state.currentLocation.latitude, state.currentLocation.longitude)
                    ),
                    state.customerLocation != const LatLng(0.0, 0.0) ? Marker(
                      markerId: const MarkerId('customer'), 
                      icon: customerMarker,
                      position: LatLng(state.customerLocation.latitude, state.customerLocation.longitude)
                    ) : const Marker(markerId: MarkerId('customer'))
                  },
                ): Center(child: Text(state.loadingNotification),),
                Padding(
                  padding: EdgeInsets.only(top: MediaQuery.of(context).size.height * 0.8),
                  child: Row(
                    mainAxisAlignment: MainAxisAlignment.center,
                    children: <Widget>[
                    IconButton(
                      onPressed: () {resetCamera(state);}, 
                      color: Colors.red,
                      icon: const FaIcon(FontAwesomeIcons.locationDot)
                    ),
                    IconButton(
                      onPressed: () {
                        logout();
                      }, 
                      color: Colors.red,
                      icon: const FaIcon(FontAwesomeIcons.x)
                    )
                    ].map((Widget element){
                      return Container(
                        margin: EdgeInsets.symmetric(horizontal: MediaQuery.of(context).size.width * 0.02),
                        decoration: const BoxDecoration(
                          color: Colors.white,
                          borderRadius: BorderRadius.all(Radius.circular(10.0)),
                        ),
                        child: element,
                      );
                    }).toList(),
                  ),
                )
              ],
            ),
          )
        );
      }
    );
  }

}