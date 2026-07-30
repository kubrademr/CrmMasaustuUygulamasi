using Microsoft.AspNetCore.Mvc;
using CrmApi.DataAccess;
using CrmApi.Models;

namespace CrmApi.Controllers
{
    [ApiController]
    [Route("activities")]
    public class ActivitiesController : ControllerBase
    {
        private readonly ActivityDAL _dal = new ActivityDAL();

        // POST /activities
        [HttpPost]
        public IActionResult Create([FromBody] Activity activity)
        {
            if (string.IsNullOrWhiteSpace(activity?.ActivityType))
                return BadRequest(new { message = "Aktivite türü zorunludur." });

            try
            {
                _dal.Insert(activity);
                return StatusCode(201, activity);
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { message = "Kayıt oluşturulamadı.", detail = ex.Message });
            }
        }
    }
}