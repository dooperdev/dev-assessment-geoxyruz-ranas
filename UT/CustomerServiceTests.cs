using Application.DTOs;
using Application.Services;
using Castle.Core.Resource;
using Domain.Entities;
using Domain.Interfaces;
using Moq;
using Xunit;

namespace UT
{
    public class CustomerServiceTests
    {
        private readonly Mock<ICustomerRepository> _mockRepo;
        private readonly CustomerService _service;

        public CustomerServiceTests()
        {
            _mockRepo = new Mock<ICustomerRepository>();
            _service = new CustomerService(_mockRepo.Object);
        }

        [Fact]
        public async Task CreateCustomer_ValidInput_ReturnsCustomerDto()
        {
            var dto = new CreateCustomerDTO
            {
                FirstName = "Geo",
                LastName = "Ranas",
                Email = "geo@gmail.com",
                PhoneNumber = "09123456789"
            };

            _mockRepo.Setup(r => r.CreateAsync(It.IsAny<Customers>()))
                     .ReturnsAsync((Customers c) => c);

            var result = await _service.CreateCustomerAsync(dto);

            Assert.Equal("Geo", result.FirstName);
            Assert.Equal("Ranas", result.LastName);
            Assert.Equal("geo@gmail.com", result.Email);
            Assert.NotEqual(Guid.Empty, result.Id);
            _mockRepo.Verify(r => r.CreateAsync(It.IsAny<Customers>()), Times.Once);
        }

        [Fact]
        public async Task CreateCustomer_EmailNormalisedToLowercase()
        {
            var dto = new CreateCustomerDTO
            {
                FirstName = "Xyruz",
                LastName = "Ranas",
                Email = "XYRUZ@GMAIL.COM",
                PhoneNumber = "09123456789"
            };

            _mockRepo.Setup(r => r.CreateAsync(It.IsAny<Customers>()))
                     .ReturnsAsync((Customers c) => c);

            var result = await _service.CreateCustomerAsync(dto);

            Assert.Equal("xyruz@gmail.com", result.Email);
        }

        [Theory]
        [InlineData("", "Ranas", "xexe@gmail.com", "09123456789")]
        [InlineData("Xexe", "", "xexe@gmail.com", "09123456789")]
        [InlineData("Xexe", "Ranas", "invalidemail", "09123456789")]
        [InlineData("Xexe", "Ranas", "", "09123456789")]
        [InlineData("Xexe", "Ranas", "xexe@gmail    ", "")]
        [InlineData("Xexe", "Ranas", "xexe@gmail.com", "0123456789")]   // not PH mobile
        [InlineData("Xexe", "Ranas", "xexe@gmail.com", "9123456789")]   // missing leading 0/+63
        [InlineData("Xexe", "Ranas", "xexe@gmail.com", "0912345678")]   // too short
        [InlineData("Xexe", "Ranas", "xexe@gmail.com", "091234567890")] // too long
        public async Task CreateCustomer_InvalidInput_ThrowsArgumentException(
            string firstName, string lastName, string email, string phone)
        {
            var dto = new CreateCustomerDTO
            {
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                PhoneNumber = phone
            };

            await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateCustomerAsync(dto));
        }

        [Theory]
        [InlineData("09123456789")]
        [InlineData("+639123456789")]
        [InlineData("639123456789")]
        public async Task CreateCustomer_ValidPhMobileFormats_Accepted(string phone)
        {
            var dto = new CreateCustomerDTO
            {
                FirstName = "Geo",
                LastName = "Xexe",
                Email = "geo.xexe@gmail.com",
                PhoneNumber = phone
            };

            _mockRepo.Setup(r => r.CreateAsync(It.IsAny<Customers>()))
                     .ReturnsAsync((Customers c) => c);

            var result = await _service.CreateCustomerAsync(dto);

            Assert.Equal(phone, result.PhoneNumber);
        }

        [Fact]
        public async Task GetCustomerById_ExistingId_ReturnsCustomerDto()
        {
            var id = Guid.NewGuid();
            var customer = new Customers
            {
                Id = id,
                FirstName = "Bea",
                LastName = "Ranas",
                Email = "bea@gmail.com",
                PhoneNumber = "09987654321",
                DateCreated = DateTime.UtcNow
            };

            _mockRepo.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(customer);

            var result = await _service.GetCustomerByIdAsync(id);

            Assert.NotNull(result);
            Assert.Equal(id, result.Id);
            Assert.Equal("Bea", result.FirstName);
        }

        [Fact]
        public async Task GetCustomerById_NonExistingId_ReturnsNull()
        {
            _mockRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Customers?)null);

            var result = await _service.GetCustomerByIdAsync(Guid.NewGuid());

            Assert.Null(result);
        }

        [Fact]
        public async Task GetAllCustomers_ReturnsAllMappedCustomers()
        {
            var customers = new List<Customers>
        {
            new() { Id = Guid.NewGuid(), FirstName = "A", LastName = "B", Email = "a@b.com", PhoneNumber = "09111111111", DateCreated = DateTime.UtcNow },
            new() { Id = Guid.NewGuid(), FirstName = "C", LastName = "D", Email = "c@d.com", PhoneNumber = "09222222222", DateCreated = DateTime.UtcNow }
        };

            _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(customers);

            var result = (await _service.GetAllCustomersAsync()).ToList();

            Assert.Equal(2, result.Count);
            Assert.Equal("A", result[0].FirstName);
            Assert.Equal("C", result[1].FirstName);
        }
    }
}