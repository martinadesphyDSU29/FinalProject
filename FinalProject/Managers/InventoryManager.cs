using FinalProject.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProject.Managers
{
    public class InventoryManager
    {
        // Stores inventory items
        private List<InventoryItem> inventoryItems = new List<InventoryItem>();

        // Adds an item
        public void AddItem(InventoryItem item)
        {
            inventoryItems.Add(item);
        }

        // Removes an item by ID
        public void RemoveItem(int itemID)
        {
            InventoryItem? item = inventoryItems.Find(x => x.ItemID == itemID);

            if (item != null)
            {
                inventoryItems.Remove(item);
            }
        }

        // Gets all inventory items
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
    }
}
