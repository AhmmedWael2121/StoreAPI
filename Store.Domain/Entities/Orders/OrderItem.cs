namespace Store.Domain.Entities.Orders
{
    public class OrderItem : BaseEntity<int>
    {
        public OrderItem()
        {
        }
        public OrderItem(ProductItemOrdered? product, decimal price, int quantity)
        {
            Product = product;
            Price = price;
            Quantity = quantity;
        }
        public ProductItemOrdered? Product { get; set; } // Navigation property to ProductItemOrdered entity
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}