using NLayerProject.Entities;
using NLayerProject.Functions.Interfaces;
using NLayerProject.Functions.Repositories;
using NLayerProject.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace NLayerProject.Services.Service
{
    public class ReservationService : IReservationService
    {
        private readonly IReservationREPO _repo;


        public ReservationService(IReservationREPO repo)
        {
            _repo = repo;
        }
        
        public async Task Add(Reservation reservation)
        {
            await _repo.Add(reservation);
        }

        public async Task CancelReservation(int id)
        {
            await _repo.CancelReservation(id);
        }

        public async Task<List<MonthlyRevnue>> GetMonthlyRevenue()
        {
            return await _repo.GetMonthlyRevenue();
        }
        
        public async Task<List<CustomerReservationHistory>> GetCustomerReservationHistory(int customerId)
        {
            return await _repo.GetCustomerReservationHistory(customerId);
        }

        

    }
}
