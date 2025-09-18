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
import Car from "../assets/Car.png"
import Bike from "../assets/Bike.png"
import Car7 from "../assets/Car7.png"
const FooterChoseTypeAndBooking = ({ navigation,duration,distance, HandleBooking, isBookingAble ,isOrderCreated }) => {
    const [selectedItem, setSelectedItem] = useState([]);
    console.log("distance")
    console.log(distance)
    const [money, setMoney] = useState(10000);
    const data = [
        { id: 1, name: 'Car' },
        { id: 2, name: 'Bike' },
        { id: 3, name: 'Car7' },
        // Add more items as needed
      ];
      const handleItemPress = (item) => {
        setSelectedItem([item]);
      };
 
      const renderItem = ({ item }) => {
        
        const isSelected = selectedItem.some((obj) => obj.id === item.id);
        var imgSrc = null;
        var rate = 1.0
        switch(item.name){
            case "Car" :
                imgSrc = Car
                rate = 1.5
                break
            case "Bike" :
                imgSrc = Bike
                rate = 1.0
                break
            case "Car7" :
                imgSrc = Car7
                rate = 1.8
                break  
        }
        // console.log(distance)
        // console.log(money*distance*rate)
        return (
          <TouchableOpacity
            style={[styles.item, isSelected && styles.selectedItem]}
            onPress={() => handleItemPress(item)}
          >
            <View style={[styles.rowContainer,{flex: 1 , justifyContent: "space-between"}]}>
                <Image style={[styles.image]} source={imgSrc} />
                <View style={{alignItems: "center",justifyContent:"center"}}>
                    <Text >{item.name}</Text>
                </View>
                <View style={{alignItems: "center",justifyContent:"center"}}>
                    <Text >{money*distance*rate}</Text>
                </View>
            </View>
          </TouchableOpacity>
        );
      };
    return (
        <View style={[styles.footerContainer]}>
            {isBookingAble ? 
            <View style={[styles.colContainer,{width: "100%"}]}>
                <View style={{width: "100%"}}>
                    <FlatList
                        data={data}
                        renderItem={renderItem}
                        keyExtractor={(item) => item.id.toString()}
                        ItemSeparatorComponent={() => <View style={styles.separator} />}
                    />
                </View>
                <TouchableOpacity style={styles.button} onPress={()=>HandleBooking("a")}>
                    <Text style={styles.buttonText}>Booking</Text>
                </TouchableOpacity>
            </View>:
            <View style={[styles.colContainer,{width: "100%"}]}>
                <View style={styles.buttonDisable} onPress={()=>HandleBooking("b")}>
                    <Text style={styles.buttonText}>....</Text>
                </View>
            </View>}
                
        </View>
    );
};

const styles = StyleSheet.create({
    center:{
        flex: 1, 
        alignItems: 'center', 
        justifyContent: 'center',
    },
    footerContainer: {
        flex: 1, 
        alignItems: 'center', 
        justifyContent: 'center',
        width :"100%",
        position: "absolute",
        // height: "100%",
        backgroundColor: "#00b04e",
    //   shadowColor: "black",
    //   shadowOffset: { width: 2, height: 2 },
    //   shadowOpacity: 0.5,
    //   shadowRadius: 4,
    //   elevation: 4,
    //   padding: 8,
    //   borderRadius: 8,

        bottom: 0,
    },
    image:{
        width: 40,
        height: 40
    },
    button:{
        // backgroundColor: "#eee",
        width: "100%",
        alignItems:"center",
        paddingVertical:10
    },
    buttonText: {
        color: "white"
    },
    buttonDisable:{
        backgroundColor: "gray",
        width: "100%",
        paddingVertical:10,
        alignItems:"center",
    },
    rowContainer : {
        flexDirection: 'row'
    },
    colContainer : {
        flexDirection: 'column',
    },
    icon:{
        position: "absolute",
        top: 12,
        left: 18
    },
    item: {
        width: "100%",
        padding: 10,
        borderBottomWidth: 1,
        backgroundColor: 'white',
    },
    selectedItem: {
        backgroundColor: "#ebf9f9",
    },
    separator: {
        height: 0, // Set the separator height to 0 to remove lines
        backgroundColor: 'transparent',
      },
  });

export default FooterChoseTypeAndBooking;