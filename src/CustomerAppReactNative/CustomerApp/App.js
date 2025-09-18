import React, { useState,useEffect } from 'react'
import { View,SafeAreaView, Text, TextInput, Button } from 'react-native'
import { createStackNavigator } from '@react-navigation/stack'
import { NavigationContainer } from '@react-navigation/native'
import splashScreen from './splashScreen'
import LoginScreen from './Login/loginScreen'
import HomeScreen from './HomePage/homePage'
import CodeSMS from './Login/CodeSms'
import GetCurrentGPS from './BookCar/GetCurrentGPS'
import MapBooking from './BookCar/MapBooking'
import messaging from "@react-native-firebase/messaging"
import {GOOGLE_API_KEY} from "@env"
const Stack = createStackNavigator()


const requestPermission = async () => {
  const authStatus = await messaging().requestPermission()
  const enabled =
    authStatus === messaging.AuthorizationStatus.AUTHORIZED || authStatus === messaging.AuthorizationStatus.PROVISIONAL

  if (enabled) {
    console.log('Authorization status:', authStatus)
  }
  const token =  messaging().getToken()
    console.log(token)
}
export default function App() {


  useEffect(() => {
    requestPermission();
    
  }, []);
 
  
  return (
    <NavigationContainer>
      <Stack.Navigator initialRouteName="Splash">
        <Stack.Screen name="Splash" component={splashScreen} options={{ headerShown: false }}/>
        <Stack.Screen name="Home" component={HomeScreen} options={{ headerShown: false }}/>
        <Stack.Screen name="Login" component={LoginScreen} options={{ headerTitle: "Get Started" ,headerTitleAlign:"center"}}/>
        <Stack.Screen name="SignUp" component={LoginScreen} options={{ headerTitle: "Get Started",headerTitleAlign:"center" }}/>
        <Stack.Screen name="CodeSms" component={CodeSMS} options={{ headerTitle: "" }} />
        <Stack.Screen name="Map" component={MapBooking}  options={{ headerShown: false }}/>
      </Stack.Navigator>
    </NavigationContainer>
  )
}
