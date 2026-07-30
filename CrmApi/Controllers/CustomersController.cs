using Microsoft.AspNetCore.Mvc;
using CrmApi.DataAccess;
using CrmApi.Models;

namespace CrmApi.Controllers
{
    [ApiController]
    [Route("customers")]
    public class CustomersController : ControllerBase
    {
        private readonly CustomerDAL _dal = new CustomerDAL();

        // GET /customers
        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                var list = _dal.GetAll();
                return Ok(list);
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { message = "Veriler alınamadı.", detail = ex.Message });
            }
        }

        // POST /customers
        [HttpPost]
        public IActionResult Create([FromBody] Customer customer)
        {
            if (string.IsNullOrWhiteSpace(customer?.CompanyName))
                return BadRequest(new { message = "Firma adı zorunludur." });

            try
            {
                _dal.Insert(customer);
                return StatusCode(201, customer);
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { message = "Kayıt oluşturulamadı.", detail = ex.Message });
            }
        }
    }
}