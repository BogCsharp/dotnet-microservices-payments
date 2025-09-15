using Microsoft.AspNetCore.Mvc;
using PaymentService.Models;
using System.Runtime.CompilerServices;

namespace PaymentService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentsController : ControllerBase
    {
        private static readonly List<PaymentResponse> _payments = new();
        [HttpGet]
        public IActionResult GetAllPayments()
        {
            return Ok(_payments);
        }
        [HttpGet("{id")]
        public IActionResult GetPayments(string id) 
        {
        }
        [HttpPost]
        public IActionResult CreatePayment()
        {
            return Ok("Платеж создан");
        }
    }
}
