namespace FinalProject.Forms
{
    partial class CheckRestockForm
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
            labelDescription = new Label();
            labelCategory = new Label();
            comboBoxCategory = new ComboBox();
            dataGridViewRestock = new DataGridView();
            labelTotalItems = new Label();
            labelTotalItemsValue = new Label();
            buttonClose = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewRestock).BeginInit();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 15F);
            labelTitle.Location = new Point(12, 9);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(210, 41);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Check Restock";
            // 
            // labelDescription
            // 
            labelDescription.AutoSize = true;
            labelDescription.Location = new Point(12, 50);
            labelDescription.Name = "labelDescription";
            labelDescription.Size = new Size(265, 25);
            labelDescription.TabIndex = 1;
            labelDescription.Text = "Items that need to be restocked";
            // 
            // labelCategory
            // 
            labelCategory.AutoSize = true;
            labelCategory.Location = new Point(12, 87);
            labelCategory.Name = "labelCategory";
            labelCategory.Size = new Size(88, 25);
            labelCategory.TabIndex = 2;
            labelCategory.Text = "Category:";
            // 
            // comboBoxCategory
            // 
            comboBoxCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxCategory.FormattingEnabled = true;
            comboBoxCategory.Items.AddRange(new object[] { "All Categories", "Office Supply", "Cleaning Supply", "Equipment" });
            comboBoxCategory.Location = new Point(106, 87);
            comboBoxCategory.Name = "comboBoxCategory";
            comboBoxCategory.Size = new Size(433, 33);
            comboBoxCategory.TabIndex = 3;
            comboBoxCategory.SelectedIndexChanged += comboBoxCategory_SelectedIndexChanged;
            // 
            // dataGridViewRestock
            // 
            dataGridViewRestock.AllowUserToAddRows = false;
            dataGridViewRestock.AllowUserToDeleteRows = false;
            dataGridViewRestock.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewRestock.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewRestock.Location = new Point(12, 141);
            dataGridViewRestock.MultiSelect = false;
            dataGridViewRestock.Name = "dataGridViewRestock";
            dataGridViewRestock.ReadOnly = true;
            dataGridViewRestock.RowHeadersVisible = false;
            dataGridViewRestock.RowHeadersWidth = 62;
            dataGridViewRestock.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewRestock.Size = new Size(776, 225);
            dataGridViewRestock.TabIndex = 4;
            dataGridViewRestock.CellContentClick += dataGridViewRestock_CellContentClick;
            // 
            // labelTotalItems
            // 
            labelTotalItems.AutoSize = true;
            labelTotalItems.Location = new Point(12, 378);
            labelTotalItems.Name = "labelTotalItems";
            labelTotalItems.Size = new Size(205, 25);
            labelTotalItems.TabIndex = 5;
            labelTotalItems.Text = "Items needing attention:";
            // 
            // labelTotalItemsValue
            // 
            labelTotalItemsValue.AutoSize = true;
            labelTotalItemsValue.Location = new Point(223, 378);
            labelTotalItemsValue.Name = "labelTotalItemsValue";
            labelTotalItemsValue.Size = new Size(22, 25);
            labelTotalItemsValue.TabIndex = 6;
            labelTotalItemsValue.Text = "0";
            // 
            // buttonClose
            // 
            buttonClose.Font = new Font("Segoe UI", 12F);
            buttonClose.Location = new Point(624, 403);
            buttonClose.Name = "buttonClose";
            buttonClose.Size = new Size(164, 51);
            buttonClose.TabIndex = 7;
            buttonClose.Text = "Close";
            buttonClose.UseVisualStyleBackColor = true;
            buttonClose.Click += buttonClose_Click;
            // 
            // CheckRestockForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 464);
            Controls.Add(buttonClose);
            Controls.Add(labelTotalItemsValue);
            Controls.Add(labelTotalItems);
            Controls.Add(dataGridViewRestock);
            Controls.Add(comboBoxCategory);
            Controls.Add(labelCategory);
            Controls.Add(labelDescription);
            Controls.Add(labelTitle);
            Name = "CheckRestockForm";
            Text = "STOCKY - Check Restock";
            ((System.ComponentModel.ISupportInitialize)dataGridViewRestock).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitle;
        private Label labelDescription;
        private Label labelCategory;
        private ComboBox comboBoxCategory;
        private DataGridView dataGridViewRestock;
        private Label labelTotalItems;
        private Label labelTotalItemsValue;
        private Button buttonClose;
    }
}