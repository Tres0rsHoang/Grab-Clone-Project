import React, { useState } from 'react';
import { View, Text, TextInput,StyleSheet,TouchableOpacity, Button } from 'react-native';
export default function LoginScreen({ navigation }) {
    const [phoneNumber, setPhoneNumber] = useState('');
  
    const handleLogin = () => {
        // Implement your login logic here
        // You can use the `phoneNumber` state to send the user's phone number for verification
        console.log(`Logging in with phone number: ${phoneNumber}`);
        navigation.navigate('CodeSms',{numPhone: phoneNumber})
    };
  
    return (
        <View style={[styles.container,styles.colContainer]}>
            <View style={[{padding: 5, height: "100%"},styles.container]}>
                <View style={{flex: 1,justifyContent:"flex-start"}}>
                    <View>
                        <Text style={styles.title}>Mobile</Text>
                    </View>
                    <View style={[styles.form,styles.rowContainer]}>
                        <TextInput
                            style={styles.input}
                            placeholder="Enter your phone number"
                            keyboardType="phone-pad"
                            value={phoneNumber}
                            onChangeText={(text) => setPhoneNumber(text)}
                        />
                    </View>
                </View>
                <View style={[styles.footer,styles.rowContainer]}>
                    <View style={[{justifyContent: 'center',alignItems: 'center',},styles.colContainer]}>
                        <Text style={[{color:"#3f3f3f", padding: 5, marginBottom:10,fontSize:16}]}>Send me a verification code through 
                            <Text style={{fontWeight: "bold",color:"black"}}>
                                {" SMS "}
                            </Text>
                        message</Text>
                        <TouchableOpacity style={[styles.button,styles.buttonSignUp]}
                            onPress={handleLogin}>
                            <Text style={styles.textSignUp}>Next</Text>
                        </TouchableOpacity>
                    </View>
                    
                </View>
            </View>
        </View>
    );
  }
  const styles = StyleSheet.create({
    container: {
      flex: 1,
      paddingTop: 10,
      justifyContent: 'center',
      alignItems: 'center',
      backgroundColor: "white"
    //   paddingLeft: 10,
    //   paddingRight: 10,
    },
    footer: {
        position: 'absolute',
        bottom: 0,            // Position it at the bottom of the screen
        // width: '100%', 
        // padding:0,
        // alignItems: 'center',
        justifyContent: 'center',
    },
    title: {
      fontSize: 16,
      marginBottom: 20,
    },
    form: {
      width: '80%',
      justifyContent: 'center',
      alignItems: 'center',
    },
    input: {
      width: '100%',
      height: 40,
      borderColor: '#ccc',
      borderWidth: 0,
      borderBottomWidth:1,
      borderBottomColor: "black",
      borderRadius: 5,
      marginBottom: 20,
      paddingHorizontal: 10,
      fontSize: 16
    },
    buttonText: {
      color: '#fff',
      fontWeight: 'bold',
    },
    rowContainer : {
        flexDirection: 'row',
        width: '100%'
    },
    colContainer : {
        flexDirection: 'column',
        width: '100%'
    },
    textSignUp : {
        color: '#fff',
        fontSize: 16,
        fontWeight: 'bold',
    },
    buttonSignUp: {
        backgroundColor: "#00b04e",
        marginBottom: 25
    },
    button: {
        width: '85%',               // Button width as 40% of the container width
        paddingVertical: 17,
        borderRadius: 30,           // Apply border radius for rounded corners
        alignItems: 'center',
    },
  });