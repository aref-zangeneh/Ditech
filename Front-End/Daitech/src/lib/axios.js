// src/lib/axios.js or just axios.js in root

import axios from 'axios'

// Create instance
const axiosInstance = axios.create({
    baseURL: process.env.NEXT_PUBLIC_API_BASE_URL || 'https://api.example.com', // fallback
    timeout: 10000,
    headers: {
        'Content-Type': 'application/json',
    },
});

axiosInstance.interceptors.request.use(
    (config) => {
        const token = typeof window !== "undefined" ? localStorage.getItem('token') : null;
        if (token) {
            config.headers['Authorization'] = `Bearer ${token}`;
        }
        return config;
    },
    (error) => Promise.reject(error)
);

axiosInstance.interceptors.response.use(
    (response) => response,
    (error) => {
        if (error.response) {
            const status = error.response.status;

            // Optional global error logic
            if (status === 401) {
                console.warn('Unauthorized – maybe redirect to login');
            } else if (status === 500) {
                console.error('Server error:', error.response.data);
            }
        } else {
            console.error('Network error:', error.message);
        }

        return Promise.reject(error);
    }
);

export default axiosInstance;
