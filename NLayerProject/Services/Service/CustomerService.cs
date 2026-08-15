using NLayerProject.Entities;
using NLayerProject.Repositories.Repositories;
using NLayerProject.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace NLayerProject.Services.Service
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerREPO _repo;

        public CustomerService(ICustomerREPO repo)
        {
             _repo = repo;
        }
        public async Task Add(Customer customer)
        {
           await  _repo.Add(customer);
        }
        public async Task Delete(int id)
        {
            await _repo.Delete(id);
        }
        public async Task Update(Customer customer)
        {
            await _repo.Update(customer);
        }

        public async Task<List<Customer>> SelectAllCustomers()
        {
            return await _repo.SelectAllCustomers();
        }
    }
}
