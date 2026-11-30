using FinalProject.Managers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using FinalProject.Models;

namespace FinalProject.Forms
{
    public partial class RemoveItemForm : Form
    {
        // Accesses the inventory from the main STOCKY form
        private InventoryManager inventoryManager;
        private void LoadInventory()
        {
            // Clear the listbox to avoid duplicates
            listBoxInventory.Items.Clear();

            // Display all the items stored in the inventory
            foreach (var item in inventoryManager.GetAllItems())
            {
                listBoxInventory.Items.Add(item);
            }
        }
        public RemoveItemForm(InventoryManager inventoryManager)
        {
            InitializeComponent();
            this.inventoryManager = inventoryManager;

            // Adds the available categories
            comboBoxCategory.Items.Add("Office Supply");
            comboBoxCategory.Items.Add("Cleaning Supply");
            comboBoxCategory.Items.Add("Equipment Supply");

            // No category is selected at first
            comboBoxCategory.SelectedIndex = -1;
        }

        private void buttonRemoveItem_Click(object sender, EventArgs e)
        {
            // Gets the selected inventory item
            var item = listBoxInventory.SelectedItem as InventoryItem;

            // Checks if an item was selected
            if (item == null)
            {
                MessageBox.Show("Please select an item.");
                return;
            }

            // Gets the quantity the user wants to remove
            int removeQuantity = (int)numericUpDownQuantity.Value;

            // Checks if the quantity is valid
            if (removeQuantity <= 0 || removeQuantity > item.Quantity)
            {
                MessageBox.Show("Please enter a valid quantity.");
                return;
            }

            // Subtracts the quantity from the current inventory
            item.Quantity -= removeQuantity;

            // Displays the updated quantity
            labelQuantityValue.Text = item.Quantity.ToString();

            // Refreshes the inventory list
            DisplayInventory();

            MessageBox.Show($"{removeQuantity} item(s) successfully removed.");
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            // Close the current form
            this.Close();
        }

        private void listBoxInventory_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Gets the selected inventory item
            var item = listBoxInventory.SelectedItem as InventoryItem;

            // Checks if an item is selected
            if (item != null)
            {
                // Displays the current quantity
                labelQuantityValue.Text = item.Quantity.ToString();

                // Limits the quantity that can be removed
                numericUpDownQuantity.Minimum = 0;
                numericUpDownQuantity.Maximum = item.Quantity;

                // Sets the starting quantity
                numericUpDownQuantity.Minimum = item.Quantity > 0 ? 1 : 0;
                numericUpDownQuantity.Value = numericUpDownQuantity.Minimum;
            }
            else
            {
                labelQuantityValue.Text = "0";
            }
        }
        private void DisplayInventory()
        {
            // Clears the listbox to avoid duplicates
            listBoxInventory.Items.Clear();

            // Gets the selected category
            var category = comboBoxCategory.SelectedItem;

            // Checks if a category was selected
            if (category == null)
            {
                return;
            }

            // Uses ToString() to display the item ID and name
            listBoxInventory.DisplayMember = "";

            // Goes through all the inventory items
            foreach (var item in inventoryManager.GetAllItems())
            {
                // Checks if the item belongs to the selected category
                if (item.GetItemCategory() == category.ToString())
                {
                    listBoxInventory.Items.Add(item);
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void labelRemoveQuantity_Click(object sender, EventArgs e)
        {

        }

        private void RemoveItemForm_Load(object sender, EventArgs e)
        {

        }

        private void comboBoxCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Resets the current quantity
            labelQuantityValue.Text = "0";

            // Displays items from the selected category
            DisplayInventory();
        }
    }
}
