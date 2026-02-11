namespace EMedicineBE.Models
{
    public class Response
    {
        public int StatusCode { get; set; }

        public string Message { get; set; }


        public List<User> listUser { get; set; }

        public User user { get; set; }


        public List<Medicine> listMedicine { get; set; }

        public Medicine medicine { get; set; }

        public List<Cart> listCart { get; set; }

        public List<Order> listOrder { get; set; }

        public Order order { get; set; }
        public List<OrderItem> listOrderItem { get; set; }

        public OrderItem orderItem { get; set; }

    }
}
