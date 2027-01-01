using Microsoft.AspNetCore.Identity;
using MLG.Business.DTOs;
using MLG.Data.Repositories;
using MLG.Entities;

namespace MLG.Business.Services
{
    public class AuthService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IPasswordHasher<Customer> _passwordHasher;

        public AuthService(
            ICustomerRepository customerRepository,
            IPasswordHasher<Customer> passwordHasher)
        {

            _customerRepository = customerRepository;
            _passwordHasher = passwordHasher;
        }


        public async Task<CustomerDto?> ValidateCredentialsAsync(LoginRequestDto request)
        {
            var email = request.Email.Trim().ToLowerInvariant();

            var customer = await _customerRepository.GetByEmailAsync(email);

            if (customer == null) return null;

            var result = _passwordHasher.VerifyHashedPassword(
                customer,
                customer.PasswordHash,
                request.Password);

            if (result == PasswordVerificationResult.Failed) return null;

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