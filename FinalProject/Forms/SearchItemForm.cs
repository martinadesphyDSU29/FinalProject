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
    public partial class SearchItemForm : Form
    {
        // Stores the existing inventory manager
        private InventoryManager inventoryManager;

        public SearchItemForm(InventoryManager manager)
        {
            inventoryManager = manager;
            InitializeComponent();
        }

        private void SearchItemForm_Load(object sender, EventArgs e)
        {
            // Sets the default search options
            comboBoxCategory.SelectedIndex = 0;
            comboBoxSearchBy.SelectedIndex = 0;

            // Automatically creates the table columns
            dataGridViewResults.AutoGenerateColumns = true;

            // Displays an empty table when the form opens
            DisplayResults(new List<InventoryItem>());

            labelResults.Text = "0 items found.";
        }

        private void labelCategory_Click(object sender, EventArgs e)
        {

        }

        private void comboBoxCategory_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBoxSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            // Clears the search box
            textBoxSearch.Clear();

            // Resets the category and search options
            comboBoxCategory.SelectedIndex = 0;
            comboBoxSearchBy.SelectedIndex = 0;

            // Clears the search results
            DisplayResults(new List<InventoryItem>());

            labelResults.Text = "0 items found.";

            // Returns the cursor to the search box
            textBoxSearch.Focus();
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            // Gets what the user entered
            string search = textBoxSearch.Text.Trim();

            // Clears previous search results
            DisplayResults(new List<InventoryItem>());
            labelResults.Text = "0 items found.";

            // Checks if the search box is empty
            if (string.IsNullOrWhiteSpace(search))
            {
                MessageBox.Show(
                    "Please enter an item name or ID.");
                return;
            }

            // Gets the selected category
            string category =
                comboBoxCategory.SelectedItem?.ToString()
                ?? "All Categories";

            // Gets the selected search method
            string searchBy =
                comboBoxSearchBy.SelectedItem?.ToString()
                ?? "Item Name";

            // Gets all existing inventory items
            List<InventoryItem> items =
                inventoryManager.GetAllItems();

            // Filters items by category
            if (category != "All Categories")
            {
                items = items.Where(item =>
                    item.GetItemCategory() == category).ToList();
            }

            // Searches by item ID
            if (searchBy == "Item ID")
            {
                // Checks if the item ID is valid
                if (!int.TryParse(search, out int itemID)
                    || itemID <= 0)
                {
                    MessageBox.Show(
                        "Please enter a valid item ID. Example: 101.");
                    return;
                }

                // Finds items with the matching ID
                items = items.Where(item =>
                    item.ItemID == itemID).ToList();
            }
            else
            {
                // Searches by full or partial item name
                items = items.Where(item =>
                    item.Name.Contains(search,
                    StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            // Displays the matching items
            DisplayResults(items);

            // Displays how many items were found
            labelResults.Text = $"{items.Count} item(s) found.";

            // Checks if there are no matching items
            if (items.Count == 0)
            {
                MessageBox.Show("No matching items found.");
            }
        }

        // Displays the search results in the table
        private void DisplayResults(List<InventoryItem> items)
        {
            dataGridViewResults.DataSource =
                items.Select(item => new
                {
                    ItemID = item.ItemID,
                    ItemName = item.Name,
                    Category = item.GetItemCategory(),
                    Quantity = item.Quantity,
                    MinimumQuantity = item.MinimumQuantity,
                    PurchaseDate = item.PurchaseDate.ToShortDateString()

                }).ToList();

            // Renames the column headings
            // Checks if each column exists first
            if (dataGridViewResults.Columns["ItemID"]
                is DataGridViewColumn idColumn)
            {
                idColumn.HeaderText = "Item ID";
            }

            if (dataGridViewResults.Columns["ItemName"]
                is DataGridViewColumn nameColumn)
            {
                nameColumn.HeaderText = "Item Name";
            }

            if (dataGridViewResults.Columns["MinimumQuantity"]
                is DataGridViewColumn minColumn)
            {
                minColumn.HeaderText = "Minimum Quantity";
            }

            if (dataGridViewResults.Columns["PurchaseDate"]
                is DataGridViewColumn dateColumn)
            {
                dateColumn.HeaderText = "Purchase Date";
            }
        }

        private void dataGridViewResults_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            // Closes the Search Item form
            this.Close();
        }

        private void labelResults_Click(object sender, EventArgs e)
        {

        }
    }
}