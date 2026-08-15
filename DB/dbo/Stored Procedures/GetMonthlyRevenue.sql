CREATE PROCEDURE GetMonthlyRevenue
AS
BEGIN
    SELECT
        YEAR(CheckInDate) AS Year,
        MONTH(CheckInDate) AS Month,
        SUM(TotalAmount) AS MonthlyRevenue
    FROM Reservations
    WHERE Status <> 'Cancelled'
    GROUP BY
        YEAR(CheckInDate),
        MONTH(CheckInDate)
    ORDER BY
        YEAR(CheckInDate),
        MONTH(CheckInDate)
END
