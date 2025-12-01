using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Domain.Exceptions.NotFound.BasketExceptions
{
    public class BasketNotFoundException (string id) :
        NotFoundException($"the basket with id {id} Not found !!")
    {
    }
}
