using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProject.Models
{
    public class OfficeSupply: InventoryItem
    {
        public OfficeSupply(int itemID, string name,
            int quantity, int minimumQuantity, DateTime purchaseDate)
            : base(itemID, name, quantity, minimumQuantity, purchaseDate)
        {
        }

        // Identifies the item category
        public override string GetItemCategory()
        {
            return "Office Supply";
        }

    }
}
