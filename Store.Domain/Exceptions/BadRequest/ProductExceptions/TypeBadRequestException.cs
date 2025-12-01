using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Domain.Exceptions.BadRequest.ProductExceptions
{
    public class TypeBadRequestException() : BadRequestException
        ( "The type request is invalid or malformed.")
    {
    }
}
