import React, { useState,useEffect, useContext } from 'react';
import { View, Text, TextInput, Button,Image ,StyleSheet, StatusBar } from 'react-native';

import { useNavigation } from '@react-navigation/native';

export default SplashScreen = () => {
  const navigation = useNavigation()
  // const {docId,setDocId} = useContext(CurrentInfo)
    useEffect(() => {
      // console.log(docId)
      // Simulate an initialization process
      setTimeout(() => {
        // Navigate to the main screen after the splash screen duration
        navigation.replace('Login'); // You should replace 'MainScreen' with the actual name of your main screen component
      }, 3000); // Adjust the duration as needed (in milliseconds)
    }, []);
  
    return (
      <View style={styles.container}>
        <StatusBar hidden />
        {/* Replace 'splash_image.png' with your actual image asset */}
        <Image source={require('./assets/Grab_Logo_PNG2.png')} style={styles.image} />
      </View>
    );
};
  
const styles = StyleSheet.create({
    container: {
        flex: 1,
        justifyContent: 'center',
        alignItems: 'center',
        backgroundColor: '#fff',
    },
    image: {
        width: 200,
        height: 200,
        resizeMode: 'contain',
    },
});