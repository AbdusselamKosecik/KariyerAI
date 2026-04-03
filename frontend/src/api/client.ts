import axios from 'axios';

export interface ApiError {
  message: string;
  errors: string[];
  traceId?: string;
}

const api = axios.create({ baseURL: '/api' });

api.interceptors.request.use((config) => {
  const token = localStorage.getItem('token');
  if (token) config.headers.Authorization = `Bearer ${token}`;
  return config;
});

api.interceptors.response.use(
  (res) => {
    const body = res.data;
    if (body && typeof body === 'object') {
      const hasWrapper = ('success' in body || 'Success' in body) && ('data' in body || 'Data' in body);
      if (hasWrapper) {
        res.data = body.data ?? body.Data;
      }
    }
    return res;
  },
  (error) => {
    if (error.response?.status === 401) {
      localStorage.removeItem('token');
      localStorage.removeItem('user');
      window.location.href = '/login';
    }

    const errData = error.response?.data;
    const apiError: ApiError = {
      message: errData?.message || errData?.Message || error.message || 'errors.unknown',
      errors: errData?.errors || errData?.Errors || [],
      traceId: errData?.traceId || errData?.TraceId,
    };

    return Promise.reject(apiError);
  }
);

export default api;
