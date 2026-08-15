using NLayerProject.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace NLayerProject.Services.Interfaces
{
    public interface ICustomerService
    {
        Task Add(Customer customer);
        Task Delete(int id);
        Task Update(Customer customer);
        Task<List<Customer>> SelectAllCustomers();


    }
}
