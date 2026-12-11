using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProject.Models
{
    public class ActivityLog
    {
        // Information about the inventory update
        public DateTime Date { get; set; }
        public string Action { get; set; } = "";
        public int ItemID { get; set; }
        public string ItemName { get; set; } = "";
        public int Quantity { get; set; }
        public string Notes { get; set; } = "";

        // Displays the activity in the listbox
        public override string ToString()
        {
            return $"{Date:g} | {Action} | ID: {ItemID} | " +
                   $"{ItemName} | Qty: {Quantity} | {Notes}";
        }
    }
}