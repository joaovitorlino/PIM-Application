using System.IO;
using System.Text.Json;
using MeuApp.Models;

namespace MeuApp.Services
{
    public class OrderService
    {
        private readonly string _ordersFilePath;
        private readonly InventoryService _inventoryService;

        public OrderService()
        {
            _ordersFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "orders.json");
            _inventoryService = new InventoryService();
        }

        public List<Order> GetOrders()
        {
            if (!File.Exists(_ordersFilePath))
            {
                return new List<Order>();
            }

            string json = File.ReadAllText(_ordersFilePath);

            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<Order>();
            }

            List<Order>? orders = JsonSerializer.Deserialize<List<Order>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return orders ?? new List<Order>();
        }

        public void SaveOrders(List<Order> orders)
        {
            string json = JsonSerializer.Serialize(orders, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(_ordersFilePath, json);
        }

        public bool UpdateOrderStatus(int orderId, string newStatus, out string message)
        {
            List<Order> orders = GetOrders();

            Order? order = orders.FirstOrDefault(item => item.Id == orderId);

            if (order == null)
            {
                message = "Pedido não encontrado.";
                return false;
            }

            if (newStatus == "Enviados" && order.StockDeducted == false)
            {
                foreach (OrderItem item in order.Items)
                {
                    bool removed = _inventoryService.RemoveStockByProductName(item.ProductName, item.Quantity);

                    if (!removed)
                    {
                        message = $"Não foi possível enviar. Produto '{item.ProductName}' sem estoque suficiente ou não encontrado.";
                        return false;
                    }
                }

                order.StockDeducted = true;
            }

            order.Status = newStatus;

            SaveOrders(orders);

            message = "Status atualizado com sucesso.";
            return true;
        }
    }
}