using Dapper;
using NLayerProject.Entities;
using NLayerProject.Functions.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Text;

namespace NLayerProject.Functions.Repositories
{
    public class ReservationREPO : IReservationREPO
    {
        public async Task Add(Reservation reservation)
        {
            using IDbConnection db = ConnectionString.GetConnection();
            await db.ExecuteAsync("AddReservation", reservation, commandType: CommandType.StoredProcedure);
        }

        public async Task CancelReservation(int id)
        {
            using IDbConnection db = ConnectionString.GetConnection();
            await db.ExecuteAsync("CancelReservation", new { Id = id }, commandType: CommandType.StoredProcedure);
        }
        public async Task<List<MonthlyRevnue>> GetMonthlyRevenue()
        {
            using IDbConnection db = ConnectionString.GetConnection();
            var result = await db.QueryAsync<MonthlyRevnue>("GetMonthlyRevenue", commandType: CommandType.StoredProcedure);
                return result.AsList();
        }
        public async Task<List<CustomerReservationHistory>> GetCustomerReservationHistory(int customerId)
        {
            using IDbConnection db = ConnectionString.GetConnection();
            var result = await db.QueryAsync<CustomerReservationHistory>("GetCustomerReservationHistory", new { CustomerId = customerId }, commandType: CommandType.StoredProcedure);
            return result.AsList();
        }
    }
}
