using System.Collections.Concurrent;
using Microsoft.AspNetCore.Mvc;
using IdempotencyDemo.Models;
namespace IdempotencyDemo.Controllers
{
    [ApiController]
    [Route("api/controller")]
    public class PaymentController : ControllerBase
    {
        private static int _paymentCounter = 0;
        private static readonly ConcurrentDictionary<string, object> _idempotencyStore = new ConcurrentDictionary<string, object>();

        [HttpPost]
        public IActionResult MakePayment([FromBody] PaymentRequest request, [FromHeader(Name = "Idempotency-Key")] string idemPotencyKey)
        {
            if (request == null)
            {
                return BadRequest("Please enter something");
            }
            if (string.IsNullOrWhiteSpace(idemPotencyKey))
            {
                return BadRequest("Key cannot be empty.");
            }
            idemPotencyKey = idemPotencyKey.Trim();
            var composite = $"{request.UserId}:{idemPotencyKey}";

            var response = _idempotencyStore.GetOrAdd(composite, key =>
            {
                var id = Interlocked.Increment(ref _paymentCounter);

                return new
                {
                    UserId = request.UserId,
                    PaymentId = _paymentCounter,
                    UserName = request.UserName,
                    Amount = request.Amount,
                    Message = "Success"
                };
            });
            return Ok(response);

            //lock (_lock)
            //{
            //    if (_idempotencyStore.ContainsKey(composite))
            //    {
            //        return Ok(_idempotencyStore[composite]);
            //    }
            //    _paymentCounter++;
            //    var response = new
            //    {
            //        UserId = request.UserId,
            //        PaymentId = _paymentCounter,
            //        UserName = request.UserName,
            //        Amount = request.Amount,
            //        Message = "Success"
            //    };
            //    _idempotencyStore[composite] = response;
            //    return Ok(response);

            //}
        }
    }
}