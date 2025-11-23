using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domain.Entities.BasketModule
{
    public class CustomerBasket
    {   
        public string Id { get; set; } = default!; // GUID - Created Form Client [FrontEnd]
        public ICollection<BasketItem> Items { get; set; } = [];
    }
}
 