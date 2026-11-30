using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProject.Models
{
    public abstract class InventoryItem
    {
        // Inventory item information
        public int ItemID { get; set; }
        public string Name { get; set; }
        public int Quantity { get; set; }
        public int MinimumQuantity { get; set; }
        public DateTime PurchaseDate { get; set; }
        public override string ToString()
        {
            return $"{ItemID} - {Name}";
        }

        // Constructor
        protected InventoryItem(int itemID, string name,
            int quantity, int minimumQuantity, DateTime purchaseDate)
        {
            ItemID = itemID;
            Name = name;
            Quantity = quantity;
            MinimumQuantity = minimumQuantity;
            PurchaseDate = purchaseDate;
        }

        // Each child class will provide its own category
        public abstract string GetItemCategory();
    }
}
