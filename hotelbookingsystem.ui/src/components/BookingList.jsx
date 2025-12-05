import React from 'react';

const BookingList = ({ bookings, onConfirm, onCancel }) => {
  const getRoomTypeName = (type) => {
    const types = {
      Standard: 'Стандартный',
      Deluxe: 'Делюкс',
      Suite: 'Люкс',
      Family: 'Семейный'
    };
    return types[type] || type;
  };

  const formatDate = (dateString) => {
    const date = new Date(dateString);
    return date.toLocaleDateString('ru-RU');
  };

  const getStatusBadge = (booking) => {
    if (booking.isCancelled) {
      return <span className="badge bg-danger">Отменено</span>;
    }
    if (booking.isConfirmed) {
      return <span className="badge bg-success">Подтверждено</span>;
    }
    return <span className="badge bg-warning">Ожидает подтверждения</span>;
  };

  if (bookings.length === 0) {
    return (
      <div className="alert alert-info">
        <p className="mb-0">Нет бронирований</p>
      </div>
    );
  }

  return (
    <div className="table-responsive">
      <table className="table table-striped table-hover">
        <thead className="table-dark">
          <tr>
            <th>ID бронирования</th>
            <th>Номер</th>
            <th>Тип</th>
            <th>Гость</th>
            <th>Заезд</th>
            <th>Выезд</th>
            <th>Стоимость</th>
            <th>Статус</th>
            <th>Действия</th>
          </tr>
        </thead>
        <tbody>
          {bookings.map((booking) => (
            <tr key={booking.bookingId}>
              <td><small>{booking.bookingId.substring(0, 8)}...</small></td>
              <td>{booking.roomNumber}</td>
              <td>{getRoomTypeName(booking.roomType)}</td>
              <td>
                <div>{booking.guestName}</div>
                <small className="text-muted">{booking.guestEmail}</small>
              </td>
              <td>{formatDate(booking.checkIn)}</td>
              <td>{formatDate(booking.checkOut)}</td>
              <td><strong>{booking.totalPrice.toLocaleString('ru-RU')} ₽</strong></td>
              <td>{getStatusBadge(booking)}</td>
              <td>
                {!booking.isCancelled && !booking.isConfirmed && (
                  <>
                    <button
                      className="btn btn-sm btn-success me-1"
                      onClick={() => onConfirm(booking.bookingId)}
                      title="Подтвердить"
                    >
                      ✓
                    </button>
                    <button
                      className="btn btn-sm btn-danger"
                      onClick={() => onCancel(booking.bookingId)}
                      title="Отменить"
                    >
                      ✕
                    </button>
                  </>
                )}
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
};

export default BookingList;

