using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using InvoiceSystem.Core.Entities;
using InvoiceSystem.Data.Data;
using InvoiceSystem.Core.DTOs;
using InvoiceSystem.Core.Common;
using System.Linq;
using InvoiceSystem.Data.Repositories.Interfaces;

namespace InvoiceSystem.Data.Repositories
{
    public class InvoiceRepository : IInvoiceRepository
    {
        private readonly InvoiceDbContext _context;

        public InvoiceRepository(InvoiceDbContext context)
        {
            _context = context;
        }

        public async Task<Invoice?> GetByIdAsync(Guid id)
        {
            return await _context.Invoices
                .Include(i => i.Items)
                .FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<PagedResult<Invoice>> SearchAsync(InvoiceSearchRequest request)
        {
            var query = _context.Invoices.Include(i => i.Items).AsQueryable();

            if (!string.IsNullOrEmpty(request.SearchTerm))
            {
                var term = request.SearchTerm.ToLower();
                query = query.Where(i => i.CustomerName.ToLower().Contains(term) || i.InvoiceNumber.ToLower().Contains(term));
            }

            if (request.StartDate.HasValue)
            {
                query = query.Where(i => i.Date >= request.StartDate.Value);
            }

            if (request.EndDate.HasValue)
            {
                query = query.Where(i => i.Date <= request.EndDate.Value);
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(i => i.Date)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            return new PagedResult<Invoice>(items, totalCount, request.Page, request.PageSize);
        }

        public async Task<Invoice> AddAsync(Invoice invoice)
        {
            invoice.CreatedAt = DateTime.UtcNow;
            await _context.Invoices.AddAsync(invoice);
            await _context.SaveChangesAsync();
            return invoice;
        }

        public async Task UpdateAsync(Invoice invoice)
        {
            var existingInvoice = await GetByIdAsync(invoice.Id);
            if (existingInvoice != null)
            {
                _context.Entry(existingInvoice).CurrentValues.SetValues(invoice);
                
                // Update properties
                existingInvoice.InvoiceNumber = invoice.InvoiceNumber;
                existingInvoice.CustomerName = invoice.CustomerName;
                existingInvoice.Date = invoice.Date;
                existingInvoice.TotalAmount = invoice.TotalAmount;
                existingInvoice.UpdatedAt = DateTime.UtcNow;

                // Sync items
                _context.InvoiceItems.RemoveRange(existingInvoice.Items);
                if (invoice.Items != null)
                {
                    foreach(var item in invoice.Items)
                    {
                        item.InvoiceId = existingInvoice.Id;
                        _context.InvoiceItems.Add(item);
                    }
                }

                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(Guid id)
        {
            var invoice = await _context.Invoices.FindAsync(id);
            if (invoice != null)
            {
                _context.Invoices.Remove(invoice);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _context.Invoices.AnyAsync(e => e.Id == id);
        }
    }
}
