// Data Access Layer
using System.Data;
using Microsoft.Data.SqlClient;

namespace EMedicineBE.Models
{
    public class DAL
    {
        public Response register(User users, SqlConnection connection)
        {
            Response response = new Response();
            SqlCommand cmd = new SqlCommand("sp_register_users", connection);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@FirstName", users.FirstName);
            cmd.Parameters.AddWithValue("@LastName", users.LastName);
            cmd.Parameters.AddWithValue("@Email", users.Email);
            cmd.Parameters.AddWithValue("@Password", users.Password);
            cmd.Parameters.AddWithValue("@Fund", 0);
            cmd.Parameters.AddWithValue("@Type", "Users");
            cmd.Parameters.AddWithValue("@Status", "Pending");
            connection.Open();
            int i = cmd.ExecuteNonQuery();
            connection.Close();
            if (i > 0)
            {
                response.StatusCode = 200;
                response.Message = "Registration successful.";
            }
            else
            {
                response.StatusCode = 100;// 500;
                response.Message = "Registration failed.";
            }

            return response;
        }


        public Response Login(User users, SqlConnection connection)
        {
            SqlDataAdapter da = new SqlDataAdapter("sp_login_users", connection);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;
            da.SelectCommand.Parameters.AddWithValue("@Email", users.Email);
            da.SelectCommand.Parameters.AddWithValue("@Password", users.Password);
            DataTable dataTable = new DataTable();
            da.Fill(dataTable);
            Response response = new Response();
            User user = new User();
            if (dataTable.Rows.Count > 0)
            {
                user.Id = Convert.ToInt32(dataTable.Rows[0]["Id"]);
                user.FirstName = dataTable.Rows[0]["FirstName"].ToString();
                user.LastName = dataTable.Rows[0]["LastName"].ToString();
                user.Email = dataTable.Rows[0]["Email"].ToString();
                user.Type = dataTable.Rows[0]["Type"].ToString();
                response.StatusCode = 200;
                response.Message = "User is valid.";
                response.user = user;
            }
            else
            {
                response.StatusCode = 100;
                response.Message = "User is invalid.";
                response.user = null;
            }
            return response;
        }


        public Response viewUser(User users, SqlConnection sqlConnection)
        {
            SqlDataAdapter da = new SqlDataAdapter("sp_view_user", sqlConnection);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;
            da.SelectCommand.Parameters.AddWithValue("@Id", users.Id);
            DataTable dataTable = new DataTable();
            da.Fill(dataTable);
            Response response = new Response();
            User user = new User();
            if (dataTable.Rows.Count > 0)
            {
                user.Id = Convert.ToInt32(dataTable.Rows[0]["Id"]);
                user.FirstName = dataTable.Rows[0]["FirstName"].ToString();
                user.LastName = dataTable.Rows[0]["LastName"].ToString();
                user.Email = dataTable.Rows[0]["Email"].ToString();
                user.Type = dataTable.Rows[0]["Type"].ToString();
                user.Fund = Convert.ToDecimal(dataTable.Rows[0]["Fund"]);
                user.CreatedOn = Convert.ToDateTime(dataTable.Rows[0]["CreatedOn"]);
                user.Password = dataTable.Rows[0]["Password"].ToString();
                response.StatusCode = 200;
                response.Message = "User exists.";
                response.user = user;
            }
            else
            {
                response.StatusCode = 100;
                response.Message = "User does not exists.";
                response.user = null;
            }
            return response;
        }


