using Microsoft.AspNetCore.Identity;
using MLG.Business.DTOs;
using MLG.Data.Repositories;
using MLG.Entities;

namespace MLG.Business.Services
{
    public class CustomerService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IPasswordHasher<Customer> _passwordHasher;

        public CustomerService(
            ICustomerRepository customerRepository,
            IPasswordHasher<Customer> passwordHasher)
        {
            _customerRepository = customerRepository;
            _passwordHasher = passwordHasher;
        }


        public async Task<(CustomerSaveResult Result, CustomerDto? Customer)> CreateAsync(CustomerCreateDto request)
        {
            var email = request.Email.Trim().ToLowerInvariant();

            if (await _customerRepository.ExistsByEmailAsync(email)) return (CustomerSaveResult.DuplicateEmail, null);

            var customer = new Customer
            {
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                Address = request.Address.Trim(),
                Email = email
            };

            customer.PasswordHash = _passwordHasher.HashPassword(customer, request.Password);

            var createdCustomer = await _customerRepository.CreateAsync(customer);

            return (CustomerSaveResult.Success, MapToDto(createdCustomer));
        }

        public async Task<(CustomerSaveResult Result, CustomerDto? Customer)> UpdateAsync( int id, CustomerRequestDto request)
        {

            var customer = await _customerRepository.GetByIdAsync(id);

            if (customer == null) return (CustomerSaveResult.NotFound, null);

            var email = request.Email.Trim().ToLowerInvariant();

            if (await _customerRepository.ExistsByEmailAsync(email, id))
                return (CustomerSaveResult.DuplicateEmail, null);

            customer.FirstName = request.FirstName.Trim();
            customer.LastName = request.LastName.Trim();
            customer.Address = request.Address.Trim();
            customer.Email = email;

            await _customerRepository.UpdateAsync(customer);

            return (CustomerSaveResult.Success, MapToDto(customer));
        }

        public async Task<CustomerDto?> GetByIdAsync(int id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);

            if (customer == null) return null;

            return MapToDto(customer);
        }

        public async Task<PaginatedResponseDto<CustomerDto>> GetPaginatedAsync(PaginationQueryDto query) {
            var (customers, total) = await _customerRepository.GetPaginatedAsync(
                query.Page,
                query.Limit,
                query.Search);

            var totalPages = (int)Math.Ceiling((double)total / query.Limit);

            return new PaginatedResponseDto<CustomerDto>
            {
                Data = customers.Select(MapToDto).ToList(),
                Pagination = new PaginationDto
                {
                    Page = query.Page,
                    Limit = query.Limit,
                    Total = total,
                    TotalPages = totalPages,
                    HasNextPage = query.Page < totalPages,
                    HasPreviousPage = query.Page > 1
                }
            };
        }

        public async Task<CustomerDeleteResult> DeleteAsync(int id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);

            if (customer == null) return CustomerDeleteResult.NotFound;
            if (customer.IsAdmin) return CustomerDeleteResult.AdminProtected;

            if (await _customerRepository.HasPurchasesAsync(id)) return CustomerDeleteResult.HasPurchases;

            await _customerRepository.DeleteAsync(customer);

            return CustomerDeleteResult.Deleted;
        }


        private static CustomerDto MapToDto(Customer customer) {
            return new CustomerDto
            {
                Id = customer.Id,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                Address = customer.Address,
                Email = customer.Email,
                IsAdmin = customer.IsAdmin
            };
        }
    }
}


