import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import 'package:fluttertoast/fluttertoast.dart';
import 'package:font_awesome_flutter/font_awesome_flutter.dart';
import 'package:src/services/authen_services.dart';
import 'package:src/utils/string_utils.dart';

class RegisterScreen extends StatefulWidget{
  const RegisterScreen({super.key});

  @override
  State<StatefulWidget> createState() => RegisterState();
}

class RegisterState extends State<RegisterScreen>{
  bool hidePassword = true;
  bool hideRePassword = true;

  bool loading = false;

  bool emailValidate = true;
  bool phoneValidate = true;
  bool rePasswordValidate = true;
  bool passwordValidate = true;

  String passwordErrorMess = "";

  TextEditingController email = TextEditingController();
  TextEditingController phoneNumber = TextEditingController();
  TextEditingController password = TextEditingController();
  TextEditingController rePassword = TextEditingController();
  TextEditingController firstName = TextEditingController();
  TextEditingController lastName = TextEditingController();

  
  void validate() {
    setState(() {
      emailValidate = phoneValidate = rePasswordValidate = true;
    });


    if (!StringUtils().emailValidate(email.text)) {
      setState(() {
        emailValidate = false;
      });
    }

    if (!StringUtils().phoneValidate(phoneNumber.text)){
      setState(() {
        phoneValidate = false;
      });
    }

    if (password.text != rePassword.text) {
      setState(() {
        rePasswordValidate = false;
      });
    }
    passwordErrorMess = StringUtils().passwordValidate(password.text);
    if (passwordErrorMess != "") {
      setState(() {
        passwordErrorMess = passwordErrorMess;
        passwordValidate = false;
      });
    }

    if (passwordValidate == phoneValidate && emailValidate == phoneValidate  && phoneValidate == rePasswordValidate && phoneValidate == true) {
      AuthenticationServices.register(
        firstName.text, 
        lastName.text, 
        email.text, 
        phoneNumber.text, 
        password.text
      ).then((String value) {
        if (value == "") {
          Fluttertoast.showToast(msg: "Register success");
          Navigator.pop(context);
        } else {
          Fluttertoast.showToast(msg: value);
        }
      });
    }
  }

  @override
  void initState() {
    super.initState();
  }

  @override
  Widget build(BuildContext context) {
    return SafeArea(
      child: Scaffold(
        body: Stack(
          children: [
            SingleChildScrollView(
              child: Column(
                mainAxisAlignment: MainAxisAlignment.center,
                children: <Widget> [
                  Image.asset('lib/assets/images/41235526.jpg'),
                  Padding(
                    padding: EdgeInsets.symmetric(horizontal: MediaQuery.of(context).size.width * 0.05),
                    child: TextField(
                      controller: firstName,
                      decoration: const InputDecoration(
                        border: OutlineInputBorder(borderRadius: BorderRadius.all(Radius.circular(15.0))),
                        labelText: 'Tên',
                      ),
                    ),
                  ),
                  Padding(
                    padding: EdgeInsets.symmetric(horizontal: MediaQuery.of(context).size.width * 0.05),
                    child: TextField(
                      controller: lastName,
                      decoration: const InputDecoration(
                        border: OutlineInputBorder(borderRadius: BorderRadius.all(Radius.circular(15.0))),
                        labelText: 'Họ',
                      ),
                    ),
                  ),
                  Padding(
                    padding: EdgeInsets.symmetric(horizontal: MediaQuery.of(context).size.width * 0.05),
                    child: TextField(
                      controller: email,
                      decoration: InputDecoration(
                        errorText: emailValidate ? null : "Vui lòng nhập email đúng định dạng",
                        border: const OutlineInputBorder(borderRadius: BorderRadius.all(Radius.circular(15.0))),
                        labelText: 'Email',
                      ),
                    ),
                  ),
                  Padding(
                    padding: EdgeInsets.symmetric(horizontal: MediaQuery.of(context).size.width * 0.05),
                    child: TextField(
                      controller: phoneNumber,
                      keyboardType: TextInputType.number,
                      inputFormatters: <TextInputFormatter>[
                        FilteringTextInputFormatter
                            .digitsOnly
                      ],
                      decoration: InputDecoration(
                        errorText: phoneValidate ? null : "Vui lòng nhập số điện thoại đúng định dạng",
                        border: const OutlineInputBorder(borderRadius: BorderRadius.all(Radius.circular(15.0))),
                        labelText: 'Số điện thoại',
                      ),
                    ),
                  ),
                  Padding(
                    padding: EdgeInsets.symmetric(horizontal: MediaQuery.of(context).size.width * 0.05),
                    child: TextField(
                      controller: password,
                      obscureText: hidePassword,
                      decoration: InputDecoration(
                        border: const OutlineInputBorder(borderRadius: BorderRadius.all(Radius.circular(15.0))),
                        errorText: passwordValidate ? "" : passwordErrorMess,
                        labelText: 'Mật khẩu',
                        suffixIcon: Column(
                          mainAxisAlignment: MainAxisAlignment.center,
                          children: [
                            IconButton(
                              onPressed: (){
                                setState(() {
                                  hidePassword = !hidePassword;
                                }
                              );}, 
                              icon: hidePassword ? const FaIcon(FontAwesomeIcons.eye): const FaIcon(FontAwesomeIcons.eyeSlash),
                            ),
                          ],
                        )
                      ),
                    ),
                  ),
                  Padding(
                    padding: EdgeInsets.symmetric(horizontal: MediaQuery.of(context).size.width * 0.05),
                    child: TextField(
                      controller: rePassword,
                      obscureText: hideRePassword,
                      decoration: InputDecoration(
                        errorText: rePasswordValidate ? null : "Mật khẩu nhập lại không khớp",
                        border: const OutlineInputBorder(borderRadius: BorderRadius.all(Radius.circular(15.0))),
                        labelText: 'Nhập lại mật khẩu',
                        suffixIcon: Column(
                          mainAxisAlignment: MainAxisAlignment.center,
                          children: [
                            IconButton(
                              onPressed: (){
                                setState(() {
                                  hideRePassword = !hideRePassword;
                                }
                              );}, 
                              icon: hideRePassword ? const FaIcon(FontAwesomeIcons.eye): const FaIcon(FontAwesomeIcons.eyeSlash),
                            ),
                          ],
                        )
                      ),
                    ),
                  ),
                  ClipRRect(
                    borderRadius: BorderRadius.circular(15),
                    child: Stack(
                      children: <Widget>[
                        Positioned.fill(
                          child: Container(
                            decoration: const BoxDecoration(
                              gradient: LinearGradient(
                                colors: <Color>[
                                  Color(0xFF0D47A1),
                                  Color(0xFF1976D2),
                                  Color(0xFF42A5F5),
                                ],
                              ),
                            ),
                          ),
                        ),
                        TextButton(
                          style: TextButton.styleFrom(
                            foregroundColor: Colors.white,
                            padding: const EdgeInsets.all(16.0),
                            textStyle: const TextStyle(fontSize: 20),
                          ),
                          onPressed: () {validate();},
                          child: const Text('Đăng kí'),
                        ),
                      ],
                    ),
                  ),
                  TextButton(onPressed: (){Navigator.pop(context);}, child: const Text('Đăng nhập'))
                ].map((Widget e) { 
                  return Padding(
                    padding: EdgeInsets.only(bottom: MediaQuery.of(context).size.height * 0.02),
                    child: e
                  );
                }).toList(),
              ),
            ),
            Visibility(
              visible: loading,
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
        )
      ),
    );
  }

}