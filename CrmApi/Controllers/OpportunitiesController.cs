using Microsoft.AspNetCore.Mvc;
using CrmApi.DataAccess;

namespace CrmApi.Controllers
{
    [ApiController]
    [Route("opportunities")]
    public class OpportunitiesController : ControllerBase
    {
        private readonly OpportunityDAL _dal = new OpportunityDAL();

        // GET /opportunities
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
    }
}