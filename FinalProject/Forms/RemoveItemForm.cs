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

        public RemoveItemForm(InventoryManager inventoryManager)
        {
            this.inventoryManager = inventoryManager;
            InitializeComponent();

            // Adds the available categories
            comboBoxCategory.Items.Add("Office Supply");
            comboBoxCategory.Items.Add("Cleaning Supply");
            comboBoxCategory.Items.Add("Equipment");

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

            // Gets the additional notes
            string notes = textBoxNotes.Text.Trim();

            // Stores the original quantity
            int previousQuantity = item.Quantity;

            // Subtracts the quantity from the current inventory
            item.Quantity -= removeQuantity;

            // Displays the removal details
            string message = $"Item ID: {item.ItemID}\n" +
                             $"Item Name: {item.Name}\n" +
                             $"Category: {item.GetItemCategory()}\n" +
                             $"Previous Quantity: {previousQuantity}\n" +
                             $"Removed Quantity: {removeQuantity}\n" +
                             $"Remaining Quantity: {item.Quantity}\n" +
                             $"Date: {DateTime.Now}\n";

            // Includes notes if the user entered any
            if (!string.IsNullOrWhiteSpace(notes))
            {
                message += $"Additional Notes: {notes}";
            }
            else
            {
                message += "Additional Notes: None";
            }

            // Saves the updated inventory
            inventoryManager.SaveInventory();

            // Records the removal in the activity history
            inventoryManager.AddActivity("Removed", item, removeQuantity, notes);

            // Displays the removal summary
            MessageBox.Show(message, "Item Successfully Removed");

            // Resets the form
            ResetForm();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            // Closes the current form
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

                // Resets the quantity input
                numericUpDownQuantity.Minimum = 0;
                numericUpDownQuantity.Value = 0;
                numericUpDownQuantity.Maximum = 0;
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

            // Displays the item ID and name using ToString()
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
        // Resets the form after removing an item
        private void ResetForm()
        {
            // Clears the selected category
            comboBoxCategory.SelectedIndex = -1;

            // Clears the inventory list
            listBoxInventory.Items.Clear();

            // Resets the current quantity
            labelQuantityValue.Text = "0";

            // Resets the quantity input
            numericUpDownQuantity.Minimum = 0;
            numericUpDownQuantity.Value = 0;
            numericUpDownQuantity.Maximum = 0;

            // Clears additional notes
            textBoxNotes.Clear();
        }

        private void comboBoxCategory_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            // Resets the current quantity
            labelQuantityValue.Text = "0";

            // Displays items from the selected category
            DisplayInventory();
        }

        private void comboBoxCategory_SelectedIndexChanged_2(object sender, EventArgs e)
        {
            // Clears the listbox before displaying items
            listBoxInventory.Items.Clear();

            // Gets the selected category
            string selectedCategory = comboBoxCategory.Text;

            // Displays items under the selected category
            foreach (var item in inventoryManager.GetAllItems())
            {
                if (item.GetItemCategory() == selectedCategory)
                {
                    listBoxInventory.Items.Add(item);
                }
            }
        }
    }
}