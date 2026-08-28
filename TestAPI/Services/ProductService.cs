
using TestAPI.Data;
using TestAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace TestAPI.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;

        public ProductService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Product> CreateProductAsync(Product product)
        {
            _context.Products.Add(product);

            await _context.SaveChangesAsync();

            return product;
        }

        public async Task<bool> DeleteProductAsync(Guid id)
        {
            var product = await _context.Products
            .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
            {
                return false;
            }

            _context.Products.Remove(product);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<Product?> GetProductByIdAsync(Guid id)
        {
            return await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.ProductId == id);
        }

        public async Task<List<Product>> GetProductsAsync()
        {
            return await _context.Products
            .Include(p => p.Category)
            .ToListAsync();
        }

        public async Task<Product> UpdateProductAsync(Guid id, Product product)
        {
            var existingProduct = await _context.Products
             .FirstOrDefaultAsync(p => p.ProductId == id);

            if (existingProduct == null)
            {
                return null;
            }

            existingProduct.ProductName = product.ProductName;
            existingProduct.Description = product.Description;
            existingProduct.Price = product.Price;
            existingProduct.CategoryId = product.CategoryId;

            await _context.SaveChangesAsync();

            return existingProduct;
        }
    }
}
