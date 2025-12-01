namespace Store.Domain.Entities.Orders
{
    public enum OrderStatus
    {
        pending = 0,
        PaymentSuccess = 1,
        PaymentFailed = 2
    }
}