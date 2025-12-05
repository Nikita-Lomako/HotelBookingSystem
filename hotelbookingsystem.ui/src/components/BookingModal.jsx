import React, { useState } from 'react';

const BookingModal = ({ room, show, onClose, onSubmit }) => {
  const [bookingData, setBookingData] = useState({
    guestName: '',
    guestEmail: '',
    checkIn: '',
    checkOut: '',
    priceStrategy: 'Regular'
  });

  const [errors, setErrors] = useState({});

  if (!show) return null;

  const handleChange = (e) => {
    const { name, value } = e.target;
    setBookingData(prev => ({
      ...prev,
      [name]: value
    }));
    // Очистить ошибку при изменении
    if (errors[name]) {
      setErrors(prev => ({
        ...prev,
        [name]: ''
      }));
    }
  };

  const validate = () => {
    const newErrors = {};
    
    if (!bookingData.guestName.trim()) {
      newErrors.guestName = 'Имя обязательно';
    }
    
    if (!bookingData.guestEmail.trim()) {
      newErrors.guestEmail = 'Email обязателен';
    } else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(bookingData.guestEmail)) {
      newErrors.guestEmail = 'Некорректный email';
    }
    
    if (!bookingData.checkIn) {
      newErrors.checkIn = 'Дата заезда обязательна';
    }
    
    if (!bookingData.checkOut) {
      newErrors.checkOut = 'Дата выезда обязательна';
    } else if (bookingData.checkIn && bookingData.checkOut <= bookingData.checkIn) {
      newErrors.checkOut = 'Дата выезда должна быть позже даты заезда';
    }
    
    setErrors(newErrors);
    return Object.keys(newErrors).length === 0;
  };

  const handleSubmit = (e) => {
    e.preventDefault();
    
    if (!validate()) {
      return;
    }

    onSubmit({
      roomNumber: room.roomNumber,
      ...bookingData
    });
  };

  const calculateDays = () => {
    if (bookingData.checkIn && bookingData.checkOut) {
      const checkIn = new Date(bookingData.checkIn);
      const checkOut = new Date(bookingData.checkOut);
      const diffTime = Math.abs(checkOut - checkIn);
      const diffDays = Math.ceil(diffTime / (1000 * 60 * 60 * 24));
      return diffDays > 0 ? diffDays : 0;
    }
    return 0;
  };

  const days = calculateDays();
  const estimatedPrice = days * room.basePrice;

  return (
    <div className="modal show d-block" tabIndex="-1" style={{ backgroundColor: 'rgba(0,0,0,0.5)' }}>
      <div className="modal-dialog modal-dialog-centered">
        <div className="modal-content">
          <div className="modal-header">
            <h5 className="modal-title">Бронирование номера {room.roomNumber}</h5>
            <button type="button" className="btn-close" onClick={onClose}></button>
          </div>
          <form onSubmit={handleSubmit}>
            <div className="modal-body">
              <div className="mb-3">
                <label className="form-label">Тип номера</label>
                <input 
                  type="text" 
                  className="form-control" 
                  value={room.type} 
                  disabled 
                />
              </div>
              
              <div className="mb-3">
                <label htmlFor="guestName" className="form-label">
                  Имя гостя <span className="text-danger">*</span>
                </label>
                <input
                  type="text"
                  className={`form-control ${errors.guestName ? 'is-invalid' : ''}`}
                  id="guestName"
                  name="guestName"
                  value={bookingData.guestName}
                  onChange={handleChange}
                  required
                />
                {errors.guestName && (
                  <div className="invalid-feedback">{errors.guestName}</div>
                )}
              </div>

              <div className="mb-3">
                <label htmlFor="guestEmail" className="form-label">
                  Email <span className="text-danger">*</span>
                </label>
                <input
                  type="email"
                  className={`form-control ${errors.guestEmail ? 'is-invalid' : ''}`}
                  id="guestEmail"
                  name="guestEmail"
                  value={bookingData.guestEmail}
                  onChange={handleChange}
                  required
                />
                {errors.guestEmail && (
                  <div className="invalid-feedback">{errors.guestEmail}</div>
                )}
              </div>

              <div className="row">
                <div className="col-md-6 mb-3">
                  <label htmlFor="checkIn" className="form-label">
                    Дата заезда <span className="text-danger">*</span>
                  </label>
                  <input
                    type="date"
                    className={`form-control ${errors.checkIn ? 'is-invalid' : ''}`}
                    id="checkIn"
                    name="checkIn"
                    value={bookingData.checkIn}
                    onChange={handleChange}
                    min={new Date().toISOString().split('T')[0]}
                    required
                  />
                  {errors.checkIn && (
                    <div className="invalid-feedback">{errors.checkIn}</div>
                  )}
                </div>

                <div className="col-md-6 mb-3">
                  <label htmlFor="checkOut" className="form-label">
                    Дата выезда <span className="text-danger">*</span>
                  </label>
                  <input
                    type="date"
                    className={`form-control ${errors.checkOut ? 'is-invalid' : ''}`}
                    id="checkOut"
                    name="checkOut"
                    value={bookingData.checkOut}
                    onChange={handleChange}
                    min={bookingData.checkIn || new Date().toISOString().split('T')[0]}
                    required
                  />
                  {errors.checkOut && (
                    <div className="invalid-feedback">{errors.checkOut}</div>
                  )}
                </div>
              </div>

              <div className="mb-3">
                <label htmlFor="priceStrategy" className="form-label">Стратегия ценообразования</label>
                <select
                  className="form-select"
                  id="priceStrategy"
                  name="priceStrategy"
                  value={bookingData.priceStrategy}
                  onChange={handleChange}
                >
                  <option value="Regular">Обычный тариф</option>
                  <option value="Weekend">Выходной тариф</option>
                  <option value="Seasonal">Сезонный тариф</option>
                </select>
              </div>

              {days > 0 && (
                <div className="alert alert-info">
                  <strong>Период:</strong> {days} {days === 1 ? 'ночь' : days < 5 ? 'ночи' : 'ночей'}<br />
                  <strong>Базовая цена:</strong> {estimatedPrice.toLocaleString('ru-RU')} ₽
                </div>
              )}
            </div>
            <div className="modal-footer">
              <button type="button" className="btn btn-secondary" onClick={onClose}>
                Отмена
              </button>
              <button type="submit" className="btn btn-primary">
                Забронировать
              </button>
            </div>
          </form>
        </div>
      </div>
    </div>
  );
};

export default BookingModal;

