using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using InvoiceSystem.Core.Entities;
using InvoiceSystem.Core.DTOs;
using InvoiceSystem.Core.Common;
using InvoiceSystem.Service.Interfaces;
using InvoiceSystem.Data.Repositories.Interfaces;

namespace InvoiceSystem.Service
{
    public class InvoiceService : IInvoiceService
    {
        private readonly IInvoiceRepository _repository;

        public InvoiceService(IInvoiceRepository repository)
        {
            _repository = repository;
        }

        public async Task<Invoice?> GetInvoiceByIdAsync(Guid id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<PagedResult<Invoice>> SearchInvoicesAsync(InvoiceSearchRequest request)
        {
            return await _repository.SearchAsync(request);
        }

        public async Task<Invoice> CreateInvoiceAsync(Invoice invoice)
        {
            decimal total = 0;
            if (invoice.Items != null)
            {
                foreach(var item in invoice.Items)
                {
                    item.TotalPrice = item.Quantity * item.UnitPrice;
                    total += item.TotalPrice;
                }
            }
            invoice.TotalAmount = total;
            invoice.CreatedAt = DateTime.UtcNow;
            invoice.Date = invoice.Date.ToUniversalTime();

            return await _repository.AddAsync(invoice);
        }

        public async Task UpdateInvoiceAsync(Invoice invoice)
        {
            decimal total = 0;
            if (invoice.Items != null)
            {
                foreach(var item in invoice.Items)
                {
                    item.TotalPrice = item.Quantity * item.UnitPrice;
                    total += item.TotalPrice;
                }
            }
            invoice.TotalAmount = total;
            invoice.Date = invoice.Date.ToUniversalTime();

            await _repository.UpdateAsync(invoice);
        }

        public async Task DeleteInvoiceAsync(Guid id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}
