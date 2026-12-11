using FinalProject.Models;
using System;
using System.IO;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Linq;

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

        // Stores all inventory activity records
        private List<ActivityLog> activityLogs = new List<ActivityLog>();

        // Location where activity records will be saved
        private readonly string activityFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "STOCKY", "Data", "activityLog.json");

        // Loads saved inventory when STOCKY starts
        public InventoryManager()
        {
            LoadInventory();
            LoadActivityLogs();
        }

        // Adds a new item
        public void AddItem(InventoryItem item)
        {
            inventoryItems.Add(item);
            SaveInventory();

            // Records the added item in the activity history
            AddActivity("Added", item, item.Quantity);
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
        // Records a purchase for an existing item
        public bool RecordPurchase(int itemID,
            int purchasedQuantity, DateTime purchaseDate)
        {
            // Finds the selected item
            InventoryItem? item = inventoryItems.Find(
                x => x.ItemID == itemID);

            // Checks if the item and quantity are valid
            if (item == null || purchasedQuantity <= 0)
            {
                return false;
            }

            // Prevents the quantity from exceeding the integer limit
            if (purchasedQuantity > int.MaxValue - item.Quantity)
            {
                return false;
            }

            // Adds the purchased quantity
            item.Quantity += purchasedQuantity;

            // Updates the purchase date
            item.PurchaseDate = purchaseDate;

            // Saves it
            SaveInventory();

            return true;
        }
        // Returns all inventory items
        public List<InventoryItem> GetAllItems()
        {
            return inventoryItems;
        }
        // Clears all items from the inventory
        public void ClearInventory()
        {
            // Records the removed items in the activity history
            foreach (InventoryItem item in inventoryItems)
            {
                AddActivity("Cleared", item, item.Quantity,
                    "Inventory cleared by user.");
            }

            // Removes all inventory items
            inventoryItems.Clear();

            // Saves the empty inventory
            SaveInventory();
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

        // Saves activity records to the JSON file
        private void SaveActivityLogs()
        {
            Directory.CreateDirectory(
                Path.GetDirectoryName(activityFilePath)!);

            string json = JsonSerializer.Serialize(activityLogs,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            File.WriteAllText(activityFilePath, json);
        }

        // Loads saved activity records
        private void LoadActivityLogs()
        {
            if (File.Exists(activityFilePath))
            {
                string json = File.ReadAllText(activityFilePath);

                activityLogs = JsonSerializer.Deserialize<List<ActivityLog>>(json)
                    ?? new List<ActivityLog>();
            }
        }

        // Records an inventory update
        public void AddActivity(string action, InventoryItem item,
            int quantity, string notes = "")
        {
            ActivityLog activity = new ActivityLog
            {
                Date = DateTime.Now,
                Action = action,
                ItemID = item.ItemID,
                ItemName = item.Name,
                Quantity = quantity,
                Notes = notes
            };

            // Displays the newest records first
            activityLogs.Insert(0, activity);

            SaveActivityLogs();
        }

        // Returns all activity records
        public List<ActivityLog> GetActivityLogs()
        {
            return activityLogs;
        }
    }
}
