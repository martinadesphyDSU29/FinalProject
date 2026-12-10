namespace FinalProject.Forms
{
    partial class RecordPurchaseForm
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
            labelItem = new Label();
            comboBoxCategory = new ComboBox();
            comboBoxItem = new ComboBox();
            labelCurrentQuantity = new Label();
            labelCurrentQuantityValue = new Label();
            labelPurchasedQuantity = new Label();
            numericPurchasedQuantity = new NumericUpDown();
            labelPurchaseDate = new Label();
            dateTimePickerPurchaseDate = new DateTimePicker();
            labelUpdatedQuantity = new Label();
            labelUpdatedQuantityValue = new Label();
            buttonRecordPurchase = new Button();
            buttonClose = new Button();
            ((System.ComponentModel.ISupportInitialize)numericPurchasedQuantity).BeginInit();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 15F);
            labelTitle.Location = new Point(117, 19);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(238, 41);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Record Purchase";
            // 
            // labelCategory
            // 
            labelCategory.AutoSize = true;
            labelCategory.Location = new Point(21, 73);
            labelCategory.Name = "labelCategory";
            labelCategory.Size = new Size(88, 25);
            labelCategory.TabIndex = 1;
            labelCategory.Text = "Category:";
            // 
            // labelItem
            // 
            labelItem.AutoSize = true;
            labelItem.Location = new Point(21, 112);
            labelItem.Name = "labelItem";
            labelItem.Size = new Size(103, 25);
            labelItem.TabIndex = 2;
            labelItem.Text = "Select Item:";
            // 
            // comboBoxCategory
            // 
            comboBoxCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxCategory.FormattingEnabled = true;
            comboBoxCategory.Items.AddRange(new object[] { "Office Supply", "", "Cleaning Supply", "", "Equipment" });
            comboBoxCategory.Location = new Point(197, 73);
            comboBoxCategory.Name = "comboBoxCategory";
            comboBoxCategory.Size = new Size(258, 33);
            comboBoxCategory.TabIndex = 3;
            comboBoxCategory.SelectedIndexChanged += comboBoxCategory_SelectedIndexChanged;
            // 
            // comboBoxItem
            // 
            comboBoxItem.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxItem.FormattingEnabled = true;
            comboBoxItem.Location = new Point(197, 112);
            comboBoxItem.Name = "comboBoxItem";
            comboBoxItem.Size = new Size(258, 33);
            comboBoxItem.TabIndex = 4;
            comboBoxItem.SelectedIndexChanged += comboBoxItem_SelectedIndexChanged;
            // 
            // labelCurrentQuantity
            // 
            labelCurrentQuantity.AutoSize = true;
            labelCurrentQuantity.Location = new Point(21, 148);
            labelCurrentQuantity.Name = "labelCurrentQuantity";
            labelCurrentQuantity.Size = new Size(147, 25);
            labelCurrentQuantity.TabIndex = 5;
            labelCurrentQuantity.Text = "Current Quantity:";
            // 
            // labelCurrentQuantityValue
            // 
            labelCurrentQuantityValue.AutoSize = true;
            labelCurrentQuantityValue.Location = new Point(197, 148);
            labelCurrentQuantityValue.Name = "labelCurrentQuantityValue";
            labelCurrentQuantityValue.Size = new Size(22, 25);
            labelCurrentQuantityValue.TabIndex = 6;
            labelCurrentQuantityValue.Text = "0";
            // 
            // labelPurchasedQuantity
            // 
            labelPurchasedQuantity.AutoSize = true;
            labelPurchasedQuantity.Location = new Point(21, 182);
            labelPurchasedQuantity.Name = "labelPurchasedQuantity";
            labelPurchasedQuantity.Size = new Size(170, 25);
            labelPurchasedQuantity.TabIndex = 7;
            labelPurchasedQuantity.Text = "Purchased Quantity:";
            // 
            // numericPurchasedQuantity
            // 
            numericPurchasedQuantity.Location = new Point(198, 182);
            numericPurchasedQuantity.Name = "numericPurchasedQuantity";
            numericPurchasedQuantity.Size = new Size(257, 31);
            numericPurchasedQuantity.TabIndex = 8;
            numericPurchasedQuantity.ValueChanged += numericPurchasedQuantity_ValueChanged;
            // 
            // labelPurchaseDate
            // 
            labelPurchaseDate.AutoSize = true;
            labelPurchaseDate.Location = new Point(21, 219);
            labelPurchaseDate.Name = "labelPurchaseDate";
            labelPurchaseDate.Size = new Size(128, 25);
            labelPurchaseDate.TabIndex = 9;
            labelPurchaseDate.Text = "Purchase Date:";
            // 
            // dateTimePickerPurchaseDate
            // 
            dateTimePickerPurchaseDate.Format = DateTimePickerFormat.Short;
            dateTimePickerPurchaseDate.Location = new Point(197, 219);
            dateTimePickerPurchaseDate.Name = "dateTimePickerPurchaseDate";
            dateTimePickerPurchaseDate.Size = new Size(258, 31);
            dateTimePickerPurchaseDate.TabIndex = 10;
            dateTimePickerPurchaseDate.ValueChanged += dateTimePickerPurchaseDate_ValueChanged;
            // 
            // labelUpdatedQuantity
            // 
            labelUpdatedQuantity.AutoSize = true;
            labelUpdatedQuantity.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelUpdatedQuantity.Location = new Point(21, 256);
            labelUpdatedQuantity.Name = "labelUpdatedQuantity";
            labelUpdatedQuantity.Size = new Size(170, 25);
            labelUpdatedQuantity.TabIndex = 11;
            labelUpdatedQuantity.Text = "Updated Quantity:";
            // 
            // labelUpdatedQuantityValue
            // 
            labelUpdatedQuantityValue.AutoSize = true;
            labelUpdatedQuantityValue.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelUpdatedQuantityValue.Location = new Point(197, 256);
            labelUpdatedQuantityValue.Name = "labelUpdatedQuantityValue";
            labelUpdatedQuantityValue.Size = new Size(22, 25);
            labelUpdatedQuantityValue.TabIndex = 12;
            labelUpdatedQuantityValue.Text = "0";
            // 
            // buttonRecordPurchase
            // 
            buttonRecordPurchase.Font = new Font("Segoe UI", 12F);
            buttonRecordPurchase.Location = new Point(21, 297);
            buttonRecordPurchase.Name = "buttonRecordPurchase";
            buttonRecordPurchase.Size = new Size(253, 54);
            buttonRecordPurchase.TabIndex = 13;
            buttonRecordPurchase.Text = "Record Purchase";
            buttonRecordPurchase.UseVisualStyleBackColor = true;
            buttonRecordPurchase.Click += buttonRecordPurchase_Click;
            // 
            // buttonClose
            // 
            buttonClose.Font = new Font("Segoe UI", 12F);
            buttonClose.Location = new Point(286, 297);
            buttonClose.Name = "buttonClose";
            buttonClose.Size = new Size(168, 54);
            buttonClose.TabIndex = 14;
            buttonClose.Text = "Cancel";
            buttonClose.UseVisualStyleBackColor = true;
            buttonClose.Click += buttonClose_Click;
            // 
            // RecordPurchaseForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(466, 371);
            Controls.Add(buttonClose);
            Controls.Add(buttonRecordPurchase);
            Controls.Add(labelUpdatedQuantityValue);
            Controls.Add(labelUpdatedQuantity);
            Controls.Add(dateTimePickerPurchaseDate);
            Controls.Add(labelPurchaseDate);
            Controls.Add(numericPurchasedQuantity);
            Controls.Add(labelPurchasedQuantity);
            Controls.Add(labelCurrentQuantityValue);
            Controls.Add(labelCurrentQuantity);
            Controls.Add(comboBoxItem);
            Controls.Add(comboBoxCategory);
            Controls.Add(labelItem);
            Controls.Add(labelCategory);
            Controls.Add(labelTitle);
            Name = "RecordPurchaseForm";
            Text = "STOCKY - Record Purchase";
            ((System.ComponentModel.ISupportInitialize)numericPurchasedQuantity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitle;
        private Label labelCategory;
        private Label labelItem;
        private ComboBox comboBoxCategory;
        private ComboBox comboBoxItem;
        private Label labelCurrentQuantity;
        private Label labelCurrentQuantityValue;
        private Label labelPurchasedQuantity;
        private NumericUpDown numericPurchasedQuantity;
        private Label labelPurchaseDate;
        private DateTimePicker dateTimePickerPurchaseDate;
        private Label labelUpdatedQuantity;
        private Label labelUpdatedQuantityValue;
        private Button buttonRecordPurchase;
        private Button buttonClose;
    }
}