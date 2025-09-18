import React, { useContext, useState } from 'react';
import { View,SafeAreaView, Modal,Text,TouchableWithoutFeedback, TouchableOpacity,StyleSheet,Image } from 'react-native';
import Icon from 'react-native-vector-icons/FontAwesome';
import ModalLoginSignUp from './ModalLoginSignUp';
import { CurrentInfo } from '../store';
const Header = ({ navigation }) => {
    const [isModalVisible, setModalVisible] = useState(false);
    const {token,setToken} = useContext(CurrentInfo)
    const toggleModal = () => {
        setModalVisible(!isModalVisible);
    };
    const handleLogout = ()=>{
        setToken("");
        navigation.navigate("Login")
    }
    return (
        <View style={[styles.rowContainer,styles.container]}>
            <SafeAreaView style={[styles.colContainer,styles.heading]}>
                <Text style={[styles.title ,{width: '80%'}]}>Xin chao, Welcome to the App</Text>
                <Text style={{color: '#fff'}} 
                    onPress={()=>handleLogout}>
                        Logout..
                        <Icon name="arrow-circle-right" size={15} color="white" />
                </Text>
            </SafeAreaView>
            <SafeAreaView style={[styles.colContainer ,styles.logo]}>
                <Image source={require('../assets/HomePerson.png')} style={styles.image} />
            </SafeAreaView>
            <ModalLoginSignUp
                navigation ={navigation}
                isModalVisible={isModalVisible}
                toggleModal={toggleModal}
            >
            </ModalLoginSignUp>
        </View>
    );
};

const styles = StyleSheet.create({
    container: {
        backgroundColor: '#00b04e',
        padding: 20,
        paddingTop: 40,
        paddingBottom: 20,
        alignItems: 'center',
        width: '100%'
    },
    rowContainer : {
        flexDirection: 'row'
    },
    colContainer : {
        flexDirection: 'column'
    },
    heading: {
        width: '70%',
        color: 'white'
    },
    image :{
        width: 120,
        height: 100,
    },
    logo: {
        flex: 1,
        justifyContent: 'center',
        alignItems: 'center',
    },
    title: {
        color: '#fff',
        fontSize: 20,
    },
    modalContainer: {
        flex: 1,
        
        justifyContent: 'flex-end',
        alignItems: 'center',
        backgroundColor: 'rgba(0, 0, 0, 0.5)',
    },
    modalContent: {
        backgroundColor: '#fff',
        padding: 20,
        borderTopLeftRadius: 20,    // Apply top-left border radius
        borderTopRightRadius: 20,   // Apply top-right border radius
        width: "100%",
        height: "73%",
    },
    closeButton: {
        marginTop: 20,
        padding: 10,
        backgroundColor: '#e74c3c',
        borderRadius: 5,
        alignItems: 'center',
    },
    textLogin: {
        color: '#203b36',
        fontSize: 16,
        fontWeight: 'bold',
    },
    button: {
        width: '85%',               // Button width as 40% of the container width
        paddingVertical: 15,
        borderRadius: 30,           // Apply border radius for rounded corners
        alignItems: 'center',
    },
    textSignUp : {
        color: '#fff',
        fontSize: 16,
        fontWeight: 'bold',
    },
    buttonLogin: {
        backgroundColor: "#ebf9f9",
    },
    buttonSignUp: {
        backgroundColor: "#00b04e",
    },
});

export default Header;