using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Shared.DTOs.Orders
{
    public class OrderResponse
    {
        public int Id { get; set; }
        public string UserEmail { get; set; }
        public OrderAddressDto? ShipToAddress { get; set; } // Navigation property to OrderAddresses entity (Part of Order Data s)
        public string DeliveryMethod { get; set; } // Name of the delivery method  
        public decimal Subtotal { get; set; } // Total before tax and shipping (calculated from OrderItems) price * quantity
        public ICollection<OrderItemDto>? OrderItems { get; set; } // List of order items
        public decimal Total { get; set; } // Total including shipping

    }
}
