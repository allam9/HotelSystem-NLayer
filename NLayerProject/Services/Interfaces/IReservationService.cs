using NLayerProject.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace NLayerProject.Services.Interfaces
{
    public interface IReservationService
    {
        Task Add(Reservation reservation);
        Task CancelReservation(int id);
        Task<List<MonthlyRevnue>> GetMonthlyRevenue();
        Task<List<CustomerReservationHistory>> GetCustomerReservationHistory(int customerId);
    }
}
