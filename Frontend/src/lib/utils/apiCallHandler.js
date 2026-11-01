import axios from 'axios';
import { setNewJWT } from '../axios';

const refreshAPI = axios.create({
  baseURL: 'https://localhost:7094/api/auth/refresh-jwt',
});

export async function executeApiCall(apiCall) {
  try {
    return await apiCall();
  } catch (error) {  
    if (
      error.response?.status === 401 &&
      error.response?.data?.code === "JWT_EXPIRED"
    ) {
      // Refresh the JWT
      try {
        const newJWT = await getnewJWT();
        
        // Update the JWT in localStorage and set the new JWT in the axios instance
        localStorage.setItem('jwt', newJWT);
        setNewJWT(newJWT);

        // Retry the original API call
        return await apiCall();
      } catch (refreshError) {
        console.log('Error refreshing JWT:', refreshError);
        
        // If refreshing the JWT fails, log out the user and redirect to login page
        localStorage.removeItem('jwt');
        localStorage.removeItem('refreshToken');

        window.location.href = '/login';

        throw refreshError;
      }
    } else {
      // Propagate other errors
      throw error;
    }
  }
}

async function getnewJWT() {
  try {
    const response = await refreshAPI.post('', {
      refreshToken: localStorage.getItem('refreshToken') || ''
    });

    return response.data.jwt;
  } catch (error) {
    console.log('Error refreshing JWT:', error);
    throw error;
  }
}
