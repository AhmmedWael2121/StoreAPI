using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Domain.Exceptions.BadRequest.ProductExceptions
{
    public class BrandBadRequestException() : BadRequestException
        ( "The brand request is invalid or malformed.")
    {
    }
}
