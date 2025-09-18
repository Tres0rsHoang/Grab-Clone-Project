import React from "react";
import { NavLink } from "react-router-dom";
export default function NavBar() {
    return (
        <header id="header">
            <div className="d-flex flex-column">
                <div className="side-bar">
                    <img
                        src="./assects/logo.jpg"
                        alt="Logo Book Store"
                        onError={({ currentTarget }) => {
                            currentTarget.onerror = null;
                            currentTarget.src =
                                "https://react.semantic-ui.com/images/wireframe/square-image.png";
                        }}
                        className="img-fluid rounded-circle avatar"
                    />
                    <h1 className="store-name">
                        <a href="index.html">Call Center</a>
                    </h1>
                </div>

                <nav id="navbar" className="nav-menu navbar">
                    <ul>
                        <li>
                            <NavLink to={"/"} className="nav-link scrollto">
                                <i className="fa-sharp fa-solid fa-chart-simple"></i>
                                <span>Dash Board</span>
                            </NavLink>
                        </li>
                        <li>
                            <NavLink to={"/home"} className="nav-link scrollto">
                                <i className="fa-solid fa-house"></i>
                                <span>Home</span>
                            </NavLink>
                        </li>
                    </ul>
                </nav>
            </div>
        </header>
    );
}
