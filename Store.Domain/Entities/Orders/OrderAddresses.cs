namespace Store.Domain.Entities.Orders
{
    public class OrderAddresses : BaseEntity<int>
    {
        public string FirstName { get; set; } 
        public string LastName { get; set; }
        public string? Street { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }


    }
}