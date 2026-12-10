using FinalProject.Managers;
using FinalProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace FinalProject.Forms
{
    public partial class RecordPurchaseForm : Form
    {
        // Stores the inventory manager
        private InventoryManager inventoryManager;
        private bool isReady = false;

        public RecordPurchaseForm(InventoryManager manager)
        {
            inventoryManager = manager;
            InitializeComponent();

            // Sets the default purchase date
            dateTimePickerPurchaseDate.Value = DateTime.Today;
            dateTimePickerPurchaseDate.MaxDate = DateTime.Today;

            // Sets the default purchased quantity
            numericPurchasedQuantity.Value = 1;

            isReady = true;

            // Sets blank slate for user
            comboBoxCategory.SelectedIndex = -1;
            comboBoxItem.SelectedIndex = -1;

            UpdateQuantity();
        }

        // Displays items based on the selected category
        private void DisplayItems()
        {
            string category =
                comboBoxCategory.SelectedItem?.ToString() ?? "";

            comboBoxItem.Items.Clear();

            var items = inventoryManager.GetAllItems()
                .Where(item => item.GetItemCategory() == category);

            // Adds matching items to the dropdown
            foreach (InventoryItem item in items)
            {
                comboBoxItem.Items.Add(item);
            }

            // Selects the first available item
            if (comboBoxItem.Items.Count > 0)
            {
                comboBoxItem.SelectedIndex = 0;
            }

            UpdateQuantity();
        }

        // Displays the current and updated quantities
        private void UpdateQuantity()
        {
            if (comboBoxItem.SelectedItem is InventoryItem item)
            {
                labelCurrentQuantityValue.Text =
                    item.Quantity.ToString();

                // Adds the current and purchased quantities
                long updatedQuantity = (long)item.Quantity +
                    (int)numericPurchasedQuantity.Value;

                labelUpdatedQuantityValue.Text =
                    updatedQuantity.ToString();
            }
            else
            {
                labelCurrentQuantityValue.Text = "0";
                labelUpdatedQuantityValue.Text = "0";
            }
        }

        private void comboBoxCategory_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (isReady)
            {
                DisplayItems();
            }
        }

        private void comboBoxItem_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (isReady)
            {
                UpdateQuantity();
            }
        }

        private void numericPurchasedQuantity_ValueChanged(
            object sender, EventArgs e)
        {
            if (isReady)
            {
                UpdateQuantity();
            }
        }

        private void dateTimePickerPurchaseDate_ValueChanged(
            object sender, EventArgs e)
        {

        }

        private void buttonRecordPurchase_Click(
            object sender, EventArgs e)
        {
            // Checks if an item was selected
            if (comboBoxItem.SelectedItem is not InventoryItem item)
            {
                MessageBox.Show("Please select an item.");
                return;
            }

            // Gets the purchased quantity
            int purchasedQuantity =
                (int)numericPurchasedQuantity.Value;

            // Gets the purchase date
            DateTime purchaseDate =
                dateTimePickerPurchaseDate.Value.Date;

            // Checks if the quantity is valid
            if (purchasedQuantity <= 0)
            {
                MessageBox.Show(
                    "Please enter a quantity greater than 0.");
                return;
            }

            // Records the purchase
            bool success = inventoryManager.RecordPurchase(
                item.ItemID,
                purchasedQuantity,
                purchaseDate);

            if (success)
            {
                MessageBox.Show(
                    "Purchase recorded successfully!");

                // Resets the purchased quantity
                numericPurchasedQuantity.Value = 1;

                // Updates the displayed quantities
                UpdateQuantity();
            }
            else
            {
                MessageBox.Show("Unable to record purchase.");
            }
        }

        private void buttonClose_Click(
            object sender, EventArgs e)
        {
            this.Close();
        }
    }
}