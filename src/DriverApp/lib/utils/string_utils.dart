class StringUtils {

  bool emailValidate(String email) {
    return RegExp(
            r'^(([^<>()[\]\\.,;:\s@\"]+(\.[^<>()[\]\\.,;:\s@\"]+)*)|(\".+\"))@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\])|(([a-zA-Z\-0-9]+\.)+[a-zA-Z]{2,}))$')
        .hasMatch(email); 
  }

  bool phoneValidate(String phone) {
    return RegExp(r'^(84|0[3|5|7|8|9])+([0-9]{8})$').hasMatch(phone);
  }

  String passwordValidate(String password) {
    if (password.length < 6) {
      return "Password phải có tối thiểu 6 kí tự";
    }

    if (!password.contains(RegExp(r'[A-Z]'))) {
      return "Password phải có ít nhất 1 kí tự in hoa";
    }

    if (!password.contains(RegExp(r'[a-z]'))) {
      return "Password phải có ít nhất 1 kí tự thường";
    }
    return "";
  }
}