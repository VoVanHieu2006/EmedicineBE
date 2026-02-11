using EMedicineBE.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
namespace EMedicineBE.Controllers
{

    [ApiController] // Nếu không hợp lệ sẽ tự động báo lỗi
    [Route("api/[controller]")] // Định tuyến cho controller: api/users

    public class UsersController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public UsersController(IConfiguration configuration)
        {
            _configuration = configuration;

        }

        [HttpPost]
        [Route("register")]
        public Response register(User user)
        {
            Response response = new Response();
            DAL dAL = new DAL();
            SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("EMedicineDB"));
            response = dAL.register(user, connection);  
            return response;    
        }


        [HttpPost]
        [Route("login")]
        public Response Login(User user)
        {
            Response response = new Response();
            DAL dAL = new DAL();
            SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("EMedicineDB"));
            response = dAL.Login(user, connection);
            return response;
        }

        [HttpPost]
        [Route("viewUser")]
        public Response viewUser(User user)
        {
            Response response = new Response();
            DAL dAL = new DAL();
            SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("EMedicineDB"));
            response = dAL.viewUser(user, connection);
            return response;
        }

        [HttpPost]
        [Route("updateProfile")]
        public Response updateProfile(User user)
        {
            Response response = new Response();
            DAL dAL = new DAL();
            SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("EMedicineDB"));
            response = dAL.updateProfile(user, connection);
            return response;
        }

    }
}
