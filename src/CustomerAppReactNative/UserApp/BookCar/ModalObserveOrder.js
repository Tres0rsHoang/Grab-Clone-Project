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
TouchableWithoutFeedback,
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
import { statusOrder } from "../HomePage/homePage.js";

const ModalObserveOrder = ({ navigation,informationOrder, Status,statusId, isOrdered,cancelOrder,isModalInfoOrderVisible ,toggeleModalInfo,completeOrder}) => {
    useEffect(()=>{
        console.log(informationOrder)
    },[informationOrder])
    return (
        <Modal
            animationType="slide"
            transparent={true}
            visible={isModalInfoOrderVisible}
            onRequestClose={toggeleModalInfo}
        >
            <TouchableWithoutFeedback onPress={toggeleModalInfo}>
                <View style={[styles.modalContainer]}>
                    <View style={[styles.footerContainer]}>
                        <View style={[styles.colContainer,styles.info]}>
                            <Text style={[styles.title]}>Order Information</Text>
                            <View style={[styles.inforOrder]}>
                                {statusId==statusOrder.Created && 
                                    <View style={[styles.rowContainer, {justifyContent:"center"}]}>
                                            <Text>Waiting For Driver</Text>
                                    </View>
                                }
                                {statusId==statusOrder.Delivered && 
                                    <View style={[styles.rowContainer, {justifyContent:"center"}]}>
                                            <Text>UnderWait</Text>
                                    </View>
                                }
                                {   
                                    informationOrder && statusId!=statusOrder.Created &&
                                    <View style={[styles.colContainer]}>
                                        <View style={[styles.rowContainer,styles.rowInfo]}>
                                            <Text style={[styles.titleRow]}>Driver Name: </Text>
                                            <Text>{informationOrder.name}</Text>
                                        </View>
                                        <View style={[styles.rowContainer,styles.rowInfo]}>
                                            <Text style={[styles.titleRow]}>Number Phone: </Text>
                                            <Text>{informationOrder.phone}</Text>
                                        </View>
                                    </View>
                                }
                                {
                                    Status && 
                                    <View style={[styles.colContainer]}>
                                        <View style={[styles.rowContainer,styles.rowInfo]}>
                                            <Text style={[styles.titleRow]}>Order Status: </Text>
                                            <Text>{Status}</Text>
                                        </View>
                                    </View>
                                }
                            </View>
                            <View style={[styles.rowContainer]}>
                                {
                                    [statusOrder.Accepted,statusOrder.Delivered].includes(statusId) ?
                                <TouchableOpacity style={[styles.button,styles.buttonContact]}
                                    onPress={() => Linking.openURL(`tel:${123}`)}>
                                    <Text style={styles.textLogin}>Contact Driver</Text>
                                </TouchableOpacity>
                                :
                                <TouchableOpacity style={[styles.button,styles.buttonContact,{backgroundColor:'gray'}]}
                                    >
                                    <Text style={styles.textLogin}>Contact Driver</Text>
                                </TouchableOpacity>
                                }

                                {
                                    statusId == statusOrder.Completed ? 
                                <TouchableOpacity style={[styles.button,styles.buttonCancel,{backgroundColor:'green'}]}
                                    onPress={() => completeOrder()}>
                                    <Text style={[{color:'white'}]}>Complete Order</Text>
                                </TouchableOpacity>
                                    :
                                <TouchableOpacity style={[styles.button,styles.buttonCancel]}
                                    onPress={() => cancelOrder()}>
                                    <Text style={styles.textSignUp}>Cancel Order</Text>
                                </TouchableOpacity>
                                }
                            </View>
                        </View>
                    </View>
                </View>
            </TouchableWithoutFeedback>
        </Modal>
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
        bottom: 50,
        padding:20,
        borderRadius: 25
    },
    modalContainer: {
        flex: 1,
        
        justifyContent: 'flex-end',
        alignItems: 'center',
        backgroundColor: 'rgba(0, 0, 0, 0.5)',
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

export default ModalObserveOrder;