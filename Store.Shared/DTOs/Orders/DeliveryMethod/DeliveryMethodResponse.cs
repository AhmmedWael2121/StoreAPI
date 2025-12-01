using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Shared.DTOs.Orders.DeliveryMethod
{
    public class DeliveryMethodResponse
    {
        public int Id { get; set; }
        public string ShortName { get; set; } // Short name for the delivery method (e.g., "Standard", "Express")
        public string Description { get; set; } // Description of the delivery method
        public decimal Price { get; set; } // Price associated with the delivery method
        public string DeliveryTime { get; set; } // Estimated delivery time (e.g., "3-5 business days")
    }
}
