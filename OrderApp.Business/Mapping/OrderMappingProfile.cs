using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using OrderApp.Domain.DTOs;
using OrderApp.Domain.Entities;

namespace OrderApp.Business.Mapping
{
    public class OrderMappingProfile : Profile
    {
        public OrderMappingProfile()
        {
            CreateMap<Order, OrderResponseDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));

            CreateMap<OrderItem, OrderItemResponseDto>()
                .ForMember(dest => dest.SubTotal, opt => opt.MapFrom(src => src.Quantity * src.Price));
            
        }

        
    }
}