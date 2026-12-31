using Microsoft.EntityFrameworkCore;
using MLG.Entities;

namespace MLG.Data.Repositories
{
    public class PurchaseRepository : IPurchaseRepository
    {
        private readonly AppDbContext _context;

        public PurchaseRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<(List<CustomerProduct> Data, int Total)> GetPaginatedAsync(int customerId, int page, int limit, string? search)
        {
            var query = _context.CustomerProducts
                .AsNoTracking()
                .Where(cp => cp.CustomerId == customerId);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();

                query = query.Where(cp =>
                    cp.Product.Code.Contains(term) ||
                    cp.Product.Description.Contains(term));
            }

            var total = await query.CountAsync();
            var offset = ((long)page - 1) * limit;

            if (offset >= total) return (new List<CustomerProduct>(), total);

            var purchases = await query
                .Include(cp => cp.Product)
                .OrderByDescending(cp => cp.PurchasedAt)
                .ThenByDescending(cp => cp.Id)
                .Skip((int)offset)
                .Take(limit)
                .ToListAsync();

            return (purchases, total);
        }

        public async Task<bool> TryCreateAsync(IReadOnlyCollection<CustomerProduct> purchases)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            foreach (var purchase in purchases.OrderBy(p => p.ProductId))
            {
                var affectedRows = await _context.Products
                    .Where(p => p.Id == purchase.ProductId && p.Stock >= purchase.Quantity)
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(p => p.Stock, p => p.Stock - purchase.Quantity));

                if (affectedRows == 0)
                {
                    await transaction.RollbackAsync();
                    return false;
                }
            }

            _context.CustomerProducts.AddRange(purchases);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return true;
        }
    }
}