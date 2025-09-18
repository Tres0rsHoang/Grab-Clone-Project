import 'package:dio/dio.dart';
import 'package:flutter_config/flutter_config.dart';
import 'package:google_maps_flutter/google_maps_flutter.dart';
import 'package:src/logger.dart';

class GoogleMapServices {
  static Future<String> fromLatLngToAddress(LatLng location) async {
    Dio dio = Dio(); 
    String apiKey = FlutterConfig.get('GOOGLEMAP_API_KEY');
    String siteUrl = "https://maps.googleapis.com/maps/api/geocode/json?latlng=${location.latitude},${location.longitude}&key=$apiKey";

    Response response = await dio.get(siteUrl);
    if(response.statusCode == 200) {
        Map data = response.data; 
        if(data["status"] == "OK"){ 
            if(data["results"].length > 0){ 
               Map firstresult = data["results"][0];
               return firstresult["formatted_address"]; 
            }
        }else{
           logger.d(data["error_message"]);
        }
        
    }
    return "error while fetching geoconding data";
  }
}