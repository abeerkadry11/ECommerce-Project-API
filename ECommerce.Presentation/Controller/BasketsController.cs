using ECommerce.Services_Abstraction;
using ECommerce.Shared.DTOs.BasketDTOS;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Presentation.Controller
{
    [ApiController]
    [Route("api/[Controller]")]
    public class BasketsController : ControllerBase
    {
        private readonly IBasketService basketService;

        public BasketsController(IBasketService _basketService)
        {
            basketService = _basketService;
        }
        //GET : BaseUrl/api/Baskets?id={id}
        [HttpGet]
        public async Task<ActionResult<BasketDTO>> GetBasket(string id)
        {
            var Basket = await basketService.GetBasketAsync(id);
            return Ok(Basket);
        }

        // POST : BaseUrl / api / Baskets
        [HttpPost]
        public async Task<ActionResult<BasketDTO>> CreateorUpdateBasket(BasketDTO basket)
        {
            var CreatedBasket = await basketService.CreateOrUpdateBasketAsync(basket);
            return Ok(CreatedBasket);
        }

        // DELETE : BaseUrl/api/Baskets/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteBasket(string id)
        {
           var result = await basketService.DeleteBasketAsync(id);
            return Ok(result);
        }
    }
}
