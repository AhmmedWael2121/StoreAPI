
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Domain.Exceptions.BadRequest
{
    public class RegistrationBadRequestException(List<string> errors ) : Exception($"Registration failed due to the following errors: \n{string.Join(", \n", errors)}")
    {
    }
}
