import 'dart:convert';

import 'package:http/http.dart' as http;
import 'package:shared_preferences/shared_preferences.dart';
import 'package:src/logger.dart';
import 'package:src/main.dart';

class AuthenticationServices{

  static Future<bool> login(String email, String password) async {
    String siteUrl = "https://booking-driver.hieucckha.me/api/auth";

    var response = await http.post(
      Uri.parse(siteUrl),
      headers: {
        "Accept": "*/*",
        "Content-Type": "application/json"
      },
      body: jsonEncode(<String, dynamic>{
        "email": email,
        "password": password,
        "rememberMe": true
      })
    );

    if (response.statusCode == 200) {
      try {
        var data = jsonDecode(response.body);
        final SharedPreferences prefs = await SharedPreferences.getInstance();
        await prefs.setString("token", data["token"]);

        bool setFCMToken = await AuthenticationServices.setFCMToken();

        if (setFCMToken) {
          logger.d("Login success");
          return true;
        }
        else {
          logger.d("Set FCM token fail");
          return false;
        }
        
      } on FormatException catch (_) {
        logger.d("Can't Login");
        return false;
      }
    }
    else {
      logger.d(response.reasonPhrase.toString());
      return false;
    }
  }

  static Future<bool> refreshToken() async {
    String siteUrl = "https://booking-driver.hieucckha.me/api/auth";
    final SharedPreferences prefs = await SharedPreferences.getInstance();
    String token = prefs.getString("token")!;
    
    var response = await http.put(
      Uri.parse(siteUrl),
      headers: {
        "Accept": "*/*",
        "Content-Type": "application/json"
      },
      body: jsonEncode(<String, String> {
        "token": token
      })
    );

    if (response.statusCode == 200) {
      Map data = jsonDecode(response.body);
      await prefs.setString("token", data["token"]);
      return true;
    }
    else {
      logger.d("Can't refresh new token");
      return false;
    }
  }

  static Future<String> register(String firstName, String lastName, String email, String phoneNumber, String password) async {
    String siteUrl = "https://booking-driver.hieucckha.me/api/user";
    
    var response = await http.post(
      Uri.parse(siteUrl),
      headers: {
        "Accept": "*/*",
        "Content-Type": "application/json"
      },
      body: jsonEncode(<String, String> {
        "firstName": firstName,
        "lastName": lastName,
        "email": email,
        "phoneNumber": phoneNumber,
        "password": password
      })
    );

    if (response.statusCode == 200) {
      return "";
    }
    else if (response.statusCode == 400) {
      return jsonDecode(response.body)["errors"][0]["messages"][0];
    }
    else {
      logger.d("Can't register new user");
      return "Can't register new user";
    }
  }

  static Future<bool> setFCMToken() async {
    String siteUrl = "https://booking-driver.hieucckha.me/api/user/fcm-token";
    final SharedPreferences prefs = await SharedPreferences.getInstance();
    String fcmToken = prefs.getString("fcmToken")!;

    String token = prefs.getString("token")!;

    var response = await http.post(
      Uri.parse(siteUrl),
      headers: {
        "Authorization": "Bearer $token",
        "Accept": "*/*",
        "Content-Type": "application/json"
      },
      body: jsonEncode(<String, String> {
        "token": fcmToken
      })
    );

    if (response.statusCode == 200) {
      return true;
    }
    else if (response.statusCode == 401) {
      if (await refreshToken()){
        return setFCMToken();
      }
      else {
        logger.d("Can't refresh access token");
        return false;
      }
    }

    return false;
  }

  static Future<bool> getCurrentUser() async {
    String siteUrl = "https://booking-driver.hieucckha.me/api/auth";
    final SharedPreferences prefs = await SharedPreferences.getInstance();

    String token = prefs.getString("token")!;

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
      await prefs.setInt("userId", data["id"]);
      return true;
    }
    else if (response.statusCode == 401) {
      if (await refreshToken()){
        return getCurrentUser();
      }
      else {
        logger.d("Can't refresh access token");
        return false;
      }
    }
    else {
      logger.d("Can't get current user");
      return false;
    }
  }

  static Future<bool> logout() async {
    final SharedPreferences prefs = await SharedPreferences.getInstance();
    await prefs.setString("token", "");
    navigatorKey.currentState?.pushNamed('/login');
    
    return true;
  }
}