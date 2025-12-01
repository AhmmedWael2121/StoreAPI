using Store.Shared.DTOs.Baskets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Service.Abstractions.Payment
{
    public interface IPaymentService
    {
       
      Task<BasketItemDto>  CreatePaymentIntentAsync(string BasketId);
    }
}
