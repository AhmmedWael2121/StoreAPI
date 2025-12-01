using Store.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Domain.Entities.Orders
{
    public class Order : BaseEntity<int>
    {
        // this for Mapping the Order entity to the database table "Orders"
        public Order()
        {
            
        }
        // Constructor to initialize an Order with essential details
        public Order(string userEmail, OrderAddresses? shipToAddress, DeliveryMethod? deliveryMethod, decimal subtotal, ICollection<OrderItem>? orderItems, string? paymentIntentId)
        {
            UserEmail = userEmail;
            ShipToAddress = shipToAddress;
            DeliveryMethod = deliveryMethod;
            Subtotal = subtotal;
            OrderItems = orderItems;
            PaymentIntentId = paymentIntentId;
        }

        public string UserEmail { get; set; }
        public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.UtcNow;
        public OrderAddresses? ShipToAddress { get; set; } // Navigation property to OrderAddresses entity (Part of Order Data s) 
        public DeliveryMethod? DeliveryMethod { get; set; } // Navigation property to DeliveryMethod entity
        public int DeliveryMethodId { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.pending;
        public decimal Subtotal { get; set; } // Total before tax and shipping (calculated from OrderItems) price * quantity
        public ICollection<OrderItem>? OrderItems { get; set; }
        // Computed property to get the total order cost including shipping
        // Using null-coalescing operator to handle cases where DeliveryMethod might be null
        public decimal GetTotal () => Subtotal + (DeliveryMethod?.Price ?? 0); // Total including shipping 

        public string? PaymentIntentId { get; set; } 
    }
}
