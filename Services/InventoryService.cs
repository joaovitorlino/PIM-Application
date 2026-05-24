using System.IO;
using System.Text.Json;
using MeuApp.Models;

namespace MeuApp.Services
{
    public class InventoryService
    {
        private readonly string _inventoryFilePath;

        public InventoryService()
        {
            _inventoryFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "inventory.json");
        }

        public List<InventoryItem> GetItems()
        {
            if (!File.Exists(_inventoryFilePath))
            {
                return new List<InventoryItem>();
            }

            string json = File.ReadAllText(_inventoryFilePath);

            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<InventoryItem>();
            }

            List<InventoryItem>? items = JsonSerializer.Deserialize<List<InventoryItem>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return items ?? new List<InventoryItem>();
        }

        public void SaveItems(List<InventoryItem> items)
        {
            string json = JsonSerializer.Serialize(items, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(_inventoryFilePath, json);
        }

        public bool AddStock(int itemId)
        {
            List<InventoryItem> items = GetItems();

            InventoryItem? item = items.FirstOrDefault(product => product.Id == itemId);

            if (item == null)
            {
                return false;
            }

            item.StockQuantity++;

            SaveItems(items);

            return true;
        }

        public bool RemoveStock(int itemId)
        {
            List<InventoryItem> items = GetItems();

            InventoryItem? item = items.FirstOrDefault(product => product.Id == itemId);

            if (item == null)
            {
                return false;
            }

            if (item.StockQuantity <= 0)
            {
                return false;
            }

            item.StockQuantity--;

            SaveItems(items);

            return true;
        }

        public bool RemoveStockByProductName(string productName, int quantity)
        {
            List<InventoryItem> items = GetItems();

            InventoryItem? item = items.FirstOrDefault(product =>
                product.ProductName.Equals(productName, StringComparison.OrdinalIgnoreCase));

            if (item == null)
            {
                return false;
            }

            if (quantity <= 0)
            {
                return false;
            }

            if (item.StockQuantity < quantity)
            {
                return false;
            }

            item.StockQuantity -= quantity;

            SaveItems(items);

            return true;
        }
    }
}