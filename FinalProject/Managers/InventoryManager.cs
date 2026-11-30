using FinalProject.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace FinalProject.Managers
{
    public class InventoryManager
    {
        // Stores all inventory items
        private List<InventoryItem> inventoryItems = new List<InventoryItem>();

        // Location where inventory data will be saved
        private readonly string filePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "STOCKY", "Data", "inventory.json");

        // Loads saved inventory when STOCKY starts
        public InventoryManager()
        {
            LoadInventory();
        }

        // Adds a new item
        public void AddItem(InventoryItem item)
        {
            inventoryItems.Add(item);
            SaveInventory();
        }

        // Removes an item using its ID
        public void RemoveItem(int itemID)
        {
            InventoryItem? item = inventoryItems.Find(
                x => x.ItemID == itemID);

            if (item != null)
            {
                inventoryItems.Remove(item);
                SaveInventory();
            }
        }

        // Returns all inventory items
        public List<InventoryItem> GetAllItems()
        {
            return inventoryItems;
        }

        // Searches for an item by name
        public InventoryItem? SearchItem(string name)
        {
            return inventoryItems.Find(x =>
                x.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        // Finds items that need restocking
        public List<InventoryItem> GetLowStockItems()
        {
            return inventoryItems.FindAll(x =>
                x.Quantity <= x.MinimumQuantity);
        }

        // Saves inventory to the JSON file
        public void SaveInventory()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

            var records = new List<object>();

            foreach (InventoryItem item in inventoryItems)
            {
                records.Add(new
                {
                    item.ItemID,
                    item.Name,
                    Category = item.GetItemCategory(),
                    item.Quantity,
                    item.MinimumQuantity,
                    item.PurchaseDate
                });
            }

            string json = JsonSerializer.Serialize(records,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            File.WriteAllText(filePath, json);
        }

        // Loads inventory from the JSON file
        public void LoadInventory()
        {
            if (!File.Exists(filePath))
            {
                SaveInventory();
                return;
            }

            string json = File.ReadAllText(filePath);

            using JsonDocument document = JsonDocument.Parse(json);

            inventoryItems.Clear();

            foreach (JsonElement record in document.RootElement.EnumerateArray())
            {
                int itemID = record.GetProperty("ItemID").GetInt32();
                string name = record.GetProperty("Name").GetString() ?? "";
                string category = record.GetProperty("Category").GetString() ?? "";
                int quantity = record.GetProperty("Quantity").GetInt32();
                int minimumQuantity = record.GetProperty("MinimumQuantity").GetInt32();
                DateTime purchaseDate = record.GetProperty("PurchaseDate").GetDateTime();

                if (category == "Office Supply")
                {
                    inventoryItems.Add(new OfficeSupply(itemID, name,
                        quantity, minimumQuantity, purchaseDate));
                }
                else if (category == "Cleaning Supply")
                {
                    inventoryItems.Add(new CleaningSupply(itemID, name,
                        quantity, minimumQuantity, purchaseDate));
                }
                else if (category == "Equipment")
                {
                    inventoryItems.Add(new EquipmentSupply(itemID, name,
                        quantity, minimumQuantity, purchaseDate));
                }
            }
        }
    }
}
