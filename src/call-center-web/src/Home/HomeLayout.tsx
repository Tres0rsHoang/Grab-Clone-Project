import React, { useEffect } from 'react'
import NavBar from './NavBar'
import '../index.scss'
import { Outlet } from 'react-router-dom'
export default function HomeLayout() {
  
  return (

    <div>
      <div className="container-fluid">
        <div className="row d-flex flex-column justify-content-center pr-4">
          <div className="navigation">
            <NavBar />
          </div>
          <div className="main-container d-flex justify-content-center align-items-center mt-4">
            <Outlet />
          </div>
        </div>

      </div>
    </div>
  )
}
