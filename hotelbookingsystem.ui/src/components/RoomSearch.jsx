import React, { useState } from 'react';

const RoomSearch = ({ onSearch }) => {
  const [searchParams, setSearchParams] = useState({
    checkIn: '',
    checkOut: '',
    roomType: '',
    minCapacity: ''
  });

  const handleSubmit = (e) => {
    e.preventDefault();
    const params = {};
    
    if (searchParams.checkIn) params.checkIn = searchParams.checkIn;
    if (searchParams.checkOut) params.checkOut = searchParams.checkOut;
    if (searchParams.roomType) params.roomType = searchParams.roomType;
    if (searchParams.minCapacity) params.minCapacity = parseInt(searchParams.minCapacity);
    
    onSearch(params);
  };

  const handleChange = (e) => {
    const { name, value } = e.target;
    setSearchParams(prev => ({
      ...prev,
      [name]: value
    }));
  };

  return (
    <div className="card mb-4">
      <div className="card-header bg-primary text-white">
        <h5 className="mb-0">Поиск номеров</h5>
      </div>
      <div className="card-body">
        <form onSubmit={handleSubmit}>
          <div className="row g-3">
            <div className="col-md-3">
              <label htmlFor="checkIn" className="form-label">Дата заезда</label>
              <input
                type="date"
                className="form-control"
                id="checkIn"
                name="checkIn"
                value={searchParams.checkIn}
                onChange={handleChange}
                min={new Date().toISOString().split('T')[0]}
              />
            </div>
            <div className="col-md-3">
              <label htmlFor="checkOut" className="form-label">Дата выезда</label>
              <input
                type="date"
                className="form-control"
                id="checkOut"
                name="checkOut"
                value={searchParams.checkOut}
                onChange={handleChange}
                min={searchParams.checkIn || new Date().toISOString().split('T')[0]}
              />
            </div>
            <div className="col-md-3">
              <label htmlFor="roomType" className="form-label">Тип номера</label>
              <select
                className="form-select"
                id="roomType"
                name="roomType"
                value={searchParams.roomType}
                onChange={handleChange}
              >
                <option value="">Все типы</option>
                <option value="Standard">Стандартный</option>
                <option value="Deluxe">Делюкс</option>
                <option value="Suite">Люкс</option>
                <option value="Family">Семейный</option>
              </select>
            </div>
            <div className="col-md-3">
              <label htmlFor="minCapacity" className="form-label">Мин. вместимость</label>
              <input
                type="number"
                className="form-control"
                id="minCapacity"
                name="minCapacity"
                value={searchParams.minCapacity}
                onChange={handleChange}
                min="1"
                placeholder="Количество гостей"
              />
            </div>
          </div>
          <div className="mt-3">
            <button type="submit" className="btn btn-primary">
              <i className="bi bi-search"></i> Найти номера
            </button>
            <button 
              type="button" 
              className="btn btn-secondary ms-2"
              onClick={() => {
                setSearchParams({ checkIn: '', checkOut: '', roomType: '', minCapacity: '' });
                onSearch({});
              }}
            >
              Сбросить
            </button>
          </div>
        </form>
      </div>
    </div>
  );
};

export default RoomSearch;

