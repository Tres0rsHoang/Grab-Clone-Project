import React from 'react';
import { ScrollView,View, Text, StyleSheet,Image } from 'react-native';
import ItemMenu from './components/itemMenu';
import AboutUs from './components/aboutUs';
const menu = [
    {
        title: "Car"
    },
    {
        title: "Bike"
    }
    
]
const Content = ({navigation}) => {
  return (
    <ScrollView contentContainerStyle={[styles.container]}>
        <View style={styles.content}>
            <View style={styles.line} />
            <View  style={[styles.colContainer,styles.menu]}>
                <Text style={styles.contentText}>Book Device</Text>
                <View style={[styles.rowContainer,styles.menu]}>
                    {
                        menu.map((item)=>{
                            return <ItemMenu title={item.title} key={item.title} navigation={navigation}/>
                        })
                    }
                </View>
            </View>
            <View style={styles.line} />
            <View style={[styles.hotlineSection,styles.rowContainer]}>
                <Image source={require('../assets/Hotline.png')} style={styles.imageHotline} />
                <View style={[styles.colContainer,styles.bodyHotLine]}>
                    <Text style={[styles.textHotline]}>Hotline</Text>
                    <Text >092.222.1234</Text>
                </View>
            </View>
            <View style={styles.line} />
            <AboutUs/>
        </View>
    </ScrollView>
  );
};

const styles = StyleSheet.create({
    container: {
        flexGrow: 1,             // Allow content to grow vertically
        justifyContent: 'center',
        alignItems: 'center',
        paddingVertical: 0,
        width: "100%",
        paddingHorizontal: 0
    },
    content: {
        alignItems: 'center',
      },
    menu: {
        width: "100%",
        padding: 20,
        backgroundColor: "white"
    },
    hotlineSection: {
        width: "100%",
        // height: 100,
        padding: 30,
        backgroundColor: "white",
        justifyContent: 'space-between',
    },
    bodyHotLine: {
        flex: 1,
        alignItems: 'center',
        justifyContent: 'center',
    },
    textHotline:{
        fontSize: 20,
        fontWeight: "bold",
        marginBottom: 10
    },
    imageHotline:{
        marginLeft: 20, 
        width: 120,
        height: 120
    },
    contentText: {
        fontSize: 18,
    },
    rowContainer : {
        flexDirection: 'row'
    },
    colContainer : {
        flexDirection: 'column'
    },
    line: {
        height: 1,
        width: 360,
        backgroundColor: 'gray',
    },
});

export default Content;