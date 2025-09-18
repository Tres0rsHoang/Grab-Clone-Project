import 'dart:async';
import 'dart:convert';

import 'package:firebase_core/firebase_core.dart';
import 'package:firebase_messaging/firebase_messaging.dart';
import 'package:flutter/material.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:flutter_config/flutter_config.dart';
import 'package:flutter_polyline_points/flutter_polyline_points.dart';
import 'package:font_awesome_flutter/font_awesome_flutter.dart';
import 'package:google_maps_flutter/google_maps_flutter.dart';
import 'package:src/blocs/location_blocs/location_bloc.dart';
import 'package:src/blocs/location_blocs/location_event.dart';
import 'package:src/blocs/order_blocs/order_bloc.dart';
import 'package:src/logger.dart';
import 'package:src/models/user_models.dart';
import 'package:src/screen/login_screen.dart';
import 'package:src/screen/map_screen.dart';
import 'package:src/screen/order_screen.dart';
import 'package:src/services/authen_services.dart';
import 'package:src/services/firebase_services.dart';
import 'package:src/services/googlemap_services.dart';
import 'package:src/services/order_services.dart';
import 'package:src/utils/location_utils.dart';
import 'package:src/utils/number_utils.dart';

final GlobalKey<NavigatorState> navigatorKey = GlobalKey<NavigatorState>();
void main() async {
  WidgetsFlutterBinding.ensureInitialized();
  await FlutterConfig.loadEnvVariables();
  await Firebase.initializeApp();
  await FirebaseAPI().initNotification();
  runApp(const MyApp());
}

class MyApp extends StatelessWidget {
  const MyApp({super.key});

  @override
  Widget build(BuildContext context) {
    return MultiBlocProvider(
      providers: [
        BlocProvider(create: (BuildContext context) => LocationBloc()),
        BlocProvider(create: (BuildContext context) => OrderBloc())
      ],
      
      child: MaterialApp(
        navigatorKey: navigatorKey,
        initialRoute: '/',
        routes: {
          '/login': (context) => const LoginScreen(),
        },
        debugShowCheckedModeBanner: false,
        title: 'Driver App',
        theme: ThemeData(
          colorScheme: ColorScheme.fromSeed(seedColor: Colors.deepPurple),
          useMaterial3: true,
        ),
        //home: MyHomePage(loading: false, currentScreen: 0,),
        home: const LoginScreen(),
      ),
    );
  }
}

// ignore: must_be_immutable
class MyHomePage extends StatefulWidget {
  MyHomePage({super.key, required this.loading, required this.currentScreen});
  bool loading;
  int currentScreen;
  @override
  State<MyHomePage> createState() => _MyHomePageState();
}

class _MyHomePageState extends State<MyHomePage> with WidgetsBindingObserver {

  List<Widget> widgetOptions = [const MapScreen(), const OrderScreen()];
  int secondsToReponseLeft = 10;
  int maxSecondToReponse = 10;
  Timer? timer;
  bool showBottomDialog = false;
  late Function sheetSetState;

  String customerAddress = "";
  List<LatLng> polylineCoordinates = [];

  Future<void> handleBackgroundMessage(RemoteMessage message) async {
    if (message.notification?.title == 'SEND_ORDER') {
      String stringData = message.notification?.body ?? "";
      Map data = json.decode(stringData);
      _showBottomSheet(
        User(
          name: data["customerName"], 
          phone: data["customerPhoneNumber"], 
          location: LatLng(data["pickupPoint"]["latitude"], data["pickupPoint"]["longitude"]),
          desLocation: LatLng(data["destinationPoint"]["latitude"], data["destinationPoint"]["longitude"]),
          prices: data["price"],
          orderId: data["orderId"]
        )
      );
    }
  }

  void startTimer(){
    timer?.cancel();
    if (showBottomDialog){
      timer = Timer.periodic(const Duration(seconds: 1), (timer) { 
        if (secondsToReponseLeft > 0){
          sheetSetState((){secondsToReponseLeft--;});
        }
        else{
          OrderServices.setOrderStatus(BlocProvider.of<LocationBloc>(context).state.orderId, 1).then((value) {
            if (value) {
              logger.d("Rejected success");
            }
            else {
              logger.d("Rejected faild");
            }
          });
          stopTimer();
        }
      });
    }
  }

  void stopTimer(){
    if (showBottomDialog = true){
      Navigator.pop(context);
    }
    sheetSetState((){
      secondsToReponseLeft = maxSecondToReponse;
    });
    showBottomDialog = false;
    timer?.cancel();
  }

  @override
  void dispose() {
     AuthenticationServices.logout();
     WidgetsBinding.instance.removeObserver(this);
     super.dispose();
  }

  @override
  void initState() {
    super.initState();
    FirebaseMessaging.onMessage.listen((message) => handleBackgroundMessage(message));
    setState(() {
      widget.loading = false;
    });
    WidgetsBinding.instance.addObserver(this);
  }

  @override
  void didChangeAppLifecycleState(AppLifecycleState state) {
    if (state == AppLifecycleState.detached) AuthenticationServices.logout();
  }
  
