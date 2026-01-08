using Microsoft.AspNetCore.Mvc;
using MovieRental.Customer;

namespace MovieRental.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerFeatures _features;
        
        public CustomerController(ICustomerFeatures features)
        {
            _features = features;
        }

        /// <summary>
        /// Endpoint handling the creation of a new Customer
        /// </summary>
        /// <param name="customer"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> SaveAsync([FromBody] Customer.Customer customer)
        {
            return Ok(await _features.SaveAsync(customer));
        }

        /// <summary>
        /// Endpoint that provides a paginated listing of all customers
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAllAsync([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var customers = await _features.GetAllAsync(page, pageSize);
            return Ok(new
            {
                page,
                pageSize,
                total = customers.Count(),
                data = customers
            });
        }
    }
}
