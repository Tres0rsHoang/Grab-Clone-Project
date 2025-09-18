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
  Image
} from "react-native";
import * as Location from 'expo-location';
import InputAutocomplete from "./InputAutocomplete.js";
import ModalChoseLocation from "./ModalChoseLocation.js";
import FooterChoseTypeAndBooking from "./FooterChoseTypeAndBooking.js";
import {GOOGLE_API_KEY} from "@env"
import ModalObserveOrder from "./ModalObserveOrder.js";
import FooterStatusorder from "./FooterStatusorder.js";

// const OrderState = ["Created","Waiting"]

export default function MapBooking({ navigation }) {
  const [origin, setOrigin] = useState();
  const [destination, setDestination] = useState();
  const [showDirections, setShowDirections] = useState(false);
  const [distance, setDistance] = useState(0);
  const [duration, setDuration] = useState(0);
  const mapRef = useRef(null);
  const [errorMsg, setErrorMsg] = useState(null);
  const [pin,setPin] = useState({
    latitude: null,
    longitude: null,
  });
  const [zone,setZone] = useState({
    latitude: 10.774762,
    longitude: -253.314500,
  });
  const [driver, setDriver] = useState({
    latitude: null,
    longitude: null,
  });
  const [isShowModalSearch, setIsShowModalSearch] = useState(true);
  const [isModalInfoOrderVisible, setModalInfoOrderVisible] = useState(false);
  const [isOrdered, setIsOrdered] = useState(true);
  const [stateOfOrder, setStateOfOrder] = useState(true);
  const moveTo = async (position) => {
    const camera = await mapRef.current?.getCamera();
    if (camera) {
      camera.center = position;
      mapRef.current?.animateCamera(camera, { duration: 1000 });
    }
  };
  const edgePaddingValue = 70;

  const edgePadding = {
    top: edgePaddingValue,
    right: edgePaddingValue,
    bottom: edgePaddingValue,
    left: edgePaddingValue,
  };
  const toggleModalInfo = () => {
    setModalInfoOrderVisible(!isModalInfoOrderVisible);
  };
  const traceRouteOnReady = (args) => {
    if (args) {
      // args.distance
      // args.duration
      console.log("DDDD")
      console.log(args.distance)
      setDistance(args.distance);
      setDuration(args.duration);
    }
  };

  const traceRoute = () => {
    if (origin && destination) {
      setShowDirections(true);
      mapRef.current?.fitToCoordinates([origin, destination], { edgePadding });
    }
  };

  const onPlaceSelected = (
    details,
    flag
  ) => {
    console.log("Set location")
    const set = flag === "origin" ? setOrigin : setDestination;
    if(!details){
      set(null)
      return;
    }
    const position = {
      latitude: details?.geometry.location.lat || 0,
      longitude: details?.geometry.location.lng || 0,
    };
    
    set(position);
    moveTo(position);
    console.log(origin ,destination)
    
  };
  useEffect(() => {
      if(origin && destination){
          setShowDirections(true)
      }
      else{
          setShowDirections(false)
      }
  },[origin,destination])
  useEffect(() => {
    console.log(pin)
  },[pin])
  useEffect(() => {
    (async () => {
      
      let { status } = await Location.requestForegroundPermissionsAsync();
      if (status !== 'granted') {
        setErrorMsg('Permission to access location was denied');
        return;
      }

      let location = await Location.getCurrentPositionAsync({});
      console.log(location);
      setPin({
        latitude: location.coords.latitude,
        longitude: location.coords.longitude,
      });
      setOrigin({
          latitude: location.coords.latitude,
          longitude: location.coords.longitude,
      });
  
    })();
  }, []);
  const HandleBooking = (data)=>{
      console.log(data)
      setIsOrdered(true);
  }
  const HandleCancelBooking = (data)=>{
    console.log(data)
    setIsOrdered(false);
}
  return (
    <View style={styles.container}>
      <MapView 
          provider={PROVIDER_GOOGLE}
          ref={mapRef}
          style={styles.map} 
          initialRegion={{
          latitude: zone.latitude,
          longitude: zone.longitude,
          latitudeDelta: 0.06,
          longitudeDelta: 0.05,
          }}
          >
        { pin.latitude && pin.longitude ?
        <>
          <Marker
            coordinate={pin}
            pinColor='gold'
          >
            <Image
              source={require('../assets/thong.jpg')} // Set the path to your custom marker image
              style={{ width: 50, height: 50,borderRadius:25 }} // Adjust the size as needed
          />
          </Marker>

        </>:<></>
        }     
        {(origin && pin && origin.latitude != pin.latitude 
          && origin.longitude != pin.longitude)  && <Marker coordinate={origin} />}
        {destination && <Marker coordinate={destination} />}
        {showDirections && origin
          && destination && (
          <MapViewDirections
            origin={origin}
            destination={destination}
            apikey={GOOGLE_API_KEY}
            strokeColor="#6644ff"
            strokeWidth={4}
            onReady={traceRouteOnReady}
          />
        )}
        </MapView>
        <ModalChoseLocation 
          onPlaceSelected={onPlaceSelected}
          navigation={navigation}
          isCurrent= {pin != null? true : false}
        />
        {isOrdered ? 
          <FooterStatusorder
            navigation={navigation}
            Status={"Created"}
            toggeleModalInfo={toggleModalInfo}/>
          : 
        <FooterChoseTypeAndBooking
          duration={Math.ceil(duration)}
          distance={distance.toFixed(2)}
          HandleBooking={HandleBooking} isBookingAble={ origin && destination ? true : false}/>
        }
        <ModalObserveOrder
            navigation={navigation}
            isOrdered={isOrdered}
            informationOrder={{}}
            Status={"Created"}
            cancelOrder={HandleCancelBooking}
            isModalInfoOrderVisible={isModalInfoOrderVisible}
            toggeleModalInfo={toggleModalInfo}
          />
    </View>
  );
}

const styles = StyleSheet.create({
  container: {
    flex: 1,
    backgroundColor: "#fff",
    alignItems: "center",
    justifyContent: "center",
  },
  map: {
    width: Dimensions.get("window").width,
    height: Dimensions.get("window").height,
  },
  searchContainer: {
    position: "absolute",
    width: "90%",
    backgroundColor: "white",
    shadowColor: "black",
    shadowOffset: { width: 2, height: 2 },
    shadowOpacity: 0.5,
    shadowRadius: 4,
    elevation: 4,
    padding: 8,
    borderRadius: 8,
    top: Constants.statusBarHeight,
  },
  input: {
    borderColor: "#888",
    borderWidth: 1,
  },
  button: {
    backgroundColor: "#bbb",
    paddingVertical: 12,
    marginTop: 16,
    borderRadius: 4,
  },
  buttonText: {
    textAlign: "center",
  },
});
  
  