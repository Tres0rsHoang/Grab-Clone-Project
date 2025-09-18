import React from 'react';
import { View, Text,Image, StyleSheet,TouchableOpacity } from 'react-native';
import Car from "../../assets/Car.png"
import Bike from "../../assets/Bike.png"
const ItemMenu = ({src,title,navigation}) => {
    const IconPress = ()=>{
        console.log("Map")
        navigation.navigate('Map')
    }
    return (
        <View style={[styles.container,styles.colContainer,styles.item]}>
            <TouchableOpacity onPress={()=>IconPress()}>
                <View style={styles.colContainer}>
                    {
                        title=="Car" ?
                        <Image source={Car} style={styles.image} /> :
                        <Image source={Bike} style={styles.image} />
                    }
                    <Text>{title}</Text>
                </View>
            </TouchableOpacity>
        </View>
    );
};

const styles = StyleSheet.create({
    container: {
        flex: 1,
        alignItems: 'center',
        justifyContent: 'center',
        width: 40,
        height: 80,
        backgroundColor: "white",
        marginLeft: 10,
        marginRight: 10,
        padding: 0,
    },
    item: {
        
    },
    image: {
        width: 50,
        height: 50
    },
    contentText: {
        fontSize: 18,
    },
    rowContainer : {
        flexDirection: 'row'
    },
    colContainer : {
        flexDirection: 'column',
        alignItems: 'center',
        justifyContent: 'center',
    },
});

export default ItemMenu;