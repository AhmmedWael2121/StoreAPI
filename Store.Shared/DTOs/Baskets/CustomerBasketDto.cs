using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Shared.DTOs.Baskets
{
    public class CustomerBasketDto
    {
        public string Id { get; set; } = string.Empty;
        public IEnumerable<BasketItemDto>? Items { get; set; }
        public string? ClientSecret { get; set; }
        public string? PaymentIntentId { get; set; }
        public decimal? ShippingCost { get; set; }
        public int? DeliveryMethodId { get; set; }
    }
}
