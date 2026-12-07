using Microsoft.EntityFrameworkCore;
using ProductCatalogData.Database;
using ProductCatalogData.Entities;
using ProductCatalogMini.Services.DTOs.Suppliers;
using ProductCatalogMini.Services.Interfaces;

namespace ProductCatalogMini.Services
{
    public class SupplierService : ISupplierService
    {
        private readonly ApplicationDbContext _context;

        public SupplierService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<SupplierListDto>> GetAllAsync()
        {
            return await _context.Suppliers
                .Select(s => new SupplierListDto
                {
                    Id = s.Id,
                    CompanyName = s.CompanyName
                })
                .ToListAsync();
        }

        public async Task<bool> SupplierExistsAsync(string companyName)
        {
            var normalizedName = companyName.Trim().ToLower();

            return await _context.Suppliers
                .AnyAsync(s => s.CompanyName.ToLower() == normalizedName);
        }

        public async Task CreateAsync(CreateSupplierDto dto)
        {
            var supplier = new Supplier
            {
                CompanyName = dto.CompanyName.Trim(),
                Email = dto.Email.Trim(),
                Phone = dto.Phone.Trim()
            };

            _context.Suppliers.Add(supplier);
            await _context.SaveChangesAsync();
        }
    }
}