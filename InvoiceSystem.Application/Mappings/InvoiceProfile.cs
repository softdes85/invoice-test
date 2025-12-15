using AutoMapper;
using InvoiceSystem.Core.DTOs;
using InvoiceSystem.Core.Entities;

namespace InvoiceSystem.Application.Mappings
{
    public class InvoiceProfile : Profile
    {
        public InvoiceProfile()
        {
            CreateMap<Invoice, InvoiceDto>();
            CreateMap<InvoiceItem, InvoiceItemDto>();
            CreateMap<CreateInvoiceDto, Invoice>()
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.Items));
            CreateMap<CreateInvoiceItemDto, InvoiceItem>();
            CreateMap<UpdateInvoiceDto, Invoice>();
        }
    }
}
