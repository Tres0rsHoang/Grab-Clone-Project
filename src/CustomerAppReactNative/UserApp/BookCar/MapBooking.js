import {
    GooglePlaceDetail,
    GooglePlacesAutocomplete,
} from "react-native-google-places-autocomplete";
import React, { useEffect, useState ,useRef,useLayoutEffect,useCallback, useContext} from 'react';
import MapView, {Marker,Circle,Callout,LatLng,PROVIDER_GOOGLE} from 'react-native-maps';
import Constants from "expo-constants";
import MapViewDirections from "react-native-maps-directions";
import {
  StyleSheet,
  View,
  Dimensions,
  Text,
  TouchableOpacity,
  Image,
  Alert
} from "react-native";
import * as Location from 'expo-location';
import InputAutocomplete from "./InputAutocomplete.js";
import ModalChoseLocation from "./ModalChoseLocation.js";
import FooterChoseTypeAndBooking from "./FooterChoseTypeAndBooking.js";
import {GOOGLE_API_KEY,BASE_URL,IS_DEV,DEV_URL} from "@env"
import ModalObserveOrder from "./ModalObserveOrder.js";
import FooterStatusorder from "./FooterStatusorder.js";
import {
  collection,addDoc,updateDoc,getDoc,query,orderBy,onSnapshot,getDocs, doc
} from 'firebase/firestore'
import { db } from "../config/firebase.js";
import { CurrentInfo } from "../store.js";
import { statusOrder } from "../HomePage/homePage.js";
import axios from "axios";
// const OrderState = ["Created","Waiting"]
const edgePaddingValue = 70;

const edgePadding = {
  top: edgePaddingValue,
  right: edgePaddingValue,
  bottom: edgePaddingValue,
  left: edgePaddingValue,
};

