import React, { useState, useEffect } from 'react';
import { roomsApi, bookingsApi, statisticsApi } from './services/api';
import RoomSearch from './components/RoomSearch';
import RoomCard from './components/RoomCard';
import BookingModal from './components/BookingModal';
import BookingList from './components/BookingList';
import 'bootstrap/dist/css/bootstrap.min.css';

function App() {
  const [rooms, setRooms] = useState([]);
  const [bookings, setBookings] = useState([]);
  const [statistics, setStatistics] = useState(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);
  const [selectedRoom, setSelectedRoom] = useState(null);
  const [showBookingModal, setShowBookingModal] = useState(false);
  const [activeTab, setActiveTab] = useState('rooms');

  useEffect(() => {
    loadRooms();
    loadBookings();
    loadStatistics();
  }, []);

  const loadRooms = async (params = {}) => {
    setLoading(true);
    setError(null);
    try {
      const response = await roomsApi.getAll(params);
      setRooms(response.data);
      
      // Если нет номеров, показываем информационное сообщение
      if (response.data.length === 0) {
        setError('Номера не найдены. Возможно, нужно инициализировать данные.');
      }
    } catch (err) {
      const errorMessage = err.response?.data?.error || err.message || 'Ошибка загрузки номеров';
      setError(errorMessage);
      console.error('Error loading rooms:', err);
      
      // Если ошибка сети, показываем более понятное сообщение
      if (err.code === 'ERR_NETWORK' || err.message?.includes('Network Error')) {
        const apiUrl = import.meta.env.VITE_API_URL || 'https://localhost:7068/api';
        setError(`Не удалось подключиться к серверу. Убедитесь, что API запущен на ${apiUrl}`);
      }
    } finally {
      setLoading(false);
    }
  };

  const loadBookings = async () => {
    try {
      const response = await bookingsApi.getAll();
      setBookings(response.data);
    } catch (err) {
      console.error('Error loading bookings:', err);
    }
  };

  const loadStatistics = async () => {
    try {
      const response = await statisticsApi.getHotelStatus();
      setStatistics(response.data);
    } catch (err) {
      console.error('Error loading statistics:', err);
    }
  };

  const handleSearch = (params) => {
    loadRooms(params);
  };

  const handleBook = (room) => {
    setSelectedRoom(room);
    setShowBookingModal(true);
  };

  const handleBookingSubmit = async (bookingData) => {
    try {
      await bookingsApi.create(bookingData);
      setShowBookingModal(false);
      setSelectedRoom(null);
      await loadRooms();
      await loadBookings();
      await loadStatistics();
      alert('Бронирование создано успешно!');
    } catch (err) {
      alert(err.response?.data?.error || 'Ошибка создания бронирования');
      console.error('Error creating booking:', err);
    }
  };

  const handleConfirmBooking = async (bookingId) => {
    try {
      await bookingsApi.confirm(bookingId);
      await loadBookings();
      await loadRooms();
      await loadStatistics();
      alert('Бронирование подтверждено!');
    } catch (err) {
      alert(err.response?.data?.error || 'Ошибка подтверждения бронирования');
      console.error('Error confirming booking:', err);
    }
  };

  const handleCancelBooking = async (bookingId) => {
    if (!window.confirm('Вы уверены, что хотите отменить бронирование?')) {
      return;
    }
    try {
      await bookingsApi.cancel(bookingId);
      await loadBookings();
      await loadRooms();
      await loadStatistics();
      alert('Бронирование отменено!');
    } catch (err) {
      alert(err.response?.data?.error || 'Ошибка отмены бронирования');
      console.error('Error cancelling booking:', err);
    }
  };

  return (
    <div className="container-fluid">
      <nav className="navbar navbar-expand-lg navbar-dark bg-primary mb-4">
        <div className="container">
          <a className="navbar-brand" href="#">
            <h3 className="mb-0">🏨 Система бронирования отелей</h3>
          </a>
        </div>
      </nav>

      <div className="container">
        {statistics && (
          <div className="row mb-4">
            <div className="col-md-3">
              <div className="card text-center">
                <div className="card-body">
                  <h5 className="card-title">Всего номеров</h5>
                  <h3 className="text-primary">{statistics.totalRooms}</h3>
                </div>
              </div>
            </div>
            <div className="col-md-3">
              <div className="card text-center">
                <div className="card-body">
                  <h5 className="card-title">Доступно</h5>
                  <h3 className="text-success">{statistics.availableRooms}</h3>
                </div>
              </div>
            </div>
            <div className="col-md-3">
              <div className="card text-center">
                <div className="card-body">
                  <h5 className="card-title">Занято</h5>
                  <h3 className="text-danger">{statistics.occupiedRooms}</h3>
                </div>
              </div>
            </div>
            <div className="col-md-3">
              <div className="card text-center">
                <div className="card-body">
                  <h5 className="card-title">Бронирований</h5>
                  <h3 className="text-info">{statistics.totalBookings}</h3>
                </div>
              </div>
            </div>
          </div>
        )}

        <ul className="nav nav-tabs mb-4">
          <li className="nav-item">
            <button
              className={`nav-link ${activeTab === 'rooms' ? 'active' : ''}`}
              onClick={() => setActiveTab('rooms')}
            >
              Номера
            </button>
          </li>
          <li className="nav-item">
            <button
              className={`nav-link ${activeTab === 'bookings' ? 'active' : ''}`}
              onClick={() => setActiveTab('bookings')}
            >
              Бронирования
            </button>
          </li>
        </ul>

        {activeTab === 'rooms' && (
          <>
            <RoomSearch onSearch={handleSearch} />
            
            {error && (
              <div className="alert alert-warning" role="alert">
                <strong>Внимание:</strong> {error}
                {error.includes('инициализировать') && (
                  <div className="mt-2">
                    <button 
                      className="btn btn-sm btn-primary"
                      onClick={async () => {
                        try {
                          const apiUrl = import.meta.env.VITE_API_URL || 'https://localhost:7068/api';
                          const response = await fetch(`${apiUrl}/init/rooms`, {
                            method: 'POST',
                            headers: { 'Content-Type': 'application/json' }
                          });
                          const data = await response.json();
                          if (response.ok) {
                            alert(data.message || 'Номера успешно созданы!');
                            await loadRooms();
                            await loadStatistics();
                          } else {
                            alert(data.error || 'Ошибка создания номеров');
                          }
                        } catch (err) {
                          alert('Ошибка: ' + err.message);
                        }
                      }}
                    >
                      Инициализировать номера
                    </button>
                  </div>
                )}
              </div>
            )}

            {loading ? (
              <div className="text-center py-5">
                <div className="spinner-border text-primary" role="status">
                  <span className="visually-hidden">Загрузка...</span>
                </div>
              </div>
            ) : rooms.length === 0 ? (
              <div className="alert alert-info">
                <p className="mb-0">Номера не найдены</p>
              </div>
            ) : (
              <div className="row">
                {rooms.map((room) => (
                  <div key={room.roomNumber} className="col-md-6 col-lg-4">
                    <RoomCard room={room} onBook={handleBook} />
                  </div>
                ))}
              </div>
            )}
          </>
        )}

        {activeTab === 'bookings' && (
          <div className="card">
            <div className="card-header">
              <h5 className="mb-0">Список бронирований</h5>
            </div>
            <div className="card-body">
              <BookingList
                bookings={bookings}
                onConfirm={handleConfirmBooking}
                onCancel={handleCancelBooking}
              />
            </div>
          </div>
        )}

        {showBookingModal && selectedRoom && (
          <BookingModal
            room={selectedRoom}
            show={showBookingModal}
            onClose={() => {
              setShowBookingModal(false);
              setSelectedRoom(null);
            }}
            onSubmit={handleBookingSubmit}
          />
        )}
      </div>
    </div>
  );
}

export default App;
