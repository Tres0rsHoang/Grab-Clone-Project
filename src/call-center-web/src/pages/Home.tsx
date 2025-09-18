import React, { useState } from 'react';
import axios from 'axios';

const Home: React.FC = () => {
  const [formData, setFormData] = useState({
    Address: '',
    destinationAddress: '',
  });

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const { name, value } = e.target;
    setFormData({
      ...formData,
      [name]: value,
    });
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();

    try {
      const response = await axios.post('https://booking-driver.hieucckha.me/api/order', formData);
      console.log('Book Successful', response.data);
      // Redirect or perform other actions upon successful login
    } catch (error) {
      console.error('Book failed', error);
      // Handle login error, show an error message, etc.
    }
  };

  return (
    <div className='row d-flex flex-wrap flex-column justify-content-center'>
      <h2>BookCar</h2>
      <form onSubmit={handleSubmit}>
        <div className='row'>
          <label htmlFor="Address" className='col-6'>Address:</label>
          <input
            className='col-5'
            type="text"
            id="Address"
            name="Address"
            value={formData.Address}
            onChange={handleChange}
          />
        </div>
        <div className='row'>
          <label htmlFor="destinationAddress" className='col-6'>Destination Address:</label>
          <input
            className='col-5'
            type="text"
            id="destinationAddress"
            name="destinationAddress"
            value={formData.destinationAddress}
            onChange={handleChange}
          />
        </div>
        <div className='row'>
          <label htmlFor="destinationAddress" className='col-6'>Numphone:</label>
          <input
            className='col-5'
            type="text"
            id="destinationAddress"
            name="destinationAddress"
            value={formData.destinationAddress}
            onChange={handleChange}
          />
        </div>
        <button type="submit">Book</button>
      </form>
    </div>
  );
};

export default Home;