const fetchAdress = async (lat,long) =>{
  const apiUrl = `https://maps.googleapis.com/maps/api/geocode/json?latlng=${lat},${long}&key=${GOOGLE_API_KEY}`;
  var address;
  await fetch(apiUrl)
    .then((response) => response.json())
    .then((data) => {
      if (data.status === 'OK' && data.results.length > 0) {
        address = data.results[0].formatted_address;
      } else {
        console.error('No results found');
      }
    })
    .catch((error) => {
      console.error('Error:', error);
    });

    return address
}
export default function MapBooking({ navigation }) {
  const [originAdress, setOriginAdress] = useState("");
  const [destinationAddress, setDestinationAddress] = useState("");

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
  const [driverInfo, setDriverInfo] = useState({
    latitude: null,
    longitude: null,
    name: null,
    phone: null
  });
  
  const [isShowModalSearch, setIsShowModalSearch] = useState(true);
  const [isModalInfoOrderVisible, setModalInfoOrderVisible] = useState(false);

  const moveTo = async (position) => {
    const camera = await mapRef.current?.getCamera();
    if (camera) {
      camera.center = position;
      mapRef.current?.animateCamera(camera, { duration: 1000 });
    }
  };
  
  const toggleModalInfo = () => {
    setModalInfoOrderVisible(!isModalInfoOrderVisible);
  };
  const traceRouteOnReady = (args) => {
    if (args) {
      // args.distance
      // args.duration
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

  const onPlaceSelected = async (
    details,
    flag
  ) => {
    console.log("Set location")
    const set = flag === "origin" ? setOrigin : setDestination;
    if(!details){
      set(null)
      return;
    }
    console.log(details?.geometry.location)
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
          setState(pre=>"Chosen Location")
          setShowDirections(true)
      }
      else{
        setState(pre=>"New Session")
          setShowDirections(false)
      }
      const getAddress = async ()=>{
        if(origin){
          const address = await fetchAdress(origin.latitude,origin.longitude)
          console.log("Address Originn")
          console.log(address)
          setOriginAdress(address);
        }
        if(destination){
          const address = await fetchAdress(destination.latitude,destination.longitude)
          console.log("Address Destination")
          console.log(address)
          setDestinationAddress(address);
        }
      }
      getAddress();
  },[origin,destination])
  useEffect(() => {
    console.log(pin)
    
    moveTo(pin);
  },[pin])
  useEffect(() => {
    (async () => {
      let { status } = await Location.requestForegroundPermissionsAsync();
      if (status !== 'granted') {
        setErrorMsg('Permission to access location was denied');
        return;
      }

      let location = await Location.getCurrentPositionAsync({});
      console.log("My Current Location")
      console.log(location);

      setPin({
        latitude: location.coords.latitude,
        longitude: location.coords.longitude,
      });
      setOrigin({
          latitude: location.coords.latitude,
          longitude: location.coords.longitude,
      });
      // Todo remove
      setDestination({
        latitude:10.7628356,
        longitude: 106.6799075
      })
  
    })();
  }, []);
  
  const HandleCancelBooking = async (notFound = false)=>{
      setState(pre=>"Chosen Location")
      if(notFound){
        Alert.alert(
          'Booking Fail',
          'Not Found Driver',
          [
            {
              text: 'OK',
              onPress: () => console.log('OK Pressed'),
            },
          ],
          { cancelable: false }
        );
      }
      updateDoc(doc(db,'currentInfo',docId),{
        status: statusOrder.Canceled
      })
      await axios.patch(`${IS_DEV?DEV_URL:BASE_URL}/api/orders/${currentOrderId}/cancel`,{},{
        headers: {
          'Authorization': `Bearer ${token}`,
        }
      })
      .then(res=>{
        
      })
      // setIsOrdered(false);
  }
  const HandleCompleteOrder = ()=>{
    setState(pre=>"New Session")
    updateDoc(doc(db,'currentInfo',docId),{
      status: statusOrder.None})
    setDestinationAddress(pre=>"");
    setDestination(pre=>null);
    setOriginAdress(pre=>"");
    setOrigin(pre=>null);
  }
  const {docId, setDocId,token,setToken,currentOrderId,setCurrentOrderId}= useContext(CurrentInfo)
  const [state, setState] = useState("NewSession");
  const [orderStatus, setOrderStatus] = useState(7);
  const [informationOrder, setInformationOrder] = useState({});
  const HandleBooking = async (data)=>{
    
    if(data.money){
      // call create Order
      const dataRequest = {
        "pickupPointString": originAdress,
        "destinationPointString": destinationAddress,
        "price": data.money
      }
      console.log(dataRequest)
      // axios.post('https://d80b-2402-800-63ed-25de-d27-1cb-dc73-e4bb.ngrok-free.app/api/orders',dataRequest,
      // {
      //   headers: {
      //   'Authorization': `Bearer ${token}`,
      // }}).then(res=>{
      //   console.log(res)
      // }).catch(err=>{
      //   console.log(err)
      // })
      // console.log(`${IS_DEV?DEV_URL:BASE_URL}/api/orders`)
      await axios.post(`${IS_DEV?DEV_URL:BASE_URL}/api/orders`, dataRequest,{
        headers: {
          'Authorization': `Bearer ${token}`,
        }
      })
      .then(res=>{
        if(res.status == 200){
          console.log(res.data)
          setCurrentOrderId(res.data.id)
          setOrderStatus(pre=>statusOrder.Created)
          setState(pre=>"Ordered Booked")
          updateDoc(doc(db,'currentInfo',docId),{
            status: statusOrder.Created})
        }else if (res.status == 403 || res.status == 401){
          console.log("Unauthorized ")
        }
      }).catch(err=>{
        console.log(err)
      })
      
      // setOrderStatus(pre=>statusOrder.Created)
      // setState(pre=>"Ordered Booked")
    }
    // setIsOrdered(true);
    
}
  useEffect(()=>{
    console.log("Change State")
    console.log(state)
  },[state])
  useEffect(()=>{
    console.log("Change orderStatus")
    console.log(Object.keys(statusOrder)[orderStatus])
    if(orderStatus == statusOrder.Accepted){
      // axios get info driver
      Alert.alert(
        'Booking',
        'Driver Found',
        [
          {
            text: 'OK',
            onPress: () => console.log('OK Pressed'),
          },
        ],
        { cancelable: false }
      );
      setState("Ordered Booked");
    }else if(orderStatus == statusOrder.Created){
      toggleModalInfo()
    }else if(orderStatus == statusOrder.Delivered){
      Alert.alert(
        'Booking',
        'Driver Came start point',
        [
          {
            text: 'OK',
            onPress: () => console.log('OK Pressed'),
          },
        ],
        { cancelable: false }
      );
    }else if(orderStatus == statusOrder.Canceled){
      Alert.alert(
        'Booking Canceled',
        'Canceled',
        [
          {
            text: 'OK',
            onPress: () => console.log('OK Pressed'),
          },
        ],
        { cancelable: false }
      );
      HandleCancelBooking()
    }else if(orderStatus == statusOrder.Completed){
      Alert.alert(
        'Booking Completed',
        'You came destination',
        [
          {
            text: 'OK',
            onPress: () => console.log('OK Pressed'),
          },
        ],
        { cancelable: false }
      );
    }else if(orderStatus == statusOrder.NotFoundDriver){
      HandleCancelBooking(notFound = true)
    }
    
  },[orderStatus])
  useLayoutEffect(()=>{
    if(docId){
      console.log(docId)
      const currentInfoRef = doc(db,"currentInfo",docId)
      getDoc(currentInfoRef)
      .then((docSnapshot) => {
        if (docSnapshot.exists()) {
          const data = docSnapshot.data();
          console.log('Document data:', data);
        } else {
          console.log('Document does not exist');
        }
      })
      .catch((error) => {
        console.error('Error getting document:', error);
      });
      // getAllDocuments();
      const unsubcribe = onSnapshot(currentInfoRef, snapshot=>{
        console.log('snapshot')
        const data = snapshot.data();
        console.log(data)
        setDriverInfo(data.driver)
        setOrderStatus(pre=>data.status)
        // setState(pre=>data.status)
      })
      return ()=> unsubcribe();
    }
  },[])

  const onSend = useCallback((info = [])=>{
    // setCurrentInfo(pre=> pre.append(info))

    // const {_id,createdAt,text,status,user } = currentInfo[0]
    addDoc(collection(db,'currentInfo'),info).then((doc)=>{
      console.log(doc.id)
    })

  })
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
              source={require('../assets/user.png')} // Set the path to your custom marker image
              style={{ width: 50, height: 50,borderRadius:25 }} // Adjust the size as needed
          />
          </Marker>

        </>:<></>
        }     
        {
          driverInfo.latitude && driverInfo.longitude &&  [statusOrder.Accepted,statusOrder.Delivered,statusOrder.Completed].includes(orderStatus)  && 
          <Marker
            coordinate={driverInfo}
            pinColor='gold'
          >
            <Image
              source={require('../assets/Car.png')} // Set the path to your custom marker image
              style={{ width: 50, height: 50,borderRadius:25 }} // Adjust the size as needed
          />
          </Marker>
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
        {state != "Ordered Booked" &&
        <ModalChoseLocation 
          onPlaceSelected={onPlaceSelected}
          navigation={navigation}
          isCurrent= {pin != null? true : false}
          destinatiAddress={destinationAddress}
        />
        }
        {state == "Ordered Booked"  ? 
          <FooterStatusorder
            navigation={navigation}
            Status={Object.keys(statusOrder)[orderStatus]}
            toggeleModalInfo={toggleModalInfo}/>
          : 
        <FooterChoseTypeAndBooking
          duration={Math.ceil(duration)}
          distance={distance.toFixed(2)}
          HandleBooking={HandleBooking} 
          state={state}
          isBookingAble={ origin && destination ? true : false}/>
        }
        {state == "Ordered Booked" &&
        <ModalObserveOrder
            navigation={navigation}
            // isOrdered={isOrdered}
            informationOrder={driverInfo}
            Status={Object.keys(statusOrder)[orderStatus]}
            statusId={orderStatus}
            cancelOrder={HandleCancelBooking}
            completeOrder={HandleCompleteOrder}
            isModalInfoOrderVisible={isModalInfoOrderVisible}
            toggeleModalInfo={toggleModalInfo}
          />
        }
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
  
  