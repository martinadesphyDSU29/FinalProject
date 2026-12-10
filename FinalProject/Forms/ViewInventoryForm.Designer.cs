namespace FinalProject.Forms
{
    partial class ViewInventoryForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labelTitle = new Label();
            labelCategory = new Label();
            comboBoxCategory = new ComboBox();
            dataGridViewInventory = new DataGridView();
            buttonClose = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewInventory).BeginInit();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 15F);
            labelTitle.Location = new Point(12, 9);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(215, 41);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "View Inventory";
            labelTitle.Click += labelTitle_Click;
            // 
            // labelCategory
            // 
            labelCategory.AutoSize = true;
            labelCategory.Location = new Point(12, 63);
            labelCategory.Name = "labelCategory";
            labelCategory.Size = new Size(93, 25);
            labelCategory.TabIndex = 1;
            labelCategory.Text = "Category: ";
            // 
            // comboBoxCategory
            // 
            comboBoxCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxCategory.Font = new Font("Segoe UI", 12F);
            comboBoxCategory.FormattingEnabled = true;
            comboBoxCategory.Items.AddRange(new object[] { "All Categories", "Office Supply", "Cleaning Supply", "Equipment" });
            comboBoxCategory.Location = new Point(111, 63);
            comboBoxCategory.Name = "comboBoxCategory";
            comboBoxCategory.Size = new Size(677, 40);
            comboBoxCategory.TabIndex = 2;
            comboBoxCategory.SelectedIndexChanged += comboBoxCategory_SelectedIndexChanged;
            // 
            // dataGridViewInventory
            // 
            dataGridViewInventory.AllowUserToAddRows = false;
            dataGridViewInventory.AllowUserToDeleteRows = false;
            dataGridViewInventory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewInventory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewInventory.Location = new Point(12, 109);
            dataGridViewInventory.MultiSelect = false;
            dataGridViewInventory.Name = "dataGridViewInventory";
            dataGridViewInventory.ReadOnly = true;
            dataGridViewInventory.RowHeadersVisible = false;
            dataGridViewInventory.RowHeadersWidth = 62;
            dataGridViewInventory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewInventory.Size = new Size(974, 274);
            dataGridViewInventory.TabIndex = 3;
            dataGridViewInventory.CellContentClick += dataGridViewInventory_CellContentClick;
            // 
            // buttonClose
            // 
            buttonClose.Font = new Font("Segoe UI", 12F);
            buttonClose.Location = new Point(844, 389);
            buttonClose.Name = "buttonClose";
            buttonClose.Size = new Size(142, 49);
            buttonClose.TabIndex = 4;
            buttonClose.Text = "Close";
            buttonClose.UseVisualStyleBackColor = true;
            buttonClose.Click += buttonClose_Click;
            // 
            // ViewInventoryForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(998, 450);
            Controls.Add(buttonClose);
            Controls.Add(dataGridViewInventory);
            Controls.Add(comboBoxCategory);
            Controls.Add(labelCategory);
            Controls.Add(labelTitle);
            Name = "ViewInventoryForm";
            Text = "STOCKY - View Inventory";
            Load += ViewInventoryForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewInventory).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitle;
        private Label labelCategory;
        private ComboBox comboBoxCategory;
        private DataGridView dataGridViewInventory;
        private Button buttonClose;
    }
}