namespace Store.Domain.Entities.Orders
{
    // Table to store different delivery methods for orders
    public class DeliveryMethod : BaseEntity<int>
    {
        // this for Mapping the DeliveryMethod entity to the database table "DeliveryMethods"
        public DeliveryMethod()
        {
            
        }
        // Constructor to initialize a DeliveryMethod with essential details
        public DeliveryMethod(string shortName, string description, decimal price, string deliveryTime)
        {
            ShortName = shortName;
            Description = description;
            Price = price;
            DeliveryTime = deliveryTime;
        }

        public string ShortName { get; set; } // Short name for the delivery method (e.g., "Standard", "Express")
        public string Description { get; set; } // Description of the delivery method
        public decimal Price { get; set; } // Price associated with the delivery method
        public string DeliveryTime { get; set; } // Estimated delivery time (e.g., "3-5 business days")
    }
}