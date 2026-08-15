CREATE PROCEDURE AvailableRooms
AS
BEGIN
SELECT * FROM Rooms
WHERE Status = 'Available'
END
