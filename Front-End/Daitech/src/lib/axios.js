import axios from 'axios';

const GUEST_ID_KEY = 'daitech_guest_id';

function getOrCreateGuestId() {
    if (typeof window === 'undefined') return null;
    let guestId = localStorage.getItem(GUEST_ID_KEY);
    if (!guestId) {
        if (typeof crypto !== 'undefined' && typeof crypto.randomUUID === 'function') {
            guestId = crypto.randomUUID();
        } else {
            guestId = 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g, (c) => {
                const r = (Math.random() * 16) | 0;
                const v = c === 'x' ? r : (r & 0x3) | 0x8;
                return v.toString(16);
            });
        }
        localStorage.setItem(GUEST_ID_KEY, guestId);
    }
    return guestId;
}

const axiosInstance = axios.create({
    baseURL: process.env.NEXT_PUBLIC_API_BASE_URL || '/api',
    timeout: 10000,
    headers: {
        'Content-Type': 'application/json',
    },
});

axiosInstance.interceptors.request.use(
    (config) => {
        if (typeof window !== 'undefined') {
            const token = localStorage.getItem('token');
            if (token) {
                config.headers['Authorization'] = `Bearer ${token}`;
            }
            const guestId = getOrCreateGuestId();
            if (guestId) {
                config.headers['X-Guest-Id'] = guestId;
            }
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
            if (status === 401 && typeof window !== 'undefined') {
                const hadToken = Boolean(localStorage.getItem('token'));
                if (hadToken) {
                    localStorage.removeItem('token');
                    window.dispatchEvent(new CustomEvent('daitech:auth-expired'));
                }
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
