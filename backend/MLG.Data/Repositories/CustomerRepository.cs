using Microsoft.EntityFrameworkCore;
using MLG.Entities;

namespace MLG.Data.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly AppDbContext _context;

        public CustomerRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Customer> CreateAsync(Customer customer)
        {
            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            return customer;
        }

        public async Task DeleteAsync(Customer customer)
        {
            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
        }

        public Task<bool> ExistsByEmailAsync(string email, int? excludeCustomerId = null)
        {
            return _context.Customers.AnyAsync(c =>
                c.Email == email &&
                (!excludeCustomerId.HasValue || c.Id != excludeCustomerId.Value));
        }

        public Task<Customer?> GetByEmailAsync(string email)
        {
            return _context.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.Email == email);
        }

        public Task<Customer?> GetByIdAsync(int id)
        {
            return _context.Customers.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<(List<Customer> Data, int Total)> GetPaginatedAsync(int page, int limit, string? search)
        {
            var query = _context.Customers.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();

                query = query.Where(c =>
                    c.FirstName.Contains(term) ||
                    c.LastName.Contains(term) ||
                    c.Email.Contains(term) ||
                    c.Address.Contains(term));
            }

            var total = await query.CountAsync();
            var offset = ((long)page - 1) * limit;

            if (offset >= total) return (new List<Customer>(), total);

            var customers = await query
                .OrderBy(c => c.Id)
                .Skip((int)offset)
                .Take(limit)
                .ToListAsync();

            return (customers, total);
        }

        public Task<bool> HasPurchasesAsync(int customerId)
        {
            return _context.CustomerProducts.AnyAsync(cp => cp.CustomerId == customerId);
        }

        public async Task UpdateAsync(Customer customer)
        {
            _context.Customers.Update(customer);
            await _context.SaveChangesAsync();
        }
    }
}