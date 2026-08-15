CREATE PROCEDURE BookRoom
    @CustomerId int,
    @RoomId int,
    @CheckInDate date,
    @CheckOutDate date,
    @TotalAmount int,
    @Status nvarchar(50)
AS
BEGIN
    INSERT INTO Reservations
    (
        CustomerId,
        RoomId,
        CheckInDate,
        CheckOutDate,
        TotalAmount,
        Status
    )
    VALUES
    (
        @CustomerId,
        @RoomId,
        @CheckInDate,
        @CheckOutDate,
        @TotalAmount,
        @Status
    )
END
