import 'dart:convert';

import 'package:google_maps_flutter/google_maps_flutter.dart';
import 'package:http/http.dart' as http;
import 'package:shared_preferences/shared_preferences.dart';
import 'package:src/logger.dart';
import 'package:src/services/authen_services.dart';

class LocationServices {
  Future<bool> sendDriverLocation (LatLng location) async {
    String siteUrl = "https://booking-driver.hieucckha.me/api/location/current";

    final SharedPreferences prefs = await SharedPreferences.getInstance();
    String token = prefs.getString("token")!;
    
    var response = await http.post(
      Uri.parse(siteUrl),
      headers: {
        "Authorization": "Bearer $token", 
        "Accept": "*/*",
        "Content-Type": "application/json"
      },
      body: jsonEncode(<String, double> {
        "latitude": location.latitude,
        "longitude": location.longitude
      })
    );

    if (response.statusCode == 200) {
      return true;
    }
    else if (response.statusCode == 401) {
      if (await AuthenticationServices.refreshToken()){
        return sendDriverLocation(location);
      }
      else {
        logger.d("Send location faild: Can't get access token from refresh token");
        return false;
      }
    }
    else {
      logger.d("Send location faild");
      return false;
    }
  }
}