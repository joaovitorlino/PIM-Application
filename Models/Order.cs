namespace MeuApp.Models
{
    public class Order
    {
        public int Id { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public string CustomerPhone { get; set; } = string.Empty;

        public string ShippingAddress { get; set; } = string.Empty;

        public string OrderDate { get; set; } = string.Empty;

        public string Deadline { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public bool StockDeducted { get; set; }

        public List<OrderItem> Items { get; set; } = new List<OrderItem>();

        public decimal TotalPrice
        {
            get
            {
                return Items.Sum(item => item.TotalPrice);
            }
        }
    }
}