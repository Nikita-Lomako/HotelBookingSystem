import axios from 'axios';

  // Измените на ваш URL API (обычно http://localhost:5000 или https://localhost:7000)
  // По умолчанию используется http://localhost:5049/api (HTTP) или https://localhost:7068/api (HTTPS)
  const API_BASE_URL = import.meta.env.VITE_API_URL || 'https://localhost:7068/api';

const api = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
});

// Обработка ошибок
api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.code === 'ERR_NETWORK' || error.message.includes('Network Error')) {
      console.error('Ошибка подключения к API. Убедитесь, что сервер запущен на', API_BASE_URL);
    }
    return Promise.reject(error);
  }
);

// API для номеров
export const roomsApi = {
  getAll: (params) => api.get('/rooms', { params }),
  getById: (roomNumber) => api.get(`/rooms/${roomNumber}`),
  create: (room) => api.post('/rooms', room),
};

// API для бронирований
export const bookingsApi = {
  getAll: () => api.get('/bookings'),
  getById: (bookingId) => api.get(`/bookings/${bookingId}`),
  create: (booking) => api.post('/bookings', booking),
  confirm: (bookingId) => api.post(`/bookings/${bookingId}/confirm`),
  cancel: (bookingId) => api.post(`/bookings/${bookingId}/cancel`),
};

// API для статистики
export const statisticsApi = {
  getRoomStatistics: () => api.get('/statistics/rooms'),
  getHotelStatus: () => api.get('/statistics/status'),
};

export default api;

