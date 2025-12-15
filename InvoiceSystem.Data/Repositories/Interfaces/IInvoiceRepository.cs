using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using InvoiceSystem.Core.Entities;
using InvoiceSystem.Core.DTOs;
using InvoiceSystem.Core.Common;

namespace InvoiceSystem.Data.Repositories.Interfaces
{
    public interface IInvoiceRepository
    {
        Task<Invoice?> GetByIdAsync(Guid id);
        Task<PagedResult<Invoice>> SearchAsync(InvoiceSearchRequest request);
        Task<Invoice> AddAsync(Invoice invoice);
        Task UpdateAsync(Invoice invoice);
        Task DeleteAsync(Guid id);
        Task<bool> ExistsAsync(Guid id);
    }
}
