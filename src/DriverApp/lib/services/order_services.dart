import 'dart:convert';

import 'package:http/http.dart' as http;
import 'package:shared_preferences/shared_preferences.dart';
import 'package:src/logger.dart';
import 'package:src/models/order_models.dart';
import 'package:src/services/authen_services.dart';

class OrderServices { 

  static Future<List<Order>> getOrderList(int page) async {
    List<Order> result = [];
    if (await AuthenticationServices.getCurrentUser()){
      final SharedPreferences prefs = await SharedPreferences.getInstance();
      String token = prefs.getString("token")!;
      int userId = prefs.getInt("userId")!;
      String siteUrl = "https://booking-driver.hieucckha.me/api/order?DriverId=$userId&Page=$page&PageSize=5";

      var response = await http.get(
        Uri.parse(siteUrl),
        headers: {
          "Authorization": "Bearer $token",
          "Accept": "*/*",
          "Content-Type": "application/json"
        },
      );
      if (response.statusCode == 200) {
        Map data = jsonDecode(response.body);
        for (dynamic element in (data["items"] as List<dynamic>)) { 
          result.add(Order.fromJson(element));
        }
      }
      else if (response.statusCode == 401) {
        if (await AuthenticationServices.refreshToken()){
          return getOrderList(page);
        }
        else {
          logger.d("Can't refresh access token");
        }
      }
    }
    return result;
  }

  static Future<bool> setOrderStatus(int orderId, int orderStatus) async {
    final SharedPreferences prefs = await SharedPreferences.getInstance();
    String token = prefs.getString("token")!;
    String siteUrl = "https://booking-driver.hieucckha.me/api/order/status";

    var response = await http.patch(
      Uri.parse(siteUrl),
      headers: {
        "Authorization": "Bearer $token",
        "Accept": "*/*",
        "Content-Type": "application/json"
      },
      body: jsonEncode(<String, int>{
        "id": orderId,
        "orderStatus": orderStatus
      })
    );
    
    if (response.statusCode == 200) {
      return true;
    }
    else if (response.statusCode == 401) {
      if (await AuthenticationServices.refreshToken()){
        return setOrderStatus(orderId, orderStatus);
      }
      else {
        logger.d("Can't refresh access token");
      }
    }

    return false;
  }
  
}