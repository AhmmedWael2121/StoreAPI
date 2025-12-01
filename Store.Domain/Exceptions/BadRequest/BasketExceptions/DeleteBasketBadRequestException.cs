using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Domain.Exceptions.BadRequest.BasketExceptions
{
    public class DeleteBasketBadRequestException() : BadRequestException
        ( "Deleting the basket failed due to a bad request.")
    {
    }
}
