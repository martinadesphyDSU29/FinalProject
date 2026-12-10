namespace FinalProject.Forms
{
    partial class SearchItemForm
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
            labelCategory = new Label();
            labelTitle = new Label();
            comboBoxCategory = new ComboBox();
            labelSearchBy = new Label();
            comboBoxSearchBy = new ComboBox();
            labelSearch = new Label();
            textBoxSearch = new TextBox();
            buttonSearch = new Button();
            buttonClear = new Button();
            dataGridViewResults = new DataGridView();
            labelResults = new Label();
            buttonClose = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResults).BeginInit();
            SuspendLayout();
            // 
            // labelCategory
            // 
            labelCategory.AutoSize = true;
            labelCategory.Location = new Point(19, 71);
            labelCategory.Name = "labelCategory";
            labelCategory.Size = new Size(88, 25);
            labelCategory.TabIndex = 0;
            labelCategory.Text = "Category:";
            labelCategory.Click += labelCategory_Click;
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 15F);
            labelTitle.Location = new Point(12, 9);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(174, 41);
            labelTitle.TabIndex = 1;
            labelTitle.Text = "Search Item";
            // 
            // comboBoxCategory
            // 
            comboBoxCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxCategory.Font = new Font("Segoe UI", 12F);
            comboBoxCategory.FormattingEnabled = true;
            comboBoxCategory.Items.AddRange(new object[] { "All Categories", "Office Supply", "Cleaning Supply", "Equipment" });
            comboBoxCategory.Location = new Point(122, 71);
            comboBoxCategory.Name = "comboBoxCategory";
            comboBoxCategory.Size = new Size(302, 40);
            comboBoxCategory.TabIndex = 2;
            comboBoxCategory.SelectedIndexChanged += comboBoxCategory_SelectedIndexChanged;
            // 
            // labelSearchBy
            // 
            labelSearchBy.AutoSize = true;
            labelSearchBy.Location = new Point(19, 126);
            labelSearchBy.Name = "labelSearchBy";
            labelSearchBy.Size = new Size(97, 25);
            labelSearchBy.TabIndex = 3;
            labelSearchBy.Text = "Search By: ";
            // 
            // comboBoxSearchBy
            // 
            comboBoxSearchBy.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxSearchBy.Font = new Font("Segoe UI", 12F);
            comboBoxSearchBy.FormattingEnabled = true;
            comboBoxSearchBy.Items.AddRange(new object[] { "Item Name", "Item ID" });
            comboBoxSearchBy.Location = new Point(122, 126);
            comboBoxSearchBy.Name = "comboBoxSearchBy";
            comboBoxSearchBy.Size = new Size(302, 40);
            comboBoxSearchBy.TabIndex = 4;
            comboBoxSearchBy.SelectedIndexChanged += comboBoxSearchBy_SelectedIndexChanged;
            // 
            // labelSearch
            // 
            labelSearch.AutoSize = true;
            labelSearch.Location = new Point(19, 183);
            labelSearch.Name = "labelSearch";
            labelSearch.Size = new Size(113, 25);
            labelSearch.TabIndex = 5;
            labelSearch.Text = "Enter Search:";
            // 
            // textBoxSearch
            // 
            textBoxSearch.Font = new Font("Segoe UI", 12F);
            textBoxSearch.Location = new Point(138, 183);
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.Size = new Size(641, 39);
            textBoxSearch.TabIndex = 6;
            textBoxSearch.TextChanged += textBoxSearch_TextChanged;
            // 
            // buttonSearch
            // 
            buttonSearch.Font = new Font("Segoe UI", 12F);
            buttonSearch.Location = new Point(641, 228);
            buttonSearch.Name = "buttonSearch";
            buttonSearch.Size = new Size(138, 42);
            buttonSearch.TabIndex = 7;
            buttonSearch.Text = "Search";
            buttonSearch.UseVisualStyleBackColor = true;
            buttonSearch.Click += buttonSearch_Click;
            // 
            // buttonClear
            // 
            buttonClear.Font = new Font("Segoe UI", 12F);
            buttonClear.Location = new Point(531, 228);
            buttonClear.Name = "buttonClear";
            buttonClear.Size = new Size(104, 42);
            buttonClear.TabIndex = 8;
            buttonClear.Text = "Clear";
            buttonClear.UseVisualStyleBackColor = true;
            buttonClear.Click += buttonClear_Click;
            // 
            // dataGridViewResults
            // 
            dataGridViewResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResults.Location = new Point(19, 293);
            dataGridViewResults.Name = "dataGridViewResults";
            dataGridViewResults.RowHeadersWidth = 62;
            dataGridViewResults.Size = new Size(757, 250);
            dataGridViewResults.TabIndex = 9;
            dataGridViewResults.CellContentClick += dataGridViewResults_CellContentClick;
            // 
            // labelResults
            // 
            labelResults.AutoSize = true;
            labelResults.Location = new Point(19, 555);
            labelResults.Name = "labelResults";
            labelResults.Size = new Size(127, 25);
            labelResults.TabIndex = 10;
            labelResults.Text = "0 items found.";
            labelResults.Click += labelResults_Click;
            // 
            // buttonClose
            // 
            buttonClose.Font = new Font("Segoe UI", 12F);
            buttonClose.Location = new Point(628, 555);
            buttonClose.Name = "buttonClose";
            buttonClose.Size = new Size(148, 41);
            buttonClose.TabIndex = 11;
            buttonClose.Text = "Close";
            buttonClose.UseVisualStyleBackColor = true;
            buttonClose.Click += buttonClose_Click;
            // 
            // SearchItemForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(796, 613);
            Controls.Add(buttonClose);
            Controls.Add(labelResults);
            Controls.Add(dataGridViewResults);
            Controls.Add(buttonClear);
            Controls.Add(buttonSearch);
            Controls.Add(textBoxSearch);
            Controls.Add(labelSearch);
            Controls.Add(comboBoxSearchBy);
            Controls.Add(labelSearchBy);
            Controls.Add(comboBoxCategory);
            Controls.Add(labelTitle);
            Controls.Add(labelCategory);
            MaximizeBox = false;
            Name = "SearchItemForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "STOCKY - Search Item";
            Load += SearchItemForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewResults).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelCategory;
        private Label labelTitle;
        private ComboBox comboBoxCategory;
        private Label labelSearchBy;
        private ComboBox comboBoxSearchBy;
        private Label labelSearch;
        private TextBox textBoxSearch;
        private Button buttonSearch;
        private Button buttonClear;
        private DataGridView dataGridViewResults;
        private Label labelResults;
        private Button buttonClose;
    }
}