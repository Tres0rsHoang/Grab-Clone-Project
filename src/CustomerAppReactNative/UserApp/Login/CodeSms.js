import React, { useState } from 'react';
import { View, Text, TextInput,StyleSheet,TouchableOpacity, Button } from 'react-native';
export default function CodeSMS({ navigation ,route }) {
    const numPhone = route.params?.numPhone;
    const [codeSms, setCodeSms] = useState('');
  
    const handleFilled = () => {
        // Handle the case when the input is filled
        console.log('Input is filled:', codeSms);
      };
  
    return (
        <View style={[styles.container,styles.colContainer]}>
            <View style={[{padding: 5, height: "100%"},styles.container]}>
                <View style={{flex: 1,justifyContent:"flex-start"}}>
                    <View style={{padding:10}}>
                        <Text style={styles.title}>Enter the 6-digit code sent to 
                            <Text style={{fontWeight: "bold", color: "blue", marginLeft: 5}}>{numPhone? " "+numPhone+" ": " "}</Text>
                            by SMS
                        </Text>
                        
                    </View>
                    <View style={[styles.form,styles.rowContainer]}>
                        <TextInput
                            style={styles.input}
                            placeholder="000000"
                            keyboardType="phone-pad"
                            value={codeSms}
                            onChangeText={(text) =>{
                                setCodeSms(text)
                                if (text.trim() !== '') {
                                    handleFilled();
                                }
                            }}
                        />
                    </View>
                </View>
                <View style={[styles.footer,styles.colContainer]}>
                    <Text style={styles.title}>Didn't get a code?</Text>
                    <Text style={[styles.title , {color: "blue"}]}>Get new code</Text>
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
        flex: 1,
        position: 'absolute',
        bottom: 0,            // Position it at the bottom of the screen
        // width: '100%', 
        // padding:0,
        alignItems: 'center',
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
        // borderColor: '#ccc',
        // borderWidth: 1,
        borderWidth: 0,      // Set the border width to 0 to remove the border
        // borderColor: 'none', // Optional: Set the border color to none
        borderRadius: 5,
        marginBottom: 20,
        paddingHorizontal: 10,
        fontSize: 30,
        // backgroundColor: "gray"
    },
    button: {
      backgroundColor: '#3498db',
      borderRadius: 5,
      paddingVertical: 10,
      paddingHorizontal: 0,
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
    },
    textSignUp : {
        color: '#fff',
        fontSize: 16,
        fontWeight: 'bold',
    },
    buttonSignUp: {
        backgroundColor: "#00b04e",
    },
    button: {
        width: '100%',               // Button width as 40% of the container width
        paddingVertical: 15,
        borderRadius: 30,           // Apply border radius for rounded corners
        alignItems: 'center',
    },
  });