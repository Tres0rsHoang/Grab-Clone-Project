import React from 'react';
import { View, Text, StyleSheet,TouchableOpacity,Button } from 'react-native';

const Footer = ({ navigation }) => {
  return (
    <View style={[styles.container ,styles.rowContainer]}>
        <TouchableOpacity style={[styles.button,styles.buttonLogin]}
            onPress={() => navigation.navigate('Login')}>
            <Text style={styles.textLogin}>Log In</Text>
        </TouchableOpacity>
        <TouchableOpacity style={[styles.button,styles.buttonSignUp]}
            onPress={() => navigation.navigate('SignUp')}>
            <Text style={styles.textSignUp}>Sign Up</Text>
        </TouchableOpacity>
    </View>
  );
};

const styles = StyleSheet.create({
    container: {
        backgroundColor: '#fff',
        paddingTop: 20,
        paddingLeft: 30,
        paddingRight: 30,
        paddingBottom: 20,
        alignItems: 'center',
        justifyContent: 'space-between',
        position: 'absolute',  // Make the footer absolute positioned
        bottom: 0,            // Position it at the bottom of the screen
        width: '100%',        // Take the full width of the screen
        borderTopLeftRadius: 10,    // Apply top-left border radius
        borderTopRightRadius: 10,   // Apply top-right border radius
    },
    button: {
        width: '45%',               // Button width as 40% of the container width
        paddingVertical: 15,
        borderRadius: 30,           // Apply border radius for rounded corners
        alignItems: 'center',
    },
    textLogin: {
        color: '#203b36',
        fontSize: 16,
        fontWeight: 'bold',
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
    footerText: {
        color: '#fff',
    },
    rowContainer : {
        flexDirection: 'row'
    },
    colContainer : {
        flexDirection: 'column'
    },
});

export default Footer;