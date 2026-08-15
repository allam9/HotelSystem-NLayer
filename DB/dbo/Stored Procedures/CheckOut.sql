CREATE PROCEDURE CheckOut
    @RoomId int
AS
BEGIN
    UPDATE Rooms
    SET Status = 'Available'
    WHERE Id = @RoomId
END
