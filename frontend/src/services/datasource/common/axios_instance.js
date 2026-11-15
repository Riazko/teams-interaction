import axios from 'axios';

import { certificateHost } from '../../../constants/config';

const BASE_URL = '/api';

const axiosInstance = axios.create({
    baseURL: BASE_URL,
    withCredentials: true,
});

const axiosCertificateInstance = axios.create({
    baseURL: certificateHost,
});

axiosInstance.interceptors.request.use(function (config) {
    config.headers['Authorization'] = `Bearer ${window.keycloak.token}`;
    return config;
}, function (error) {
    return Promise.reject(error);
});

export default axiosInstance;
export {axiosCertificateInstance};
export { BASE_URL };