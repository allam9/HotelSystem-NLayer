using NLayerProject.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace NLayerProject.Functions.Interfaces
{
    public interface IReservationREPO
    {
        Task Add(Reservation reservation);

        Task CancelReservation(int id);

        Task<List<MonthlyRevnue>> GetMonthlyRevenue();

        Task<List<CustomerReservationHistory>> GetCustomerReservationHistory(int customerId);

    }

}