  void _showBottomSheet(User customer) async {
    showBottomDialog = true;
    LatLng driverLocation = BlocProvider.of<LocationBloc>(context).state.currentLocation;

    double distance = 
    NumberUtils().roundDouble(
      LocationUtils().calculateDistance(
        customer.location.latitude, 
        customer.location.longitude, 
        driverLocation.latitude, 
        driverLocation.longitude) + 
      LocationUtils().calculateDistance(
        customer.location.latitude, 
        customer.location.longitude, 
        customer.desLocation.latitude, 
        customer.desLocation.longitude
    ), 2);

    PolylinePoints().getRouteBetweenCoordinates(
      FlutterConfig.get('GOOGLEMAP_API_KEY'),
      PointLatLng(customer.desLocation.latitude, customer.desLocation.longitude), 
      PointLatLng(customer.location.latitude, customer.location.longitude)
    ).then((PolylineResult result){
      if (result.points.isNotEmpty){
        polylineCoordinates = [];
        for (PointLatLng point in result.points) { 
          polylineCoordinates.add(LatLng(point.latitude, point.longitude));
        }
        setState(() {
          polylineCoordinates = polylineCoordinates;
        });
      }
    });

    GoogleMapServices.fromLatLngToAddress(customer.location).then((String address){
      setState(() {
        customerAddress = address;
      });
    });

    showModalBottomSheet<dynamic>(
      isDismissible: false,
      isScrollControlled: true,
      shape: const RoundedRectangleBorder(
        borderRadius: BorderRadius.vertical(top: Radius.circular(20.0))
      ),
      context: context, 
      builder: (context) {
        return Wrap(
          children: [
            StatefulBuilder(
              builder: (BuildContext context, StateSetter setState) {
                sheetSetState = setState;
                startTimer();
                return Padding(
                  padding: EdgeInsets.only(top: MediaQuery.of(context).size.height * 0.02),
                  child: Column(
                    children: [
                      const Text(
                        'Bạn có khách hàng mới',
                        style: TextStyle(fontSize: 20),
                      ),
                      SizedBox(
                        height: MediaQuery.of(context).size.height*0.25,
                        child: GoogleMap(
                          initialCameraPosition: CameraPosition(
                            target: customer.location,
                            zoom: 15.5,
                          ),
                          polylines: {
                            Polyline(
                              polylineId: const PolylineId('route'),
                              points: polylineCoordinates,
                              color: Colors.blue,
                              width: 6
                            ),
                          },
                          markers: {
                            Marker(
                              markerId: const MarkerId('customerLocationNow'), 
                              position: customer.location
                            ),
                            Marker(
                              markerId: const MarkerId('desLocation'),
                              position: customer.desLocation
                            )
                          },
                        ),
                      ),
                      if (customerAddress != "") Text(customerAddress),
                      Text("Tên: ${customer.name}"),
                      Text("Số điện thoại: ${customer.phone}"),
                      Text("Tổng quảng đường để hoàn tất đơn là: $distance KM"),
                      Text("Số tiền nhận được khi hoàn tất đơn là là: ${NumberUtils.standardizeDecimalNumber(customer.prices)} VND"),
                      Stack(
                        alignment: Alignment.center,
                        children: [
                          CircularProgressIndicator(
                            value: secondsToReponseLeft/maxSecondToReponse
                          ),
                          Text(secondsToReponseLeft.toString()),
                        ],
                      ),
                      Row(
                        mainAxisAlignment: MainAxisAlignment.spaceAround,
                        children: [
                          CircleAvatar(
                            backgroundColor: Colors.green,
                            child: IconButton(
                              onPressed: () {
                                BlocProvider.of<LocationBloc>(context).add(
                                  AcceptNewOrder(
                                    customerLocation: customer.location,
                                    desLocation: customer.desLocation,
                                    prices: customer.prices,
                                    orderId: customer.orderId
                                  ));
                                stopTimer();
                              }, 
                              icon: FaIcon(FontAwesomeIcons.check, color: Colors.white, size: MediaQuery.of(context).size.width*0.05,)
                            ),
                          ),
                          CircleAvatar(
                            backgroundColor: Colors.red,
                            child: IconButton(
                              onPressed: () {
                                OrderServices.setOrderStatus(customer.orderId, 1).then((value){
                                  if (value){
                                    logger.d("Rejected success");
                                  }
                                  else {
                                    logger.d("Rejected fail");
                                  }
                                });
                                stopTimer();
                              }, 
                              icon: FaIcon(FontAwesomeIcons.x, color: Colors.white, size: MediaQuery.of(context).size.width*0.05)
                            ),
                          )
                  
                        ],
                      )
                    ],
                  ),
                );
            }),
          ],
        );
      }
    ).then((value) => showBottomDialog = false);
  }

  @override
  Widget build(BuildContext context) {
    return Stack(
      children: [
        Scaffold(
          body: widgetOptions.asMap().containsKey(widget.currentScreen) ? 
          widgetOptions[widget.currentScreen] : const Text(""),
          bottomNavigationBar: BottomNavigationBar(
            items: const [
              BottomNavigationBarItem(
                icon: FaIcon(FontAwesomeIcons.house),
                label: 'Trang Chủ',
              ),
              BottomNavigationBarItem(
                icon: FaIcon(FontAwesomeIcons.list),
                label: 'Đơn đã hoàn tất',
              ),
            ],
            currentIndex: widget.currentScreen,
            onTap: (index){
              setState((){widget.currentScreen = index;});
            },
          ),
        ),
        Visibility(
          visible: widget.loading,
          child: Container(
                color: Colors.black.withOpacity(0.5),
                child: Center(
                  child: CircularProgressIndicator(
                    valueColor: AlwaysStoppedAnimation<Color>(
                      Theme.of(context).primaryColor,
                    ),
                  ),
                ),
              ),
        ),
      ],
    );
  }
}
