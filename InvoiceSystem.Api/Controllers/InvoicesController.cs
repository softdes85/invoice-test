using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MediatR;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using InvoiceSystem.Application.Invoices.Queries;
using InvoiceSystem.Application.Invoices.Commands;
using InvoiceSystem.Core.DTOs;
using InvoiceSystem.Core.Common;

namespace InvoiceSystem.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class InvoicesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public InvoicesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<InvoiceDto>>> GetInvoices([FromQuery] InvoiceSearchRequest request)
        {
            var result = await _mediator.Send(new GetInvoicesQuery(request));
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<InvoiceDto>> GetInvoice(Guid id)
        {
            var result = await _mediator.Send(new GetInvoiceByIdQuery(id));
            if (result == null)
            {
                return NotFound();
            }
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<InvoiceDto>> CreateInvoice(CreateInvoiceDto invoice)
        {
            var result = await _mediator.Send(new CreateInvoiceCommand(invoice));
            return CreatedAtAction(nameof(GetInvoice), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateInvoice(Guid id, UpdateInvoiceDto invoice)
        {
            if (id != invoice.Id)
            {
                return BadRequest();
            }

            await _mediator.Send(new UpdateInvoiceCommand(id, invoice));
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInvoice(Guid id)
        {
            await _mediator.Send(new DeleteInvoiceCommand(id));
            return NoContent();
        }
    }
}
