using AutoMapper;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities.BasketModule;
using ECommerce.Services_Abstraction;
using ECommerce.Shared.DTOs.BasketDTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Services
{
    public class BasketService : IBasketService
    {
        private readonly IBasketRepository basketRepository;
        private readonly IMapper mapper;

        public BasketService(IBasketRepository _basketRepository , IMapper _mapper)
        {
            basketRepository = _basketRepository;
            mapper = _mapper;
        }
        public async Task<BasketDTO> CreateOrUpdateBasketAsync(BasketDTO basket)
        {
            var CustomerBasket = mapper.Map<CustomerBasket>(basket);
            var CreatedOrUpdatedCustomerBasket = await basketRepository.CreateOrUpdateBasketAsync(CustomerBasket);
            return mapper.Map<CustomerBasket , BasketDTO>(CreatedOrUpdatedCustomerBasket!); 
        }

        public async Task<bool> DeleteBasketAsync(string BasketId) => await basketRepository.DeleteBasketAsync(BasketId);

        public async Task<BasketDTO> GetBasketAsync(string id)
        {
            var Basket = await basketRepository.GetBasketAsync(id);
            return mapper.Map<BasketDTO>(Basket);
        }
    }
}
