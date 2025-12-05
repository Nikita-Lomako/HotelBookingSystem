import React from 'react';

const RoomCard = ({ room, onBook }) => {
  const getRoomTypeName = (type) => {
    const types = {
      Standard: 'Стандартный',
      Deluxe: 'Делюкс',
      Suite: 'Люкс',
      Family: 'Семейный'
    };
    return types[type] || type;
  };

  const getRoomTypeBadge = (type) => {
    const badges = {
      Standard: 'bg-secondary',
      Deluxe: 'bg-info',
      Suite: 'bg-warning',
      Family: 'bg-success'
    };
    return badges[type] || 'bg-secondary';
  };

  return (
    <div className="card mb-4 shadow-sm">
      <div className="card-body">
        <div className="d-flex justify-content-between align-items-start mb-3">
          <div>
            <h5 className="card-title mb-1">Номер {room.roomNumber}</h5>
            <span className={`badge ${getRoomTypeBadge(room.type)} text-white`}>
              {getRoomTypeName(room.type)}
            </span>
          </div>
          <div className="text-end">
            <h4 className="text-primary mb-0">{room.basePrice} ₽</h4>
            <small className="text-muted">за ночь</small>
          </div>
        </div>
        
        <p className="card-text text-muted">{room.description}</p>
        
        <div className="d-flex justify-content-between align-items-center">
          <div>
            <small className="text-muted">
              <i className="bi bi-people"></i> Вместимость: {room.capacity} чел.
            </small>
          </div>
          <div>
            {room.isAvailable ? (
              <span className="badge bg-success">Доступен</span>
            ) : (
              <span className="badge bg-danger">Занят</span>
            )}
          </div>
        </div>
        
        {room.isAvailable && onBook && (
          <button 
            className="btn btn-primary w-100 mt-3"
            onClick={() => onBook(room)}
          >
            Забронировать
          </button>
        )}
      </div>
    </div>
  );
};

export default RoomCard;

