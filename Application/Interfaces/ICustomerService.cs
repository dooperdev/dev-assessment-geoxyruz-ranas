using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface ICustomerService
    {
        Task<CustomerDTO> CreateCustomerAsync(CreateCustomerDTO dto);
        Task<CustomerDTO?> GetCustomerByIdAsync(Guid id);
        Task<IEnumerable<CustomerDTO>> GetAllCustomersAsync();
    }
}
