using Microsoft.AspNetCore.Mvc;
using Store.Domain.Exceptions.NotFound.BasketExceptions;
using Store.Service.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Presentation.Controllers
{
    [ApiController]
    [Route("api/[Actions]")]
     class PaymentsController(IServiceManager _serviceManager) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> CeratePaymentIntent(string BasketId)
        {

            var payment = await _serviceManager.PaymentService.CreatePaymentIntentAsync(BasketId);

            return Ok(payment);

        }
    }
}
