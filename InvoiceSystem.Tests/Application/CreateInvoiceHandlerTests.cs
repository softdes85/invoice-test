using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using InvoiceSystem.Application.Invoices.Commands;
using InvoiceSystem.Application.Invoices.Handlers;
using InvoiceSystem.Application.Mappings;
using InvoiceSystem.Core.DTOs;
using InvoiceSystem.Core.Entities;
using InvoiceSystem.Service.Interfaces;
using Moq;
using Xunit;

namespace InvoiceSystem.Tests.Application
{
    public class CreateInvoiceHandlerTests
    {
        private readonly Mock<IInvoiceService> _mockService;
        private readonly Mock<IMapper> _mockMapper;
        private readonly CreateInvoiceHandler _handler;

        public CreateInvoiceHandlerTests()
        {
            _mockService = new Mock<IInvoiceService>();
            _mockMapper = new Mock<IMapper>();
            _handler = new CreateInvoiceHandler(_mockService.Object, _mockMapper.Object);
        }

        [Fact]
        public async Task Handle_ShouldCreateInvoice_WhenValidRequest()
        {
            // Arrange
            var command = new CreateInvoiceCommand(new CreateInvoiceDto
            {
                InvoiceNumber = "INV-001",
                CustomerName = "Test Customer",
                Date = DateTime.Now,
                Items = new List<CreateInvoiceItemDto>
                {
                    new CreateInvoiceItemDto { Description = "Item 1", Quantity = 1, UnitPrice = 100 }
                }
            });

            _mockMapper.Setup(m => m.Map<Invoice>(It.IsAny<CreateInvoiceDto>()))
                .Returns(new Invoice 
                { 
                    InvoiceNumber = "INV-001", 
                    Items = new List<InvoiceItem> 
                    { 
                        new InvoiceItem { Quantity = 1, UnitPrice = 100 } 
                    } 
                });

            _mockMapper.Setup(m => m.Map<InvoiceDto>(It.IsAny<Invoice>()))
                .Returns(new InvoiceDto 
                { 
                    InvoiceNumber = "INV-001", 
                    TotalAmount = 100 
                });

            _mockService.Setup(s => s.CreateInvoiceAsync(It.IsAny<Invoice>()))
                .ReturnsAsync((Invoice i) => i);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("INV-001", result.InvoiceNumber);
            Assert.Equal(100, result.TotalAmount);
            _mockService.Verify(s => s.CreateInvoiceAsync(It.IsAny<Invoice>()), Times.Once);
            _mockMapper.Verify(m => m.Map<Invoice>(It.IsAny<CreateInvoiceDto>()), Times.Once);
        }
    }
}
