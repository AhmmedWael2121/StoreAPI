using Store.Domain.Entities.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Store.Service.Specifications.Orders
{
    public class OrderWithPaymentIntentSpecification : BaseSpecification<int,Order>
    {
        public OrderWithPaymentIntentSpecification(string PaymentIntentId): base(o=>o.PaymentIntentId == PaymentIntentId)
        {
             
        }
    }
}
