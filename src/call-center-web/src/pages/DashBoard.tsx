import React, { useState, useEffect } from 'react'
import {
    Chart as ChartJS,
    CategoryScale,
    LinearScale,
    BarElement,
    Title,
    Tooltip,
    Legend,
    ArcElement,
} from 'chart.js';
import BarChart from '../components/dashboard/BarChart';
import PieChart from '../components/dashboard/PieChart';
import TotalMoney from '../components/dashboard/TotalMoney';
import ToTalAmout from '../components/dashboard/ToTalAmout';
import { LineChart } from '../components/dashboard/LineChart';
import Modal from 'react-bootstrap/Modal';
import { Button } from "react-bootstrap";
ChartJS.register(
    CategoryScale,
    LinearScale,
    BarElement,
    ArcElement,
    Title,
    Tooltip,
    Legend
);
const enum Statistic {
    Year,
    Month,
    Week,
    Day
}
const months = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12]
const weeks = Array.from(Array(52).keys())
const width = "50%"
export default function DashBoard() {
    
    return (
        <div className='dash-board'>
            <div className='row d-flex flex-wrap justify-content-center'>
                <div className='row d-flex flex-wrap justify-content-between' style={{width: width}}>
                    <ToTalAmout title='Tổng số cuốc xe' amount={"150,500"} iconClass="fa-solid fa-book" bg_color={{ left: 'darkorchid', right: 'pink' }} />
                    {/* <div className=' d-flex flex-wrap justify-content-between align-items-center'>
                        <h2><strong>Dash board</strong></h2>
                    </div> */}
                    <div  >
                        <ToTalAmout title='Tổng người dùng' amount={"999,999"} iconClass="fa-solid fa-user" bg_color={{left:'#2fafe2',right:'#88ebe2'}}/>
                    </div>
                </div>

            </div>
            <div className='row d-flex flex-wrap justify-content-center'>
                <div className='row d-flex flex-wrap justify-content-between' style={{width: width}}>
                    {/* <TotalMoney title='Tổng tiền nhập kho' amount={"200000"} iconClass="fa-solid fa-truck" bg_color={{ left: 'red', right: 'lightcoral' }} /> */}
                    <TotalMoney title='Tổng doanh thu' amount={"2013405000"} iconClass="fa-solid fa-wallet" bg_color={{ left: 'darkorange', right: 'yellow' }} />
                    <TotalMoney title='Tổng lợi nhuận' amount={"213405000"} iconClass="fa-solid fa-dollar-sign" bg_color={{ left: 'green', right: 'lime' }} />
                </div>
            </div>
            <div className='row d-flex flex-wrap justify-content-center'>
                <div className='chart-card'>
                    <BarChart data={[1000000,1200000,130000,1000000,1500000,1600000,1000000,800000,900000,1000000,1000010,1211000] } labels={["1","2","3","4","5","6","7","8","9","10","11","12"]} /> 
                    {/* {currentTypeofStatistic == Statistic.Year || currentTypeofStatistic == Statistic.Week ?
                       :
                        <LineChart data={dataBarORLineChart} label={labelBarORLineChart} />
                    } */}
                </div>
                <div className='chart-card ml-4'>
                    <PieChart data={[1211,5000,4000]} cate={["Car","Car 7 places","Bike"]} />
                </div>
            </div>
            <div className='row '>

            </div>
        </div>

    );

}
