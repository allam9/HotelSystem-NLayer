CREATE PROCEDURE CheckIn
    @RoomId int
AS
BEGIN
    UPDATE Rooms
    SET Status = 'Occupied'
    WHERE Id = @RoomId
END
