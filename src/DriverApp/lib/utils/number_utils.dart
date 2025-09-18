import 'dart:math';

class NumberUtils{
  double roundDouble(double value, int places){ 
   num mod = pow(10.0, places); 
   return ((value * mod).round().toDouble() / mod); 
  }

  static String standardizeDecimalNumber(int number, [String point = ',']) {
    return number.toString().replaceAllMapped(
      RegExp(r'\B(?=(\d{3})+(?!\d))'),
      (match) => point,
    );
  }
}