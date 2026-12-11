using System;
using System.Windows.Forms;
using FinalProject.Models;
using FinalProject.Managers;
using FinalProject.Forms;

namespace FinalProject
{
    public partial class STOCKY : Form
    {
        private InventoryManager inventoryManager = new InventoryManager();
        public STOCKY()
        {
            InitializeComponent();
            DisplayActivityLogs();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            DisplayActivityLogs();
        }

        // Displays recent inventory activity
        private void DisplayActivityLogs()
        {
            // Clears the listbox to avoid duplicates
            listBoxInventory.Items.Clear();

            // Displays saved activity records
            foreach (var activity in inventoryManager.GetActivityLogs())
            {
                listBoxInventory.Items.Add(activity);
            }
        }
        private void listBoxInventory_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Checks if the inventory is already empty
            if (inventoryManager.GetAllItems().Count == 0)
            {
                MessageBox.Show("The inventory is already empty.");
                return;
            }

            // Asks for confirmation before clearing
            DialogResult result = MessageBox.Show(
                "Are you sure you want to clear the entire inventory?\n" +
                "This action cannot be undone.",
                "Clear Inventory",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            // Clears the inventory if Yes is selected
            if (result == DialogResult.Yes)
            {
                inventoryManager.ClearInventory();

                // Refreshes the activity history
                DisplayActivityLogs();

                MessageBox.Show("Inventory successfully cleared.");
            }
        }

        private void buttonViewInventory_Click(object sender, EventArgs e)
        {
            // Opens the View Inventory form
            using ViewInventoryForm viewInventoryForm =
                new ViewInventoryForm(inventoryManager);

            viewInventoryForm.ShowDialog();
        }

        private void buttonAddItem_Click(object sender, EventArgs e)
        {
            // Opens the Add Item form
            AddItemForm addItemForm = new AddItemForm(inventoryManager);

            // Checks if an item was successfully created
            if (addItemForm.ShowDialog() == DialogResult.OK
                && addItemForm.NewItem != null)
            {
                // Adds the item to inventory
                inventoryManager.AddItem(addItemForm.NewItem);

                // Updates the activity log
                DisplayActivityLogs();

                MessageBox.Show("Item successfully added!");
            }
        }

        private void buttonRemoveItem_Click(object sender, EventArgs e)
        {
            // Opens the Remove Item form
            using RemoveItemForm removeItemForm = new RemoveItemForm(inventoryManager);
            removeItemForm.ShowDialog();

            // Refreshes the activity log
            DisplayActivityLogs();
        }

        private void buttonSearchItem_Click(object sender, EventArgs e)
        {
            // Opens the Search Item form
            using SearchItemForm searchItemForm =
                new SearchItemForm(inventoryManager);

            searchItemForm.ShowDialog();
        }

        private void buttonRecordPurchase_Click(object sender, EventArgs e)
        {
            // Opens the Record Purchase form
            using RecordPurchaseForm recordPurchaseForm =
                new RecordPurchaseForm(inventoryManager);

            recordPurchaseForm.ShowDialog();

            // Refreshes the activity
            DisplayActivityLogs();
        }

        private void buttonCheckRestock_Click(object sender, EventArgs e)
        {
            // Opens the Check Restock form
            using CheckRestockForm checkRestockForm =
                new CheckRestockForm(inventoryManager);

            checkRestockForm.ShowDialog();
        }
    }
}
