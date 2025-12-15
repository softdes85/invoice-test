using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using InvoiceSystem.Core.Entities;
using InvoiceSystem.Core.DTOs;
using InvoiceSystem.Core.Common;
using InvoiceSystem.Application.Invoices.Queries;
using InvoiceSystem.Application.Invoices.Commands;
using InvoiceSystem.Service.Interfaces;

namespace InvoiceSystem.Application.Invoices.Handlers
{
    public class GetInvoicesHandler : IRequestHandler<GetInvoicesQuery, PagedResult<InvoiceDto>>
    {
        private readonly IInvoiceService _service;
        private readonly IMapper _mapper;

        public GetInvoicesHandler(IInvoiceService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        public async Task<PagedResult<InvoiceDto>> Handle(GetInvoicesQuery request, CancellationToken cancellationToken)
        {
            var pagedInvoices = await _service.SearchInvoicesAsync(request.SearchRequest);
            var itemsDto = _mapper.Map<List<InvoiceDto>>(pagedInvoices.Items);
            return new PagedResult<InvoiceDto>(itemsDto, pagedInvoices.TotalCount, pagedInvoices.Page, pagedInvoices.PageSize);
        }
    }

    public class GetInvoiceByIdHandler : IRequestHandler<GetInvoiceByIdQuery, InvoiceDto>
    {
        private readonly IInvoiceService _service;
        private readonly IMapper _mapper;

        public GetInvoiceByIdHandler(IInvoiceService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        public async Task<InvoiceDto> Handle(GetInvoiceByIdQuery request, CancellationToken cancellationToken)
        {
            var invoice = await _service.GetInvoiceByIdAsync(request.Id);
            return _mapper.Map<InvoiceDto>(invoice);
        }
    }

    public class CreateInvoiceHandler : IRequestHandler<CreateInvoiceCommand, InvoiceDto>
    {
        private readonly IInvoiceService _service;
        private readonly IMapper _mapper;

        public CreateInvoiceHandler(IInvoiceService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        public async Task<InvoiceDto> Handle(CreateInvoiceCommand request, CancellationToken cancellationToken)
        {
            var invoice = _mapper.Map<Invoice>(request.Invoice);
            var createdInvoice = await _service.CreateInvoiceAsync(invoice);
            return _mapper.Map<InvoiceDto>(createdInvoice);
        }
    }

    public class UpdateInvoiceHandler : IRequestHandler<UpdateInvoiceCommand, Unit>
    {
        private readonly IInvoiceService _service;
        private readonly IMapper _mapper;

        public UpdateInvoiceHandler(IInvoiceService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        public async Task<Unit> Handle(UpdateInvoiceCommand request, CancellationToken cancellationToken)
        {
            var invoice = _mapper.Map<Invoice>(request.Invoice);
            invoice.Id = request.Id;
            await _service.UpdateInvoiceAsync(invoice);
            return Unit.Value;
        }
    }

    public class DeleteInvoiceHandler : IRequestHandler<DeleteInvoiceCommand, Unit>
    {
        private readonly IInvoiceService _service;

        public DeleteInvoiceHandler(IInvoiceService service)
        {
            _service = service;
        }

        public async Task<Unit> Handle(DeleteInvoiceCommand request, CancellationToken cancellationToken)
        {
            await _service.DeleteInvoiceAsync(request.Id);
            return Unit.Value;
        }
    }
}
