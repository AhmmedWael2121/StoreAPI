namespace Store.Domain.Entities.Orders
{
    public class ProductItemOrdered : BaseEntity<int>
    {
        public ProductItemOrdered()
        {
            
        }
        public ProductItemOrdered( int productItemId ,string productName ,string picUrl)
        {
            ProductItemId = productItemId ;
            ProductName = productName ;
            PictureUrl = picUrl;
            
        }
        public int ProductItemId { get; set; }
        public string? ProductName { get; set; }
        public string? PictureUrl { get; set; }
    }
}