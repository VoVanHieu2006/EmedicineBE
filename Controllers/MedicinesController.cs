using EMedicineBE.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace EMedicineBE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicinesController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public MedicinesController(IConfiguration configuration)
        {
            _configuration = configuration;

        }

        [HttpPost]
        [Route("addToCart")]
        public Response addToCart(Cart cart)
        {
            Response response = new Response();
            DAL dAL = new DAL();
            SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("EMedicineDB"));
            response = dAL.addToCart(cart, connection);
            return response;
        }


        [HttpPost]
        [Route("placeOrder")]
        public Response placeOrder(Order order)
        {
            Response response = new Response();
            DAL dAL = new DAL();
            SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("EMedicineDB"));
            response = dAL.placeOrder(order, connection);
            return response;
        }


        [HttpPost]
        [Route("orderList")]
        public Response orderList(User user)
        {
            Response response = new Response();
            DAL dAL = new DAL();
            SqlConnection sqlConnection = new SqlConnection(_configuration.GetConnectionString("EMedicineDB"));
            response = dAL.orderList(user, sqlConnection);
            return response;
        }
    }
}
