
import React, { useState,useEffect } from 'react';
import { View,SafeAreaView, Text, TextInput, Button,Image ,StyleSheet, StatusBar } from 'react-native';
import Footer from './footer';
import Header from './header';
import Content from './content';

export default function HomeScreen({ navigation }) {
    return (
      <View style={{ flex: 1, alignItems: 'center', justifyContent: 'center',width :"100%" }}>
        <Header navigation={navigation}/>
        <Content navigation={navigation}/>
        <Footer navigation={navigation}/>
      </View>
    );
  }
  