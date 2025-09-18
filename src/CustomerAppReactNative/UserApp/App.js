import React, { useState,useEffect, createContext, useContext, useMemo } from 'react'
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
import { initializeApp } from 'firebase/app';
import {
  collection,addDoc,updateDoc,getDoc,query,orderBy,onSnapshot,getDocs
} from 'firebase/firestore'
import { db } from "./config/firebase";
import { CurrentInfo } from './store'
import SignUpScreen from './Login/signUpScreen'

const Stack = createStackNavigator()

// Initialize Firebase
export default function App() {
  const [docId,setDocId] =  useState("")
  const [token,setToken] = useState("")
  const [currentOrderId,setCurrentOrderId] = useState("")
  useEffect(()=>{
    console.log("Update docid")
    console.log(docId)
  },[docId])
  
  useEffect(()=>{
    console.log("Update token")
    console.log(token)
  },[token])

  
  
  
  return (
    <CurrentInfo.Provider value={{docId, setDocId,token,setToken,currentOrderId,setCurrentOrderId}}>
      <NavigationContainer>
        <Stack.Navigator initialRouteName="Splash">
          <Stack.Screen name="Splash" component={splashScreen} options={{ headerShown: false }}/>
          <Stack.Screen name="Login" component={LoginScreen} options={{ headerTitle: "Get Started" ,headerTitleAlign:"center"}}/>
          <Stack.Screen name="SignUp" component={SignUpScreen} options={{ headerTitle: "Get Started",headerTitleAlign:"center" }}/>
          <Stack.Screen name="CodeSms" component={CodeSMS} options={{ headerTitle: "" }} />
          <Stack.Screen name="Home" component={HomeScreen} options={{ headerShown: false }}/>
          <Stack.Screen name="Map" component={MapBooking}  options={{ headerShown: false }}/>
        </Stack.Navigator>
      </NavigationContainer>
    </CurrentInfo.Provider>
  )
}
