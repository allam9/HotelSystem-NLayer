CREATE PROCEDURE AddRoom
@RoomNumber int,
@RoomType nvarchar(50),
@PricePerNight int,
@Status nvarchar(50)
AS
BEGIN
INSERT INTO Rooms(RoomNumber,RoomType,PricePerNight,Status)
VALUES(@RoomNumber,@RoomType,@PricePerNight,@Status)
END
