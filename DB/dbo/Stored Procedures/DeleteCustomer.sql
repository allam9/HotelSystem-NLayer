

CREATE PROCEDURE DeleteCustomer
@Id int
AS
BEGIN
    DELETE FROM Customers
    WHERE Id = @Id
END
