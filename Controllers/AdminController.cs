using Microsoft.Data.SqlClient;
using EMedicineBE.Models;
using Microsoft.AspNetCore.Mvc;

namespace EMedicineBE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        public AdminController(IConfiguration configuration)
        {
            _configuration = configuration;         
        }

        [HttpPost]
        [Route("addUpdateMedicine")]
        public Response addUpdateMedicine(Medicine medicine)
        {
            Response response = new Response();
            DAL dAL = new DAL();
            SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("EMedicineDB"));
            response = dAL.addUpdateMedicine(medicine, connection);
            return response;
        }


        [HttpGet]
        [Route("userList")]
        public Response userList()
        {
            Response response = new Response();
            DAL dAL = new DAL();
            SqlConnection sqlConnection = new SqlConnection(_configuration.GetConnectionString("EMedicineDB"));
            response = dAL.userList(sqlConnection);
            return response;
        }

    }
}
