using MediatR;
using InvoiceSystem.Core.DTOs;
using InvoiceSystem.Core.Common;
using System;
using System.Collections.Generic;

namespace InvoiceSystem.Application.Invoices.Queries
{
    public record GetInvoicesQuery(InvoiceSearchRequest SearchRequest) : IRequest<PagedResult<InvoiceDto>>;
    public record GetInvoiceByIdQuery(Guid Id) : IRequest<InvoiceDto>;
}

namespace InvoiceSystem.Application.Invoices.Commands
{
    public record CreateInvoiceCommand(CreateInvoiceDto Invoice) : IRequest<InvoiceDto>;
    public record UpdateInvoiceCommand(Guid Id, UpdateInvoiceDto Invoice) : IRequest<Unit>;
    public record DeleteInvoiceCommand(Guid Id) : IRequest<Unit>;
}
