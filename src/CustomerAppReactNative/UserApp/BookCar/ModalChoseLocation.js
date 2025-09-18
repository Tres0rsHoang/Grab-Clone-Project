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
} from "react-native";
import * as Location from 'expo-location';
import Icon from 'react-native-vector-icons/FontAwesome';
import InputAutocomplete from "./InputAutocomplete.js";
// import { View, Text,Image,Modal, StyleSheet,TouchableOpacity } from 'react-native';

const ModalChoseLocation = ({ navigation ,onPlaceSelected,isCurrent,destinatiAddress }) => {
    const [isCurrentState, setIsCurrent] = useState(isCurrent);
    const [duration, setDuration] = useState(0);
    
    return (
        // <Modal
        //     animationType="slide"
        //     transparent={true}
        //     visible={isModalVisible}
        //     onRequestClose={toggleModal}
        // >
            <View style={styles.searchContainer}>
                <View style={[styles.rowContainer]}>
                    <View style={[{width : "18%"},styles.center]}>
                        <TouchableOpacity style={styles.icon} >
                            <Icon style={[]} onPress={()=>{
                                console.log("Home")
                                navigation.navigate("Home")
                            }} name="arrow-left" size={25} color="white" />
                        </TouchableOpacity>
                    </View>
                    <View style={[styles.colContainer,{width : "80%",paddingRight: 10}]}>
                        {
                            isCurrent &&
                            <InputAutocomplete
                            placeholder={"Pick up at?"}
                            initValue={isCurrentState?"Current Location":""}
                            onPlaceSelected={(details) => {
                                onPlaceSelected(details, "origin");
                            }}
                        />
                        }
                        <InputAutocomplete
                            placeholder={"Where to?"}
                            onPlaceSelected={(details) => {
                                onPlaceSelected(details, "destination");
                            }}
                            initValue={destinatiAddress?destinatiAddress:""}
                        />
                    </View>
                </View>
                {/* <ScrollView contentContainerStyle={[styles.content]}>
                    <View style={styles.content}>
                        
                    </View>
                </ScrollView> */}
                {/* <View style={[styles.footer]}>
                    <TouchableOpacity style={styles.button} onPress={traceRoute}>
                    <Text style={styles.buttonText}>Trace route</Text>
                    </TouchableOpacity>
                </View> */}
            </View>
        // </Modal>
    );
};

const styles = StyleSheet.create({
    center:{
        flex: 1, 
        alignItems: 'center', 
        justifyContent: 'center',
    },
    searchContainer: {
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
        top: 0,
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
    }
  });

export default ModalChoseLocation;