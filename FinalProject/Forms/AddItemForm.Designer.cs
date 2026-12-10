namespace FinalProject.Forms
{
    partial class AddItemForm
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
            Label = new Label();
            textBoxItemID = new TextBox();
            buttonAddNewItem = new Button();
            labelItemID = new Label();
            labelItemName = new Label();
            textBoxItemName = new TextBox();
            comboBoxCategory = new ComboBox();
            labelItemCategory = new Label();
            numericQuantity = new NumericUpDown();
            labelCurrentQuantity = new Label();
            numericMinimumQuantity = new NumericUpDown();
            labelMinimumQuantity = new Label();
            dateTimePickerPurchaseDate = new DateTimePicker();
            labelPurchaseDate = new Label();
            ((System.ComponentModel.ISupportInitialize)numericQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericMinimumQuantity).BeginInit();
            SuspendLayout();
            // 
            // Label
            // 
            Label.AutoSize = true;
            Label.Font = new Font("Segoe UI", 15F);
            Label.Location = new Point(12, 9);
            Label.Name = "Label";
            Label.Size = new Size(385, 41);
            Label.TabIndex = 0;
            Label.Text = "Enter New Item Information";
            Label.Click += label1_Click;
            // 
            // textBoxItemID
            // 
            textBoxItemID.Font = new Font("Segoe UI", 12F);
            textBoxItemID.Location = new Point(12, 94);
            textBoxItemID.Name = "textBoxItemID";
            textBoxItemID.Size = new Size(776, 39);
            textBoxItemID.TabIndex = 1;
            textBoxItemID.TextChanged += textBox1_TextChanged;
            // 
            // buttonAddNewItem
            // 
            buttonAddNewItem.Font = new Font("Segoe UI", 12F);
            buttonAddNewItem.Location = new Point(628, 465);
            buttonAddNewItem.Name = "buttonAddNewItem";
            buttonAddNewItem.Size = new Size(160, 48);
            buttonAddNewItem.TabIndex = 2;
            buttonAddNewItem.Text = "Add Item";
            buttonAddNewItem.UseVisualStyleBackColor = true;
            buttonAddNewItem.Click += buttonAddNewItem_Click;
            // 
            // labelItemID
            // 
            labelItemID.AutoSize = true;
            labelItemID.Location = new Point(12, 66);
            labelItemID.Name = "labelItemID";
            labelItemID.Size = new Size(75, 25);
            labelItemID.TabIndex = 3;
            labelItemID.Text = "Item ID:";
            // 
            // labelItemName
            // 
            labelItemName.AutoSize = true;
            labelItemName.Location = new Point(12, 136);
            labelItemName.Name = "labelItemName";
            labelItemName.Size = new Size(104, 25);
            labelItemName.TabIndex = 4;
            labelItemName.Text = "Item Name:";
            // 
            // textBoxItemName
            // 
            textBoxItemName.Font = new Font("Segoe UI", 12F);
            textBoxItemName.Location = new Point(12, 164);
            textBoxItemName.Name = "textBoxItemName";
            textBoxItemName.Size = new Size(776, 39);
            textBoxItemName.TabIndex = 5;
            textBoxItemName.Text = "\r\n";
            textBoxItemName.TextChanged += textBoxItemName_TextChanged;
            // 
            // comboBoxCategory
            // 
            comboBoxCategory.Font = new Font("Segoe UI", 12F);
            comboBoxCategory.FormattingEnabled = true;
            comboBoxCategory.Items.AddRange(new object[] { "", "", "Cleaning Supply", "Equipment", "Office Supply" });
            comboBoxCategory.Location = new Point(12, 234);
            comboBoxCategory.Name = "comboBoxCategory";
            comboBoxCategory.Size = new Size(776, 40);
            comboBoxCategory.Sorted = true;
            comboBoxCategory.TabIndex = 6;
            comboBoxCategory.SelectedIndexChanged += comboBoxCategory_SelectedIndexChanged;
            // 
            // labelItemCategory
            // 
            labelItemCategory.AutoSize = true;
            labelItemCategory.Location = new Point(12, 206);
            labelItemCategory.Name = "labelItemCategory";
            labelItemCategory.Size = new Size(129, 25);
            labelItemCategory.TabIndex = 7;
            labelItemCategory.Text = "Item Category:";
            // 
            // numericQuantity
            // 
            numericQuantity.Font = new Font("Segoe UI", 12F);
            numericQuantity.Location = new Point(12, 305);
            numericQuantity.Name = "numericQuantity";
            numericQuantity.Size = new Size(360, 39);
            numericQuantity.TabIndex = 8;
            numericQuantity.ValueChanged += numericQuantity_ValueChanged;
            // 
            // labelCurrentQuantity
            // 
            labelCurrentQuantity.AutoSize = true;
            labelCurrentQuantity.Location = new Point(12, 277);
            labelCurrentQuantity.Name = "labelCurrentQuantity";
            labelCurrentQuantity.Size = new Size(84, 25);
            labelCurrentQuantity.TabIndex = 9;
            labelCurrentQuantity.Text = "Quantity:";
            labelCurrentQuantity.Click += label1_Click_1;
            // 
            // numericMinimumQuantity
            // 
            numericMinimumQuantity.Font = new Font("Segoe UI", 12F);
            numericMinimumQuantity.Location = new Point(428, 305);
            numericMinimumQuantity.Name = "numericMinimumQuantity";
            numericMinimumQuantity.Size = new Size(360, 39);
            numericMinimumQuantity.TabIndex = 10;
            numericMinimumQuantity.ValueChanged += numericMinimumQuantity_ValueChanged;
            // 
            // labelMinimumQuantity
            // 
            labelMinimumQuantity.AutoSize = true;
            labelMinimumQuantity.Location = new Point(428, 277);
            labelMinimumQuantity.Name = "labelMinimumQuantity";
            labelMinimumQuantity.Size = new Size(165, 25);
            labelMinimumQuantity.TabIndex = 11;
            labelMinimumQuantity.Text = "Minimum Quantity:";
            // 
            // dateTimePickerPurchaseDate
            // 
            dateTimePickerPurchaseDate.Font = new Font("Segoe UI", 12F);
            dateTimePickerPurchaseDate.Location = new Point(12, 375);
            dateTimePickerPurchaseDate.Name = "dateTimePickerPurchaseDate";
            dateTimePickerPurchaseDate.Size = new Size(776, 39);
            dateTimePickerPurchaseDate.TabIndex = 12;
            dateTimePickerPurchaseDate.ValueChanged += dateTimePickerPurchaseDate_ValueChanged;
            // 
            // labelPurchaseDate
            // 
            labelPurchaseDate.AutoSize = true;
            labelPurchaseDate.Location = new Point(12, 347);
            labelPurchaseDate.Name = "labelPurchaseDate";
            labelPurchaseDate.Size = new Size(128, 25);
            labelPurchaseDate.TabIndex = 13;
            labelPurchaseDate.Text = "Purchase Date:";
            // 
            // AddItemForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(805, 537);
            Controls.Add(labelPurchaseDate);
            Controls.Add(dateTimePickerPurchaseDate);
            Controls.Add(labelMinimumQuantity);
            Controls.Add(numericMinimumQuantity);
            Controls.Add(labelCurrentQuantity);
            Controls.Add(numericQuantity);
            Controls.Add(labelItemCategory);
            Controls.Add(comboBoxCategory);
            Controls.Add(textBoxItemName);
            Controls.Add(labelItemName);
            Controls.Add(labelItemID);
            Controls.Add(buttonAddNewItem);
            Controls.Add(textBoxItemID);
            Controls.Add(Label);
            Name = "AddItemForm";
            Text = "STOCKY - Add Item";
            ((System.ComponentModel.ISupportInitialize)numericQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericMinimumQuantity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Label;
        private TextBox textBoxItemID;
        private Button buttonAddNewItem;
        private Label labelItemID;
        private Label labelItemName;
        private TextBox textBoxItemName;
        private ComboBox comboBoxCategory;
        private Label labelItemCategory;
        private NumericUpDown numericQuantity;
        private Label labelCurrentQuantity;
        private NumericUpDown numericMinimumQuantity;
        private Label labelMinimumQuantity;
        private DateTimePicker dateTimePickerPurchaseDate;
        private Label labelPurchaseDate;
    }
}