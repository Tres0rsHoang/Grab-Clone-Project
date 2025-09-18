import React from 'react';
import { View, Text,Image, StyleSheet,SafeAreaView,TouchableOpacity } from 'react-native';
import Car from "../../assets/Car.png"
import Bike from "../../assets/Bike.png"
const AboutUs = () => {
    return (
        <View style={[styles.rowContainer,styles.container]}>
            <View style={[styles.colContainer]}>
                <Text style={{fontSize:20,fontWeight:"bold"}}>About Us</Text>
                <View style={[styles.colContainer]}>
                    <View style={[styles.rowContainer,styles.item]}>
                        <Image source={require('../../assets/thong.jpg')} style={styles.ImageAboutUs} />
                        <View style={styles.name}>
                            <Text style={styles.textName}>Vo Minh Thong</Text>
                        </View>
                    </View>
                    <View style={[styles.rowContainer,styles.item]}>
                        <Image source={require('../../assets/hqb.png')} style={styles.ImageAboutUs} />
                        <View style={styles.name}>
                            <Text style={styles.textName}>Hoang Quoc Bao</Text>
                        </View>
                    </View>
                    <View style={[styles.rowContainer,styles.item]}>
                        <Image source={require('../../assets/vts.jpg')} style={styles.ImageAboutUs} />
                        <View style={styles.name}>
                            <Text style={styles.textName}>Vo Thanh Suong</Text>
                        </View>
                    </View>
                    <View style={[styles.rowContainer,styles.item]}>
                        <Image source={require('../../assets/nh.png')} style={styles.ImageAboutUs} />
                        <View style={styles.name}>
                            <Text style={styles.textName}>Nguyen Hieu</Text>
                        </View>
                    </View>
                </View>
            </View>
        </View>
        
    );
};

const styles = StyleSheet.create({
    container: {
        flex: 1,
        alignItems: 'center',
        justifyContent: 'flex-start',
        width: 360,
        backgroundColor: "white",
        padding: 20,
        // marginBottom: 95
    },
    ImageAboutUs: {
        
        width: 80,
        height: 80,
        borderRadius: 40,
    },
    item: {
        marginTop: 10,
        padding: 10,
        width: '100%'
    },
    name: {
        alignItems: "center",
        justifyContent: "center",
        padding:20,
        marginLeft: 10
    },
    textName: {
        fontSize: 13,
        fontWeight: "bold",
    },
    image: {
        width: 50,
        height: 50
    },
    contentText: {
        fontSize: 18,
    },
    rowContainer : {
        flexDirection: 'row',
        width: '100%'
    },
    colContainer : {
        flexDirection: 'column',
    },
});

export default AboutUs;