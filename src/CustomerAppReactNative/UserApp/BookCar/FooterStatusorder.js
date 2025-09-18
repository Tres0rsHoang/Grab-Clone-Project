import {
    GooglePlaceDetail,
    GooglePlacesAutocomplete,
  } from "react-native-google-places-autocomplete";
import React, { useEffect, useState ,useRef} from 'react';
import MapView, {Marker,Circle,Callout,LatLng,PROVIDER_GOOGLE} from 'react-native-maps';

import Constants from "expo-constants";
import MapViewDirections from "react-native-maps-directions";
import {
StyleSheet,
View,
Dimensions,
Text,
TouchableOpacity,
Modal,
ScrollView,
FlatList,
Image
} from "react-native";
import * as Location from 'expo-location';
import Icon from 'react-native-vector-icons/FontAwesome';
import InputAutocomplete from "./InputAutocomplete.js";
// import { View, Text,Image,Modal, StyleSheet,TouchableOpacity } from 'react-native';

import {Linking} from 'react-native'

const FooterStatusorder = ({ navigation ,Status,toggeleModalInfo }) => {
    console.log(Status)
    return (
        <TouchableOpacity style={[styles.footerContainer]} onPress={toggeleModalInfo}>
            <View style={[styles.rowContainer,styles.rowInfo]}>
                <Text style={[styles.titleRow]}>Order Status: </Text>
                <Text>{Status}</Text>
            </View>
            
        </TouchableOpacity>
    );
};

const styles = StyleSheet.create({
    footerContainer: {
        flex: 1, 
        alignItems: 'center', 
        justifyContent: 'center',
        width :"100%",
        position: "absolute",
        // height: "100%",
        backgroundColor: "#fff",
        bottom: 10,
        padding:20,
        borderRadius: 25
    },
    info:{
        flex: 1,
        width :"100%",
        alignItems: 'center', 
        justifyContent: 'center',
        backgroundColor: "#ebf9f9",
        paddingBottom: 15,
        borderRadius: 25
    },
    inforOrder: {
        // backgroundColor: "lightgray",
        padding: 10,
        marginTop: 20,
        marginBottom: 20
    },
    rowInfo: {
        display: "flex",
        justifyContent: "space-between",
        padding: 0,
        margin: 5
    },
    titleRow: {
        marginRight: 40
    },
    title: {
        fontWeight: "bold",
        fontSize: 20,
        padding: 5,
        marginTop: 5 
    },
    rowContainer : {
        flexDirection: 'row'
    },
    colContainer : {
        flexDirection: 'column',
    },
    button: {
        width: '40%',               // Button width as 40% of the container width
        paddingVertical: 15,
        borderRadius: 30,           // Apply border radius for rounded corners
        alignItems: 'center',
        margin: 5
    },
    buttonCancel: {
        backgroundColor: "red",
    },
    buttonContact: {
        backgroundColor: "#fff",
    },
   
  });

export default FooterStatusorder;