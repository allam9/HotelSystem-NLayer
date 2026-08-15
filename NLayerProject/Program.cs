using NLayerProject.Entities;
using NLayerProject.Functions.Interfaces;
using NLayerProject.Functions.Repositories;
using NLayerProject.Repositories.Repositories;
using NLayerProject.Services.Interfaces;
using NLayerProject.Services.Service;

class Program
{
    static void Main(string[] args)
    {
        ICustomerREPO customerRepo = new CustomerREPO();
        IRoomREPO roomRepo = new RoomREPO();
        IReservationREPO reservationRepo = new ReservationREPO();

        
        ICustomerService customerService = new CustomerService(customerRepo);
        IRoomService roomService = new RoomService(roomRepo);
        IReservationService reservationService = new ReservationService(reservationRepo);


        
        Customer customer = new Customer
        {
            FullName = "Ahmad Ali",
            Phone = 0791234567,
            Email = "ahmad@gmail.com"
        };

        customerService.Add(customer);


        
        Room room = new Room
        {
            RoomNumber = 101,
            RoomType = "Single",
            PricePerNight = 50,
            Status = "Available"
        };

        roomService.Add(room);


        
        Reservation reservation = new Reservation
        {
            CustomerId = 1,
            RoomId = 1,
            CheckInDate = new DateTime(2026, 8, 20),
            CheckOutDate = new DateTime(2026, 8, 23),
            TotalAmount = 150,
            Status = "Confirmed"
        };

        reservationService.Add(reservation);


        
        roomService.CheckIn(1);

        roomService.CheckOut(1);

        reservationService.GetCustomerReservationHistory(1);

        reservationService.GetMonthlyRevenue();

        reservationService.CancelReservation(1);


        Console.WriteLine("All tests executed.");
    }
}