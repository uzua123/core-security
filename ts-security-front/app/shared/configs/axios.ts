import axios from 'axios';
import { environment } from './config';

const _axios = axios.create({
    baseURL: environment.API_BASE_URL,
    headers: {
        'Content-Type': 'application/json'
    }
});

// Utilidad para obtener token de forma segura
const getToken = (): string | null => {
    try {
        const userData = localStorage.getItem(environment.LOCAL_STORAGE.USER);
        return userData ? JSON.parse(userData)?.token ?? null : null;
    } catch (err) {
        return null;
    }
};

// "build-prod": "next build && next export",
// Interceptor para agregar token JWT
_axios.interceptors.request.use(
    (config) => {
        const token = getToken();
        if (token) {
            config.headers.Authorization = `Bearer ${token}`;
        }
        return config;
    },
    (error) => Promise.reject(error)
);

// Interceptor para manejar errores de autenticación (401)
_axios.interceptors.response.use(
    (response) => response,
    (error) => {
        try {
            if (error.response && [401, 403, 404].includes(error.response.status)) {
                // Evita redirigir si ya estás en /login
                if (!window.location.pathname.includes('/auth/login')) {
                    window.location.href = '/auth/login';
                }
            }
        } catch (err) {
            console.error('Error en interceptor:', err);
        }
        return Promise.reject(error);
    }
);

export default _axios;
