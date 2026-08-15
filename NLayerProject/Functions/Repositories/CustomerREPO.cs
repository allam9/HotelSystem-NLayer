using Dapper;
using NLayerProject.Entities;
using NLayerProject.Repositories.Repositories;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace NLayerProject.Functions.Repositories
{
    public class CustomerREPO : ICustomerREPO
    {
        public async Task Add(Customer customer)
        {
            using IDbConnection db = ConnectionString.GetConnection();
            await  db.ExecuteAsync("AddCustomer", customer, commandType: CommandType.StoredProcedure);
        }

        public async Task Delete(int id)
        {
            using IDbConnection db = ConnectionString.GetConnection();
            await db.ExecuteAsync("DeleteCustomer", new { Id = id }, commandType: CommandType.StoredProcedure); 
        }

        public async Task<List<Customer>> SelectAllCustomers()
        {
            using IDbConnection db = ConnectionString.GetConnection();
            var result = await db.QueryAsync<Customer>("SelectAllCustomers", commandType: CommandType.StoredProcedure);
            return result.AsList();

        }

        public async Task Update(Customer customer)
        {
            using IDbConnection db = ConnectionString.GetConnection();
            await db.ExecuteAsync("UpdateCustomer", customer, commandType: CommandType.StoredProcedure);
        }
    }
}
