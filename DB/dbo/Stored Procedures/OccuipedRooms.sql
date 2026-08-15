
CREATE PROCEDURE OccuipedRooms
AS
BEGIN 
SELECT * FROM Rooms
WHERE Status = 'Occupied'
END