import React from 'react';
import { View,SafeAreaView, Modal,Text,TouchableWithoutFeedback, TouchableOpacity,StyleSheet,Image } from 'react-native';

const ModalLoginSignUp = ({ navigation ,isModalVisible,toggleModal }) => {
    
    return (
        <Modal
            animationType="slide"
            transparent={true}
            visible={isModalVisible}
            onRequestClose={toggleModal}
        >
            <TouchableWithoutFeedback onPress={toggleModal}>
                <View style={styles.modalContainer}>
                    <View style={styles.modalContent}>
                        <View style={[styles.colContainer]}>
                        <Image source={require('../assets/imageModal.png')} style={styles.image} />
                            <Text style={{fontSize: 20, fontWeight: 'bold', marginTop: 20}}>Sign up now to explore</Text>
                            <Text style={{marginTop: 5, color: "gray", fontSize: 15}}>Open up to a world of everyday services and offers instantly!</Text>
                        </View>
                    </View>
                    <View style={[styles.Footercontainer ,styles.colContainer]}>
                        <TouchableOpacity style={[styles.button,styles.buttonSignUp]}
                            onPress={() => navigation.navigate('SignUp')}>
                            <Text style={styles.textSignUp}>Sign Up</Text>
                        </TouchableOpacity>
                        <TouchableOpacity style={[styles.button,styles.buttonLogin]}
                            onPress={() => navigation.navigate('Login')}>
                            <Text style={styles.textLogin}>Log In</Text>
                        </TouchableOpacity>
                    </View>
                </View>
            </TouchableWithoutFeedback>
        </Modal>
    );
};

const styles = StyleSheet.create({
    container: {
        backgroundColor: '#00b04e',
        padding: 20,
        paddingTop: 40,
        paddingBottom: 20,
        alignItems: 'center',
        width: '100%',
        fontFamily: 'Arial',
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
        width: "100%",
        height: "65%",
        borderRadius: 10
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
        height: "48%",
    },
    closeButton: {
        marginTop: 20,
        padding: 10,
        backgroundColor: '#e74c3c',
        borderRadius: 5,
        alignItems: 'center',
    },
    Footercontainer: {
        backgroundColor: '#fff',
        width: '100%',
        paddingTop: 20,
        paddingLeft: 20,
        paddingRight: 20,
        paddingBottom: 20,
        justifyContent: 'space-between',
    },
    textLogin: {
        color: '#203b36',
        fontSize: 16,
        fontWeight: 'bold',
    },
    button: {
        width: '100%',               // Button width as 40% of the container width
        paddingVertical: 16,
        borderRadius: 35,           // Apply border radius for rounded corners
        alignItems: 'center',
        marginTop: 15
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

export default ModalLoginSignUp;