        public Response updateProfile(User users, SqlConnection connection)
        {
            Response response = new Response();
            SqlCommand cmd = new SqlCommand("sp_update_profile", connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id", users.Id);
            cmd.Parameters.AddWithValue("@FirstName", users.FirstName);
            cmd.Parameters.AddWithValue("@LastName", users.LastName);
            cmd.Parameters.AddWithValue("@Email", users.Email);
            connection.Open();
            int i = cmd.ExecuteNonQuery();
            connection.Close();
            if (i > 0)
            {
                response.StatusCode = 200;
                response.Message = "Profile updated successfully.";
            }
            else
            {
                response.StatusCode = 100;// 500;
                response.Message = "Profile update failed.";
            }
            return response;
        }

        public Response addToCart(Cart carts, SqlConnection connection)
        {
            Response response = new Response();
            SqlCommand cmd = new SqlCommand("sp_add_to_cart", connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserId", carts);
            cmd.Parameters.AddWithValue("@MedicineId", carts.Id);
            cmd.Parameters.AddWithValue("@UnitPrice", carts.UnitPrice);
            cmd.Parameters.AddWithValue("@Discount", carts.Discount);
            cmd.Parameters.AddWithValue("@Quantity", carts.Quantity);
            cmd.Parameters.AddWithValue("@TotalPrice", carts.TotalPrice);
            connection.Open();
            int i = cmd.ExecuteNonQuery();
            connection.Close();

            if (i > 0)
            {
                response.StatusCode = 200;
                response.Message = "Medicine added to cart successfully.";

            }
            else
            {
                response.StatusCode = 100;// 500;
                response.Message = "Failed to add medicine to cart.";
            }
            return response;
        }


        public Response placeOrder(Order orders, SqlConnection connection)
        {
            Response response = new Response();
            SqlCommand cmd = new SqlCommand("sp_place_order", connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("Id", orders.Id);


            connection.Open();
            int i = cmd.ExecuteNonQuery();
            connection.Close();
            if (i > 0)
            {
                response.StatusCode = 200;
                response.Message = "Order placed successfully.";
            }
            else
            {
                response.StatusCode = 100;// 500;
                response.Message = "Failed to place order.";
            }
            return response;
        }


        public Response orderList(User users, SqlConnection sqlConnection)
        {
            SqlDataAdapter da = new SqlDataAdapter("sp_user_order_list", sqlConnection);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;
            da.SelectCommand.Parameters.AddWithValue("Type", users.Type);
            da.SelectCommand.Parameters.AddWithValue("@Id", users.Id);


            DataTable dataTable = new DataTable();
            da.Fill(dataTable);
            Response response = new Response();
            List<Order> listOrders = new List<Order>();
            if (dataTable.Rows.Count > 0)
            {
                foreach (DataRow row in dataTable.Rows)
                {
                    Order order = new Order();
                    order.Id = Convert.ToInt32(row["Id"]);
                    order.OrderNo = row["OrderNo"].ToString();
                    order.OrderTotal = Convert.ToDecimal(row["OrderTotal"]);
                    order.OrderStatus = row["OrderStatus"].ToString();
                    listOrders.Add(order);
                }
                if (listOrders.Count > 0)
                {
                    response.StatusCode = 200;
                    response.Message = "Orders retrieved successfully.";
                    response.listOrder = listOrders;
                }
                else
                {
                    response.StatusCode = 100;
                    response.Message = "No orders found for the user.";
                    response.listOrder = null;
                }
            }
            else
            {
                response.StatusCode = 100;
                response.Message = "No orders found for the user.";
                response.listOrder = null;
            }
            return response;
        }


        public Response addUpdateMedicine(Medicine medicine, SqlConnection connection)
        {
            Response response = new Response();
            SqlCommand cmd = new SqlCommand("sp_add_update_medicine", connection);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Name", medicine.Name);
            cmd.Parameters.AddWithValue("@Manufacturer", medicine.Manufacturer);
            cmd.Parameters.AddWithValue("@UnitPrice", medicine.UnitPrice);
            cmd.Parameters.AddWithValue("@Discount", medicine.Discount);
            cmd.Parameters.AddWithValue("@Quantity", medicine.Quantity);
            cmd.Parameters.AddWithValue("@ExpDate", medicine.ExpDate);
            cmd.Parameters.AddWithValue("@ImageUrl", medicine.ImageUrl);
            cmd.Parameters.AddWithValue("@Status", medicine.Status);
            cmd.Parameters.AddWithValue("@Type", medicine.Type);


            connection.Open();
            int i = cmd.ExecuteNonQuery();
            connection.Close();
            if (i > 0)
            {
                response.StatusCode = 200;
                response.Message = "Medicine inserted successfully.";
            }
            else
            {
                response.StatusCode = 100; // 500;
                response.Message = "Failed to inserted medicine.";
            }
            return response;
        }


        public Response userList(SqlConnection connection)
        {
            SqlDataAdapter da = new SqlDataAdapter("sp_user_list", connection);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;
            DataTable dataTable = new DataTable();
            da.Fill(dataTable);
            Response response = new Response();
            List<User> listUsers = new List<User>();
            if (dataTable.Rows.Count > 0)
            {
                foreach (DataRow row in dataTable.Rows)
                {
                    User user = new User();
                    user.FirstName = row["FirstName"].ToString();
                    user.LastName = row["LastName"].ToString();
                    user.Password = row["Password"].ToString();
                    user.Email = row["Email"].ToString();
                    user.Fund = Convert.ToDecimal(row["Fund"]);
                    user.Status = Convert.ToInt32(row["Status"]);
                    user.CreatedOn = Convert.ToDateTime(row["CreatedOn"]);
                    listUsers.Add(user);    
                }
                if (listUsers.Count > 0)
                {
                    response.StatusCode = 200;
                    response.Message = "Users retrieved successfully.";
                    response.listUser = listUsers;
                }
                else
                {
                    response.StatusCode = 100;
                    response.Message = "User details are not available.";
                    response.listUser = null;
                }
            }
            else
            {
                response.StatusCode = 100;
                response.Message = "User details are not available.";
                response.listUser = null;
            }
            return response;
        }

    }
}
