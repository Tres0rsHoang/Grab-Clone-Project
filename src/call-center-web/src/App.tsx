import React from 'react';
import logo from './logo.svg';
import './App.css';
import "./App.scss";
import {
  Routes,
  Route,
  useMatches,
  useMatch,
  useLocation,
  Router,
  Navigate,
} from "react-router-dom";
import HomeLayout from './Home/HomeLayout';
import DashBoard from './pages/DashBoard';
import Home from './pages/Home';
function App() {
  return (
    <div className="App">
      <Routes>
        <Route path="/" element={<HomeLayout />}>
            <Route index element={<DashBoard />} />
            <Route path="/home" element={<Home />} />
        </Route>
      </Routes>
    </div>
  );
}

export default App;
