import {
    GooglePlaceDetail,
    GooglePlacesAutocomplete,
} from "react-native-google-places-autocomplete";
import React, { useEffect, useState ,useRef} from 'react';
import MapView, {Marker,Circle,Callout,LatLng,PROVIDER_GOOGLE} from 'react-native-maps';
import {GOOGLE_API_KEY} from "@env"
import Constants from "expo-constants";
import MapViewDirections from "react-native-maps-directions";
import Icon from 'react-native-vector-icons/FontAwesome';
import {
StyleSheet,
View,
Dimensions,
Text,
TouchableOpacity,
} from "react-native";
import * as Location from 'expo-location';

export default function InputAutocomplete({
    label,
    placeholder,
    onPlaceSelected,
    initValue
  }) {
    
    const [searchText, setSearchText] = useState('');
    const [initValueState,setInitValue] = useState(initValue);

    useEffect(()=>{
        if(initValue){
            setSearchText(initValue)
        }
    },[])
    useEffect(()=>{
        console.log("initValue")
        console.log(initValue)
        if(initValue){
            setSearchText(initValue)
        }
    },[initValue])
    const handleClearText = () => {
        setSearchText('');
        onPlaceSelected(null);
    };
    return (
      <View style={[styles.container]}>
        { label && <Text>{label}</Text> }
        <GooglePlacesAutocomplete
            styles={{ textInput: styles.input }}
            placeholder={placeholder || ""}
            fetchDetails={true}
            onPress={(data, details = null) => {
                onPlaceSelected(details);
                console.log(data)
                setSearchText(data.description)
            }}
            autoFocus={true}
            listViewDisplayed="auto"
            listViewProps={{
              style: styles.listView,
              maxHeight: 200, // Adjust this value as needed
            }}
            // renderRow={(rowData) => (
            // <View style={styles.suggestionRow}>
            //     <Icon name="map-marker" size={20} color="#3498db" />
            //     <Text style={{marginLeft: 10}}>{rowData.description}</Text>
            // </View>
            // )}
            query={{
                key: GOOGLE_API_KEY,
                language: "vi-VN",
            }}
            // value={searchText}
            // onChangeText={(e)=>{
            //     console.log(e)
            //     setSearchText(e)}}
            textInputProps={{
                value: searchText,
                onChangeText: setSearchText,
            }}
        />
        {searchText.length > 0 && (
          <TouchableOpacity onPress={handleClearText} style={styles.clearButton}>
            {/* You can use an icon or text for the clear button */}
            <Text>X</Text>
          </TouchableOpacity>
        )}
      </View>
    );
  }


const styles = StyleSheet.create({
    container: {
        // backgroundColor: "#bbb",
        // paddingVertical: 12,
        marginTop: 5,
        marginBottom: 5,
        borderRadius: 20,
        maxWidth: "100%"
    },
    input: {
        borderRadius: 20,
    },
    suggestionRow: {
        // position: 'absolute',
        maxWidth: "50%",
        flexDirection: 'row',
        alignItems: 'center',
        padding: 10,
        // width: "100%",
        // zIndex: 1,
    },
    listView: {
        width: '80%', // Adjust width as needed
        marginTop: 10, // Add margin if needed
        borderWidth: 1,
        borderColor: '#ccc',
        backgroundColor: 'white',
        borderRadius: 5,
    },
    clearButton: {
        position: "absolute",
        right: 6,
        top: 6,
        padding: 5,
    },
});

  