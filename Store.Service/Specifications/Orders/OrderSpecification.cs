using Store.Domain.Entities.Orders;
using Store.Shared.DTOs.ProductDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Service.Specifications.Orders
{
    public class OrderSpecification : BaseSpecification<int,Order>
    {
        public OrderSpecification(string UserEmail ) : base(i=>i.UserEmail == UserEmail)
        {
            IncludesExp.Add(o => o.DeliveryMethod);
            IncludesExp.Add(o => o.OrderItems);
        }
        public OrderSpecification(string UserEmail,int DeliveryMethodId) : base(
            i => i.DeliveryMethodId == DeliveryMethodId && 
            i.UserEmail.Equals(UserEmail, StringComparison.OrdinalIgnoreCase))
        {
            IncludesExp.Add(o => o.DeliveryMethod);
            IncludesExp.Add(o => o.OrderItems);
        }

    }
}
