using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Domain.Exceptions.NotFound.ProductExceptions
{
    public class ProductNotFoundException(int? id) :
        NotFoundException($"the product with id {id} Not found !!" ) 
    {
    }
}
