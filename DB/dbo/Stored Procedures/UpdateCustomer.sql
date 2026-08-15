

CREATE PROCEDURE UpdateCustomer
@Id int,
@FullName nvarchar(100),
@Phone nvarchar(50),
@Email nvarchar(100)
AS
BEGIN
    UPDATE Customers
    SET FullName = @FullName,
        Phone = @Phone,
        Email = @Email
    WHERE Id = @Id
END
