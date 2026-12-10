using FinalProject.Managers;
using FinalProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace FinalProject.Forms
{
    public partial class CheckRestockForm : Form
    {
        // Stores the inventory manager
        private InventoryManager inventoryManager;
        private bool isReady = false;

        public CheckRestockForm(InventoryManager manager)
        {
            inventoryManager = manager;
            InitializeComponent();

            isReady = true;

            // Displays all categories by default
            comboBoxCategory.SelectedIndex = 0;

            DisplayRestockItems();
        }

        // Displays items that need restocking
        private void DisplayRestockItems()
        {
            // Gets all low stock items
            var items = inventoryManager.GetLowStockItems();

            // Gets the selected category
            string category =
                comboBoxCategory.SelectedItem?.ToString()
                ?? "All Categories";

            // Filters items by category
            if (category != "All Categories")
            {
                items = items.Where(
                    item => item.GetItemCategory() == category
                ).ToList();
            }

            // Displays the inventory information
            dataGridViewRestock.DataSource = items.Select(item => new
            {
                ID = item.ItemID,
                ItemName = item.Name,
                Category = item.GetItemCategory(),
                CurrentQuantity = item.Quantity,
                MinimumQuantity = item.MinimumQuantity,

                NeededQuantity = Math.Max(
                    0, item.MinimumQuantity - item.Quantity),

                Status = item.Quantity == 0
                    ? "Out of Stock"
                    : item.Quantity < item.MinimumQuantity
                    ? "Low Stock"
                    : "At Minimum"

            }).ToList();

            // Displays the total number of items
            labelTotalItemsValue.Text = items.Count.ToString();

            // Changes the column headings
            dataGridViewRestock.Columns["ItemName"].HeaderText =
                "Item Name";

            dataGridViewRestock.Columns["CurrentQuantity"].HeaderText =
                "Current Quantity";

            dataGridViewRestock.Columns["MinimumQuantity"].HeaderText =
                "Minimum Quantity";

            dataGridViewRestock.Columns["NeededQuantity"].HeaderText =
                "Needed Quantity";

            // Highlights items based on their stock status
            foreach (DataGridViewRow row in dataGridViewRestock.Rows)
            {
                string status =
                    row.Cells["Status"].Value?.ToString() ?? "";

                if (status == "Out of Stock")
                {
                    row.DefaultCellStyle.BackColor =
                        System.Drawing.Color.MistyRose;
                }
                else if (status == "Low Stock")
                {
                    row.DefaultCellStyle.BackColor =
                        System.Drawing.Color.LightYellow;
                }
                else
                {
                    row.DefaultCellStyle.BackColor =
                        System.Drawing.Color.White;
                }
            }
        }

        private void comboBoxCategory_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (isReady)
            {
                DisplayRestockItems();
            }
        }

        private void dataGridViewRestock_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {

        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}