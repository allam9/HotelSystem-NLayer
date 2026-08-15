CREATE PROCEDURE CancelReservation
    @Id int
AS
BEGIN
    UPDATE Reservations
    SET Status = 'Cancelled'
    WHERE Id = @Id
END
