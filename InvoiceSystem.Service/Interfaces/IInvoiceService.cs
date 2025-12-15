using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using InvoiceSystem.Core.Entities;
using InvoiceSystem.Core.DTOs;
using InvoiceSystem.Core.Common;

namespace InvoiceSystem.Service.Interfaces
{
    public interface IInvoiceService
    {
        Task<Invoice?> GetInvoiceByIdAsync(Guid id);
        Task<PagedResult<Invoice>> SearchInvoicesAsync(InvoiceSearchRequest request);
        Task<Invoice> CreateInvoiceAsync(Invoice invoice);
        Task UpdateInvoiceAsync(Invoice invoice);
        Task DeleteInvoiceAsync(Guid id);
    }
}
