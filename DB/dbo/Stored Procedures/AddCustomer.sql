/*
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
*/
/*
CREATE PROCEDURE UpdateRoom
@Id int,
@RoomNumber int,
@RoomType nvarchar(50),
@PricePerNight int,
@Status nvarchar(50)
AS
BEGIN
Update Rooms 
SET RoomNumber = @RoomNumber , RoomType = @RoomType, PricePerNight = @PricePerNight, Status = @Status
WHERE Id = @Id
END
*/
/*
CREATE PROCEDURE DeleteRoom
@Id int
AS
BEGIN
DELETE FROM Rooms WHERE Id = @Id
END*/
/*
CREATE PROCEDURE SelectAllRooms
AS
BEGIN
SELECT * FROM Rooms
END
*/

CREATE PROCEDURE AddCustomer
@FullName nvarchar(100),
@Phone nvarchar(50),
@Email nvarchar(100)
AS
BEGIN
    INSERT INTO Customers(FullName, Phone, Email)
    VALUES(@FullName, @Phone, @Email)
END
