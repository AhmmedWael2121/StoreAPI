using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Domain.Exceptions.BadRequest.BasketExceptions
{
    public class UpdateOrCreateBasketBadRequestException(string id) :
        BadRequestException($"the basket with id {id} could not be created or updated !!")
    {
    }
}
