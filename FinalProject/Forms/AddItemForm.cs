
using FinalProject.Managers;
using FinalProject.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;


namespace FinalProject.Forms
{
    public partial class AddItemForm : Form
    {
        // Accesses the inventory from the main STOCKY form
        private InventoryManager inventoryManager;

        // Stores the newly created inventory item
        public InventoryItem? NewItem { get; private set; }

        public AddItemForm(InventoryManager inventoryManager)
        {
            InitializeComponent();
            this.inventoryManager = inventoryManager;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonAddNewItem_Click(object sender, EventArgs e)
        {
            // Checks if the item ID is valid
            if (!int.TryParse(textBoxItemID.Text, out int itemID) || itemID <= 0)
            {
                MessageBox.Show("Please enter a valid item ID.\n" +
                    "Item ID must be a positive whole number.\n" +
                    "Example: 101");
                return;
            }

            // Checks if the item ID is already being used
            foreach (var item in inventoryManager.GetAllItems())
            {
                if (item.ItemID == itemID)
                {
                    MessageBox.Show("Item ID " + itemID + " is already being used.\n" +
                        "Existing Item: " + item.Name + "\n" +
                        "Please enter a different Item ID.");
                    return;
                }
            }

            // Gets the information entered by the user
            string name = textBoxItemName.Text.Trim();
            string category = comboBoxCategory.Text;
            int quantity = (int)numericQuantity.Value;
            int minimumQuantity = (int)numericMinimumQuantity.Value;
            DateTime purchaseDate = dateTimePickerPurchaseDate.Value;

            // Checks if an item name was entered
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter an item name.");
                return;
            }

            // Creates an item based on the selected category
            if (category == "Office Supply")
            {
                NewItem = new OfficeSupply(itemID, name,
                    quantity, minimumQuantity, purchaseDate);
            }
            else if (category == "Cleaning Supply")
            {
                NewItem = new CleaningSupply(itemID, name,
                    quantity, minimumQuantity, purchaseDate);
            }
            else if (category == "Equipment")
            {
                NewItem = new EquipmentSupply(itemID, name,
                    quantity, minimumQuantity, purchaseDate);
            }
            else
            {
                MessageBox.Show("Please select a category.");
                return;
            }

            // Sends the result back to the main form
            DialogResult = DialogResult.OK;
            Close();
        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void textBoxItemName_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBoxCategory_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void numericQuantity_ValueChanged(object sender, EventArgs e)
        {

        }

        private void numericMinimumQuantity_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePickerPurchaseDate_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
