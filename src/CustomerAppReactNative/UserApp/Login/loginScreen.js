import React, { useContext, useEffect, useState } from 'react';
import { Alert,View, Text, TextInput,StyleSheet,TouchableOpacity, Button } from 'react-native';
import {BASE_URL,IS_DEV,DEV_URL} from "@env"
import axios from 'axios';
import AsyncStorage from '@react-native-async-storage/async-storage';
import { CurrentInfo } from '../store';

export default function LoginScreen({ navigation }) {
    const {token,setToken} = useContext(CurrentInfo)
    const [email, setEmail] = useState('');
    const [password, setPassword] = useState('');
    useEffect(()=>{
        const AutoLogin =  async()=>{
            const getData = async()=>{
                var emailStorage =  await AsyncStorage.getItem('email') || " "
                var passwordStorage = await AsyncStorage.getItem('password') || " "
                console.log(emailStorage)
                console.log(passwordStorage)
                setEmail(pre=>emailStorage)
                setPassword(pre=>passwordStorage) 
            }
            await getData()
            if(email && password){
                handleLogin()
            }
        }
        AutoLogin()
    },[])
    const remember = async () => {
        try {
          await AsyncStorage.setItem('email', email);
          await AsyncStorage.setItem('password', password);
          console.log('Data saved successfully.');
        } catch (error) {
          console.error('Error saving data:', error);
        }
    };
    const handleLogin = async () => {
        remember();
        await axios.post(`${IS_DEV?DEV_URL:BASE_URL}/api/auth`, {
            email: email.trim(),
            password: password.trim(),
        }).then(res=>{
            if(res.status == 200){
                Alert.alert(
                    'Login Success',
                    'Have a good day',
                    [
                      {
                        text: 'OK',
                        onPress: () => console.log('OK Pressed'),
                      },
                    ],
                    { cancelable: false }
                  );
                setToken(pre=>res.data.token)
                navigation.replace("Home")
            }else{
                Alert.alert(
                    'Login Fail',
                    'Wrong user name or password',
                    [
                      {
                        text: 'OK',
                        onPress: () => console.log('OK Pressed'),
                      },
                    ],
                    { cancelable: false }
                  );
            }
        }).catch((err)=>{
            Alert.alert(
                'Login Fail',
                'Wrong user name or password',
                [
                  {
                    text: 'OK',
                    onPress: () => console.log('OK Pressed'),
                  },
                ],
                { cancelable: false }
              );
        });
    };
  
    return (
        <View style={[styles.container,styles.colContainer]}>
            <View style={[{padding: 5, height: "100%"},styles.container]}>
                <View style={{flex: 1,justifyContent:"flex-start"}}>
                    <View>
                        <Text style={styles.title}>Email</Text>
                    </View>
                    <View style={[styles.form,styles.rowContainer]}>
                        <TextInput
                            style={styles.input}
                            placeholder="Enter your email"
                            keyboardType="email-address"
                            value={email}
                            onChangeText={(text) => setEmail(text)}
                        />
                    </View>
                    <View>
                        <Text style={styles.title}>Password</Text>
                    </View>
                    <View style={[styles.form,styles.rowContainer]}>
                        <TextInput
                            style={styles.input}
                            placeholder="Enter your password"
                            keyboardType="visible-password"
                            value={password}
                            onChangeText={(text) => setPassword(text)}
                        />
                    </View>
                </View>
                <View style={[styles.footer,styles.rowContainer]}>
                    <View style={[{justifyContent: 'center',alignItems: 'center',},styles.colContainer]}>
                        <Text style={[{color:"#3f3f3f", padding: 5, marginBottom:10,fontSize:16}]}>Dont have account
                            <Text style={{fontWeight: "bold",color:"blue"}} onPress={()=>{navigation.navigate('SignUp')}}>
                                {" Sign Up "}
                            </Text>
                        </Text>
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