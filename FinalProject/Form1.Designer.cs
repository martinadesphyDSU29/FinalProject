namespace FinalProject
{
    partial class STOCKY
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            listBoxInventory = new ListBox();
            buttonAddItem = new Button();
            buttonClearInventory = new Button();
            buttonViewInventory = new Button();
            buttonRemoveItem = new Button();
            buttonSearchItem = new Button();
            buttonCheckRestock = new Button();
            buttonRecordPurchase = new Button();
            SuspendLayout();
            // 
            // listBoxInventory
            // 
            listBoxInventory.Font = new Font("Segoe UI", 14F);
            listBoxInventory.ForeColor = Color.Black;
            listBoxInventory.FormattingEnabled = true;
            listBoxInventory.HorizontalScrollbar = true;
            listBoxInventory.Location = new Point(343, 21);
            listBoxInventory.Name = "listBoxInventory";
            listBoxInventory.ScrollAlwaysVisible = true;
            listBoxInventory.Size = new Size(741, 460);
            listBoxInventory.TabIndex = 0;
            listBoxInventory.SelectedIndexChanged += listBoxInventory_SelectedIndexChanged;
            // 
            // buttonAddItem
            // 
            buttonAddItem.Font = new Font("Segoe UI", 14F);
            buttonAddItem.Location = new Point(12, 75);
            buttonAddItem.Name = "buttonAddItem";
            buttonAddItem.Size = new Size(294, 50);
            buttonAddItem.TabIndex = 1;
            buttonAddItem.Text = "Add Item";
            buttonAddItem.UseVisualStyleBackColor = true;
            buttonAddItem.Click += buttonAddItem_Click;
            // 
            // buttonClearInventory
            // 
            buttonClearInventory.Font = new Font("Segoe UI", 14F);
            buttonClearInventory.ForeColor = Color.Brown;
            buttonClearInventory.Location = new Point(12, 431);
            buttonClearInventory.Name = "buttonClearInventory";
            buttonClearInventory.Size = new Size(294, 50);
            buttonClearInventory.TabIndex = 2;
            buttonClearInventory.Text = "Clear Inventory";
            buttonClearInventory.UseVisualStyleBackColor = true;
            buttonClearInventory.Click += button1_Click;
            // 
            // buttonViewInventory
            // 
            buttonViewInventory.Font = new Font("Segoe UI", 14F);
            buttonViewInventory.Location = new Point(12, 21);
            buttonViewInventory.Name = "buttonViewInventory";
            buttonViewInventory.Size = new Size(294, 50);
            buttonViewInventory.TabIndex = 3;
            buttonViewInventory.Text = "View Inventory";
            buttonViewInventory.UseVisualStyleBackColor = true;
            buttonViewInventory.Click += buttonViewInventory_Click;
            // 
            // buttonRemoveItem
            // 
            buttonRemoveItem.Font = new Font("Segoe UI", 14F);
            buttonRemoveItem.Location = new Point(12, 131);
            buttonRemoveItem.Name = "buttonRemoveItem";
            buttonRemoveItem.Size = new Size(294, 50);
            buttonRemoveItem.TabIndex = 4;
            buttonRemoveItem.Text = "Remove Item";
            buttonRemoveItem.UseVisualStyleBackColor = true;
            buttonRemoveItem.Click += buttonRemoveItem_Click;
            // 
            // buttonSearchItem
            // 
            buttonSearchItem.Font = new Font("Segoe UI", 14F);
            buttonSearchItem.Location = new Point(12, 187);
            buttonSearchItem.Name = "buttonSearchItem";
            buttonSearchItem.Size = new Size(294, 50);
            buttonSearchItem.TabIndex = 5;
            buttonSearchItem.Text = "Search Item";
            buttonSearchItem.UseVisualStyleBackColor = true;
            buttonSearchItem.Click += buttonSearchItem_Click;
            // 
            // buttonCheckRestock
            // 
            buttonCheckRestock.Font = new Font("Segoe UI", 14F);
            buttonCheckRestock.Location = new Point(12, 299);
            buttonCheckRestock.Name = "buttonCheckRestock";
            buttonCheckRestock.Size = new Size(294, 50);
            buttonCheckRestock.TabIndex = 6;
            buttonCheckRestock.Text = "Check Restock";
            buttonCheckRestock.UseVisualStyleBackColor = true;
            buttonCheckRestock.Click += buttonCheckRestock_Click;
            // 
            // buttonRecordPurchase
            // 
            buttonRecordPurchase.Font = new Font("Segoe UI", 14F);
            buttonRecordPurchase.Location = new Point(12, 243);
            buttonRecordPurchase.Name = "buttonRecordPurchase";
            buttonRecordPurchase.Size = new Size(294, 50);
            buttonRecordPurchase.TabIndex = 7;
            buttonRecordPurchase.Text = "Record Purchase";
            buttonRecordPurchase.UseVisualStyleBackColor = true;
            buttonRecordPurchase.Click += buttonRecordPurchase_Click;
            // 
            // STOCKY
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1105, 504);
            Controls.Add(buttonRecordPurchase);
            Controls.Add(buttonCheckRestock);
            Controls.Add(buttonSearchItem);
            Controls.Add(buttonRemoveItem);
            Controls.Add(buttonViewInventory);
            Controls.Add(buttonClearInventory);
            Controls.Add(buttonAddItem);
            Controls.Add(listBoxInventory);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.Black;
            MaximizeBox = false;
            Name = "STOCKY";
            Text = "STOCKY";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private ListBox listBoxInventory;
        private Button buttonAddItem;
        private Button buttonClearInventory;
        private Button buttonViewInventory;
        private Button buttonRemoveItem;
        private Button buttonSearchItem;
        private Button buttonCheckRestock;
        private Button buttonRecordPurchase;
    }
}
