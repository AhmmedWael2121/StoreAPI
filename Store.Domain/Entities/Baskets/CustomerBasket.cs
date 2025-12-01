using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Domain.Entities.Baskets
{
    public class CustomerBasket : BaseEntity<int>
    {
        public string Id { get; set; } = string.Empty;
        public IEnumerable<BasketItem>? Items { get; set; }
        public string? ClientSecret { get; set; }
        public string? PaymentIntentId { get; set; }
        public decimal? ShippingCost { get; set; }    
        public int? DeliveryMethodId { get; set; }


    }
}
