CREATE PROCEDURE GetCustomerReservationHistory
    @CustomerId int
AS
BEGIN
    SELECT
        R.Id,
        R.CustomerId,
        C.FullName,
        R.RoomId,
        RO.RoomNumber,
        RO.RoomType,
        R.CheckInDate,
        R.CheckOutDate,
        R.TotalAmount,
        R.Status
    FROM Reservations R
    INNER JOIN Customers C
        ON R.CustomerId = C.Id
    INNER JOIN Rooms RO
        ON R.RoomId = RO.Id
    WHERE R.CustomerId = @CustomerId
    ORDER BY R.CheckInDate DESC
END
