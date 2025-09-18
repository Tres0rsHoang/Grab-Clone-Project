import { initializeApp } from 'firebase/app';

// Optionally import the services that you want to use
// import {...} from "firebase/auth";
// import {...} from "firebase/database";
// import {...} from "firebase/firestore";
// import {...} from "firebase/functions";
// import {...} from "firebase/storage";

// Initialize Firebase
const firebaseConfig = {
  apiKey: 'AAAAhGZ5Y7k:APA91bEoZX_Atog4xJgD7uhHwnvEbnGigG25tV8DPY9AYBuXls9BboDqHHzikOKmwwQbU6XNvwW-dpprCUECiMeZNefYQG7ke0nLA5kPLGeoFmOWg5lH2OoOhQTFg4SfSC3qXB9FOSep',
  projectId: 'grabclone-df519',
  storageBucket: 'grabclone-df519.appspot.com',
  appId: '1:568654914489:android:5db8d6e2b48e1bc9fa8c68',
};

const app = initializeApp(firebaseConfig);
// For more information on how to access Firebase in your project,
// see the Firebase documentation: https://firebase.google.com/docs/web/setup#access-firebase
