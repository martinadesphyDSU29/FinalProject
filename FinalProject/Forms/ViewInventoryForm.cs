using FinalProject.Managers;
using FinalProject.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;

namespace FinalProject.Forms
{
    public partial class ViewInventoryForm : Form
    {
        // Stores the existing inventory manager
        private InventoryManager inventoryManager;
        private void ViewInventoryForm_Load(object sender, EventArgs e)
        {

        }
       

        public ViewInventoryForm(InventoryManager manager)
        {
            inventoryManager = manager;

            InitializeComponent();

            // Allows columns to be created automatically
            dataGridViewInventory.AutoGenerateColumns = true;

            // Selects All Categories by default
            comboBoxCategory.SelectedIndex = 0;

            // Displays the inventory
            DisplayInventory();
        }

        // Displays inventory items in the table
        private void DisplayInventory()
        {
            // Gets all existing inventory items
            List<InventoryItem> items =
                inventoryManager.GetAllItems();

            // Gets the selected category
            string category =
                comboBoxCategory.SelectedItem?.ToString()
                ?? "All Categories";

            // Filters inventory by category
            if (category != "All Categories")
            {
                items = items.Where(item =>
                    item.GetItemCategory() == category).ToList();
            }

            // Displays inventory information
            dataGridViewInventory.DataSource =
                items.Select(item => new
                {
                    ItemID = item.ItemID,
                    ItemName = item.Name,
                    Category = item.GetItemCategory(),
                    Quantity = item.Quantity,
                    MinimumQuantity = item.MinimumQuantity,
                    PurchaseDate = item.PurchaseDate
                        .ToShortDateString()

                }).ToList();

            // Checks if the columns exist before renaming them
            if (dataGridViewInventory.Columns["ItemID"] != null)
            {
                dataGridViewInventory.Columns["ItemID"]!.HeaderText = "Item ID";
            }

            if (dataGridViewInventory.Columns["ItemName"] != null)
            {
                dataGridViewInventory.Columns["ItemName"]!.HeaderText = "Item Name";
            }

            if (dataGridViewInventory.Columns["MinimumQuantity"] != null)
            {
                dataGridViewInventory.Columns["MinimumQuantity"]!.HeaderText = "Minimum Quantity";
            }

            if (dataGridViewInventory.Columns["PurchaseDate"] != null)
            {
                dataGridViewInventory.Columns["PurchaseDate"]!.HeaderText = "Purchase Date";
            }
        }

        private void labelTitle_Click(
            object sender, EventArgs e)
        {

        }

        private void dataGridViewInventory_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {

        }

        private void comboBoxCategory_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            // Refreshes the table when the category changes
            DisplayInventory();
        }

        private void buttonClose_Click(
            object sender, EventArgs e)
        {
            // Closes the View Inventory form
            this.Close();
        }
    }
}