
import React, { useState,useEffect, useContext } from 'react';
import { View,SafeAreaView, Text, TextInput, Button,Image ,StyleSheet, StatusBar } from 'react-native';
import Footer from './footer';
import Header from './header';
import Content from './content';
import { addDoc, collection } from 'firebase/firestore';
import { db } from '../config/firebase';
import { CurrentInfo } from '../store';

import {BASE_URL,IS_DEV,DEV_URL} from "@env"

import axios from 'axios';
export const statusOrder = {
  "Created" : 0,
  "Rejected" : 1,
  "Accepted": 2,
  "Delivered" : 3,
  "Canceled" : 4,
  "Completed" : 5,
  "NotFoundDriver": 6,
  "None" : 7
}
export default function HomeScreen({ navigation }) {
  const {docId,setDocId,token,setToken} = useContext(CurrentInfo)
    
  useEffect(()=>{
    if(!docId){
      addDoc(collection(db,'currentInfo'),
      {
        status: statusOrder.None,
        user: {
          id: null,
          fullName: null
        },
        driver: {
          latitude: null, 
          longitude: null,
          name: null,
          phone: null
        }
      }
      ).then((doc)=>{
        console.log("docId")
        console.log(doc.id)
        setDocId(doc.id) 
        axios.post(`${IS_DEV?DEV_URL:BASE_URL}/api/user/document-id`, {
          "token": doc.id
        }, {
          headers: {
            'Authorization': `Bearer ${token}`,
          }
        },).then(res=>{
          console.log("Push docID success")
        }).catch(err=>{
          console.log(err)
        })
      })
    }
    },[])
    return (
      <View style={{ flex: 1, alignItems: 'center', justifyContent: 'center',width :"100%" }}>
        <Header navigation={navigation}/>
        <Content navigation={navigation}/>
        {/* <Footer navigation={navigation}/> */}
      </View>
    );
  }
  