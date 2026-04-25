using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly AppDbContext context;

        public CustomerRepository(AppDbContext _context)
        {
            context = _context;
        }

        public async Task<Customers> CreateAsync(Customers customer)
        {
            context.Customers.Add(customer);
            await context.SaveChangesAsync();
            return customer;
        }

        public async Task<Customers?> GetByIdAsync(Guid id)
        {
            return await context.Customers.FindAsync(id);
        }

        public async Task<IEnumerable<Customers>> GetAllAsync()
        {
            return await context.Customers
                .OrderByDescending(c => c.DateCreated)
                .ToListAsync();
        }

    }
}
