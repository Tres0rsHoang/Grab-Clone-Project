import axios from "axios";
import { useContext } from "react";
import { CurrentInfo } from "../store";

import {BASE_URL,IS_DEV,DEV_URL} from "@env"

// Your Bearer token
const {token,setToken} = useContext(CurrentInfo)

// Create an Axios instance with custom headers
export const axiosClient = axios.create({
  baseURL: BASE_URL, // Replace with your API endpoint
  headers: {
    'Content-Type': 'application/json',
    'Authorization': `Bearer ${token}`,
  },
  withCredentials: true,
});
export const setupInterceptors = (store) => {
    axiosClient.interceptors.response.use(
      (response) => {
        return response;
      },
      async (err) => {
        const originalConfig = err.config;
        // console.log("resfetching token");
  
        if (originalConfig.url !== "/auth/login" && err.response) {
          // Access Token was expired
          // console.log("refreshToken");
          if (err.response.status === 401 && !originalConfig._retry) {
            originalConfig._retry = true;
            try {
              const localToken = token
  
              const data = { token: localToken };
              // console.log("newToken:", { data });
              const rs = await axiosClient.post(
                `/auth/refresh-token?tokenExpried=${localToken}`,
                null
              );
              console.log("::::::", rs);
            //   store.dispatch(refreshToken(rs.data));
  
              return axiosClient(originalConfig);
            } catch (_error) {
              store.dispatch(logout());
              window.location.href = "/login";
              return Promise.reject(_error);
            }
          }
        }
        // console.log("end refresh");
        console.log("ERROR RESPONSE:", err.response);
        const { data, status } = err.response;
  
        const errorMessage = data.desc || "";
        // console.log(errorMessage);
        if (status === 403) {
          return Promise.reject({ errorMessage, status });
        }
        return Promise.reject(errorMessage);
      }
    );
  };
  
  axiosClient.interceptors.request.use(
    (config) => {
      const token = token;
      if (token) {
        config.headers = {
          Authorization: `Bearer ${token}`,
        };
      }
  
      // console.log({ config });
      return config;
    },
    (error) => {
      console.log("ERROR RESPONSE:", error.response);
      return Promise.reject(error);
    }
  );
  
  export default axiosClient;
 