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
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            DisplayInventory();
        }

        // Displays all inventory items
        private void DisplayInventory()
        {
            listBoxInventory.Items.Clear();

            foreach (InventoryItem item in inventoryManager.GetAllItems())
            {
                listBoxInventory.Items.Add(
                    $"{item.ItemID} | {item.Name} | {item.GetItemCategory()} | Quantity: {item.Quantity}");
            }
        }
        private void listBoxInventory_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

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
            using AddItemForm addItemForm = new AddItemForm();

            // Checks if an item was successfully created
            if (addItemForm.ShowDialog() == DialogResult.OK
                && addItemForm.NewItem != null)
            {
                // Adds the item to inventory
                inventoryManager.AddItem(addItemForm.NewItem);

                // Updates the inventory list
                DisplayInventory();

                MessageBox.Show("Item successfully added!");
            }
        }

        private void buttonRemoveItem_Click(object sender, EventArgs e)
        {
            // Opens the Remove Item form
            using RemoveItemForm removeItemForm = new RemoveItemForm(inventoryManager);
            removeItemForm.ShowDialog();

            // Refreshes the inventory list
            DisplayInventory();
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

            // Refreshes the inventory
            DisplayInventory();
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
