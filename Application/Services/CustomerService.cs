using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Application.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository repository;
        private static readonly Regex PhMobileRegex = new(@"^(\+?63|0)9\d{9}$", RegexOptions.Compiled);
        public CustomerService(ICustomerRepository _repository)
        {
            repository = _repository;
        }

        private static void ValidateCustomer(CreateCustomerDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.FirstName))
                throw new ArgumentException("First name is required.");

            if (string.IsNullOrWhiteSpace(dto.LastName))
                throw new ArgumentException("Last name is required.");

            if (string.IsNullOrWhiteSpace(dto.Email) || !dto.Email.Contains('@'))
                throw new ArgumentException("A valid email address is required.");

            if (string.IsNullOrWhiteSpace(dto.PhoneNumber) || !PhMobileRegex.IsMatch(dto.PhoneNumber))
                throw new ArgumentException("Phone number must be a valid PH mobile number (+63/09).");
        }
        public async Task<CustomerDTO> CreateCustomerAsync(CreateCustomerDTO dto)
        {
            ValidateCustomer(dto);

            var customer = new Customers
            {
                Id = Guid.NewGuid(),
                FirstName = dto.FirstName.Trim(),
                LastName = dto.LastName.Trim(),
                Email = dto.Email.Trim().ToLowerInvariant(),
                PhoneNumber = dto.PhoneNumber.Trim(),
                Signature = dto.Signature,
                DateCreated = DateTime.UtcNow
            };

            var created = await repository.CreateAsync(customer);
            return MapToDto(created);
        }
        public async Task<CustomerDTO?> GetCustomerByIdAsync(Guid id)
        {
            var customer = await repository.GetByIdAsync(id);
            return customer is null ? null : MapToDto(customer);
        }

        public async Task<IEnumerable<CustomerDTO>> GetAllCustomersAsync()
        {
            var customers = await repository.GetAllAsync();
            return customers.Select(MapToDto);
        }
        private static CustomerDTO MapToDto(Customers customer) => new()
        {
            Id = customer.Id,
            FirstName = customer.FirstName,
            LastName = customer.LastName,
            Email = customer.Email,
            PhoneNumber = customer.PhoneNumber,
            Signature = customer.Signature,
            DateCreated = customer.DateCreated
        };
    }
}
