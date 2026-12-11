namespace FinalProject.Forms
{
    partial class RemoveItemForm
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
            labelInstructions = new Label();
            listBoxInventory = new ListBox();
            buttonRemoveItem = new Button();
            buttonCancel = new Button();
            labelCurrentQuantity = new Label();
            labelRemoveQuantity = new Label();
            labelQuantityValue = new Label();
            numericUpDownQuantity = new NumericUpDown();
            label1 = new Label();
            labelCategory = new Label();
            labelSelectItem = new Label();
            labelNotes = new Label();
            textBoxNotes = new TextBox();
            comboBoxCategory = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)numericUpDownQuantity).BeginInit();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 15F);
            labelTitle.Location = new Point(12, 9);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(193, 41);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Remove Item";
            // 
            // labelInstructions
            // 
            labelInstructions.AutoSize = true;
            labelInstructions.Location = new Point(12, 50);
            labelInstructions.Name = "labelInstructions";
            labelInstructions.Size = new Size(332, 25);
            labelInstructions.TabIndex = 1;
            labelInstructions.Text = "Select an item to remove from inventory";
            // 
            // listBoxInventory
            // 
            listBoxInventory.FormattingEnabled = true;
            listBoxInventory.Location = new Point(12, 213);
            listBoxInventory.Name = "listBoxInventory";
            listBoxInventory.Size = new Size(527, 104);
            listBoxInventory.TabIndex = 2;
            listBoxInventory.SelectedIndexChanged += listBoxInventory_SelectedIndexChanged;
            // 
            // buttonRemoveItem
            // 
            buttonRemoveItem.Font = new Font("Segoe UI", 12F);
            buttonRemoveItem.Location = new Point(172, 594);
            buttonRemoveItem.Name = "buttonRemoveItem";
            buttonRemoveItem.Size = new Size(184, 52);
            buttonRemoveItem.TabIndex = 3;
            buttonRemoveItem.Text = "Remove Item";
            buttonRemoveItem.UseVisualStyleBackColor = true;
            buttonRemoveItem.Click += buttonRemoveItem_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Font = new Font("Segoe UI", 12F);
            buttonCancel.Location = new Point(362, 594);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(181, 52);
            buttonCancel.TabIndex = 4;
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // labelCurrentQuantity
            // 
            labelCurrentQuantity.AutoSize = true;
            labelCurrentQuantity.Location = new Point(12, 320);
            labelCurrentQuantity.Name = "labelCurrentQuantity";
            labelCurrentQuantity.Size = new Size(147, 25);
            labelCurrentQuantity.TabIndex = 5;
            labelCurrentQuantity.Text = "Current Quantity:";
            labelCurrentQuantity.Click += label1_Click;
            // 
            // labelRemoveQuantity
            // 
            labelRemoveQuantity.AutoSize = true;
            labelRemoveQuantity.Location = new Point(12, 345);
            labelRemoveQuantity.Name = "labelRemoveQuantity";
            labelRemoveQuantity.Size = new Size(175, 25);
            labelRemoveQuantity.TabIndex = 6;
            labelRemoveQuantity.Text = "Quantity to Remove:";
            labelRemoveQuantity.Click += labelRemoveQuantity_Click;
            // 
            // labelQuantityValue
            // 
            labelQuantityValue.AutoSize = true;
            labelQuantityValue.Location = new Point(165, 320);
            labelQuantityValue.Name = "labelQuantityValue";
            labelQuantityValue.Size = new Size(22, 25);
            labelQuantityValue.TabIndex = 7;
            labelQuantityValue.Text = "0";
            // 
            // numericUpDownQuantity
            // 
            numericUpDownQuantity.Location = new Point(193, 345);
            numericUpDownQuantity.Name = "numericUpDownQuantity";
            numericUpDownQuantity.Size = new Size(56, 31);
            numericUpDownQuantity.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(0, 25);
            label1.TabIndex = 9;
            // 
            // labelCategory
            // 
            labelCategory.AutoSize = true;
            labelCategory.Location = new Point(12, 100);
            labelCategory.Name = "labelCategory";
            labelCategory.Size = new Size(139, 25);
            labelCategory.TabIndex = 10;
            labelCategory.Text = "Select Category:";
            // 
            // labelSelectItem
            // 
            labelSelectItem.AutoSize = true;
            labelSelectItem.Location = new Point(12, 185);
            labelSelectItem.Name = "labelSelectItem";
            labelSelectItem.Size = new Size(103, 25);
            labelSelectItem.TabIndex = 12;
            labelSelectItem.Text = "Select Item:";
            // 
            // labelNotes
            // 
            labelNotes.AutoSize = true;
            labelNotes.Location = new Point(12, 399);
            labelNotes.Name = "labelNotes";
            labelNotes.Size = new Size(234, 25);
            labelNotes.TabIndex = 13;
            labelNotes.Text = "Additional Notes (Optional):";
            // 
            // textBoxNotes
            // 
            textBoxNotes.Location = new Point(12, 427);
            textBoxNotes.Multiline = true;
            textBoxNotes.Name = "textBoxNotes";
            textBoxNotes.Size = new Size(531, 148);
            textBoxNotes.TabIndex = 14;
            // 
            // comboBoxCategory
            // 
            comboBoxCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxCategory.FormattingEnabled = true;
            comboBoxCategory.Location = new Point(12, 128);
            comboBoxCategory.Name = "comboBoxCategory";
            comboBoxCategory.Size = new Size(527, 33);
            comboBoxCategory.TabIndex = 15;
            comboBoxCategory.SelectedIndexChanged += comboBoxCategory_SelectedIndexChanged_2;
            // 
            // RemoveItemForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(555, 668);
            Controls.Add(comboBoxCategory);
            Controls.Add(textBoxNotes);
            Controls.Add(labelNotes);
            Controls.Add(labelSelectItem);
            Controls.Add(labelCategory);
            Controls.Add(label1);
            Controls.Add(numericUpDownQuantity);
            Controls.Add(labelQuantityValue);
            Controls.Add(labelRemoveQuantity);
            Controls.Add(labelCurrentQuantity);
            Controls.Add(buttonCancel);
            Controls.Add(buttonRemoveItem);
            Controls.Add(listBoxInventory);
            Controls.Add(labelInstructions);
            Controls.Add(labelTitle);
            Name = "RemoveItemForm";
            Text = "STOCKY - Remove Item";
            Load += RemoveItemForm_Load;
            ((System.ComponentModel.ISupportInitialize)numericUpDownQuantity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitle;
        private Label labelInstructions;
        private ListBox listBoxInventory;
        private Button buttonRemoveItem;
        private Button buttonCancel;
        private Label labelCurrentQuantity;
        private Label labelRemoveQuantity;
        private Label labelQuantityValue;
        private NumericUpDown numericUpDownQuantity;
        private Label label1;
        private Label labelCategory;
        private Label labelSelectItem;
        private Label labelNotes;
        private TextBox textBoxNotes;
        private ComboBox comboBoxCategory;
    }
}