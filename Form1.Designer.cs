namespace InventoryManager
{
    partial class Form1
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
            txtSKU = new TextBox();
            txtName = new TextBox();
            cmbCategory = new ComboBox();
            nudQuantity = new NumericUpDown();
            btnAddProduct = new Button();
            btnUpdateStock = new Button();
            btnRemoveSelected = new Button();
            btnClearAll = new Button();
            chkConfirmDelete = new CheckBox();
            cmbFilterCategory = new ComboBox();
            txtSearch = new TextBox();
            btnApplyFilter = new Button();
            btnResetFilter = new Button();
            dgInventory = new DataGridView();
            colSKU = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colCategory = new DataGridViewTextBoxColumn();
            colQuantity = new DataGridViewTextBoxColumn();
            lblTotalQty = new Label();
            lblStatus = new Label();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgInventory).BeginInit();
            SuspendLayout();
            // 
            // txtSKU
            // 
            txtSKU.Location = new Point(251, 86);
            txtSKU.Name = "txtSKU";
            txtSKU.Size = new Size(295, 31);
            txtSKU.TabIndex = 0;
            txtSKU.TextChanged += InputChanged;
            // 
            // txtName
            // 
            txtName.Location = new Point(251, 148);
            txtName.Name = "txtName";
            txtName.Size = new Size(295, 31);
            txtName.TabIndex = 1;
            txtName.TextChanged += InputChanged;
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Items.AddRange(new object[] { "Food", "Beverage", "Household", "Stationery", "Misc" });
            cmbCategory.Location = new Point(209, 355);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(182, 33);
            cmbCategory.TabIndex = 2;
            cmbCategory.SelectedIndexChanged += InputChanged;
            // 
            // nudQuantity
            // 
            nudQuantity.Location = new Point(436, 355);
            nudQuantity.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudQuantity.Name = "nudQuantity";
            nudQuantity.Size = new Size(180, 31);
            nudQuantity.TabIndex = 3;
            nudQuantity.ValueChanged += InputChanged;
            // 
            // btnAddProduct
            // 
            btnAddProduct.BackColor = SystemColors.MenuHighlight;
            btnAddProduct.ForeColor = SystemColors.ButtonFace;
            btnAddProduct.Location = new Point(419, 202);
            btnAddProduct.Name = "btnAddProduct";
            btnAddProduct.Size = new Size(197, 34);
            btnAddProduct.TabIndex = 4;
            btnAddProduct.Text = "Add Product";
            btnAddProduct.UseVisualStyleBackColor = false;
            btnAddProduct.Click += btnAddProduct_Click;
            // 
            // btnUpdateStock
            // 
            btnUpdateStock.BackColor = SystemColors.MenuHighlight;
            btnUpdateStock.ForeColor = SystemColors.ButtonFace;
            btnUpdateStock.Location = new Point(209, 202);
            btnUpdateStock.Name = "btnUpdateStock";
            btnUpdateStock.Size = new Size(182, 34);
            btnUpdateStock.TabIndex = 5;
            btnUpdateStock.Text = "Update Stock";
            btnUpdateStock.UseVisualStyleBackColor = false;
            btnUpdateStock.Click += btnUpdateStock_Click;
            // 
            // btnRemoveSelected
            // 
            btnRemoveSelected.BackColor = SystemColors.Desktop;
            btnRemoveSelected.ForeColor = SystemColors.ButtonFace;
            btnRemoveSelected.Location = new Point(209, 260);
            btnRemoveSelected.Name = "btnRemoveSelected";
            btnRemoveSelected.Size = new Size(182, 34);
            btnRemoveSelected.TabIndex = 6;
            btnRemoveSelected.Text = "Remove Selected";
            btnRemoveSelected.UseVisualStyleBackColor = false;
            btnRemoveSelected.Click += btnRemoveSelected_Click;
            // 
            // btnClearAll
            // 
            btnClearAll.BackColor = SystemColors.Desktop;
            btnClearAll.ForeColor = SystemColors.ButtonFace;
            btnClearAll.Location = new Point(419, 260);
            btnClearAll.Name = "btnClearAll";
            btnClearAll.Size = new Size(197, 34);
            btnClearAll.TabIndex = 7;
            btnClearAll.Text = "Clear All";
            btnClearAll.UseVisualStyleBackColor = false;
            btnClearAll.Click += btnClearAll_Click;
            // 
            // chkConfirmDelete
            // 
            chkConfirmDelete.AutoSize = true;
            chkConfirmDelete.Location = new Point(303, 309);
            chkConfirmDelete.Name = "chkConfirmDelete";
            chkConfirmDelete.Size = new Size(228, 29);
            chkConfirmDelete.TabIndex = 8;
            chkConfirmDelete.Text = "Confirm before deletion";
            chkConfirmDelete.UseVisualStyleBackColor = true;
            // 
            // cmbFilterCategory
            // 
            cmbFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterCategory.FormattingEnabled = true;
            cmbFilterCategory.Items.AddRange(new object[] { "All", "Food", "Beverage", "Household", "Stationery", "Misc" });
            cmbFilterCategory.Location = new Point(918, 204);
            cmbFilterCategory.Name = "cmbFilterCategory";
            cmbFilterCategory.Size = new Size(182, 33);
            cmbFilterCategory.TabIndex = 9;
            cmbFilterCategory.SelectedIndexChanged += FilterInputChanged;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(841, 86);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search by SKU/Name";
            txtSearch.Size = new Size(364, 31);
            txtSearch.TabIndex = 10;
            txtSearch.TextChanged += FilterInputChanged;
            // 
            // btnApplyFilter
            // 
            btnApplyFilter.BackColor = SystemColors.MenuHighlight;
            btnApplyFilter.ForeColor = SystemColors.ButtonFace;
            btnApplyFilter.Location = new Point(1032, 148);
            btnApplyFilter.Name = "btnApplyFilter";
            btnApplyFilter.Size = new Size(173, 34);
            btnApplyFilter.TabIndex = 11;
            btnApplyFilter.Text = "Apply Filter";
            btnApplyFilter.UseVisualStyleBackColor = false;
            btnApplyFilter.Click += btnApplyFilter_Click;
            // 
            // btnResetFilter
            // 
            btnResetFilter.BackColor = SystemColors.Desktop;
            btnResetFilter.ForeColor = SystemColors.ButtonFace;
            btnResetFilter.Location = new Point(841, 148);
            btnResetFilter.Name = "btnResetFilter";
            btnResetFilter.Size = new Size(173, 34);
            btnResetFilter.TabIndex = 12;
            btnResetFilter.Text = "Reset Filter";
            btnResetFilter.UseVisualStyleBackColor = false;
            btnResetFilter.Click += btnResetFilter_Click;
            // 
            // dgInventory
            // 
            dgInventory.AllowUserToAddRows = false;
            dgInventory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgInventory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgInventory.Columns.AddRange(new DataGridViewColumn[] { colSKU, colName, colCategory, colQuantity });
            dgInventory.Location = new Point(663, 433);
            dgInventory.MultiSelect = false;
            dgInventory.Name = "dgInventory";
            dgInventory.ReadOnly = true;
            dgInventory.RowHeadersWidth = 62;
            dgInventory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgInventory.Size = new Size(675, 225);
            dgInventory.TabIndex = 13;
            dgInventory.SelectionChanged += dgInventory_SelectionChanged;
            // 
            // colSKU
            // 
            colSKU.HeaderText = "SKU";
            colSKU.MinimumWidth = 8;
            colSKU.Name = "colSKU";
            colSKU.ReadOnly = true;
            // 
            // colName
            // 
            colName.HeaderText = "Name";
            colName.MinimumWidth = 8;
            colName.Name = "colName";
            colName.ReadOnly = true;
            // 
            // colCategory
            // 
            colCategory.HeaderText = "Category";
            colCategory.MinimumWidth = 8;
            colCategory.Name = "colCategory";
            colCategory.ReadOnly = true;
            // 
            // colQuantity
            // 
            colQuantity.HeaderText = "Quantity";
            colQuantity.MinimumWidth = 8;
            colQuantity.Name = "colQuantity";
            colQuantity.ReadOnly = true;
            // 
            // lblTotalQty
            // 
            lblTotalQty.AutoSize = true;
            lblTotalQty.ForeColor = Color.DarkGreen;
            lblTotalQty.Location = new Point(663, 676);
            lblTotalQty.Name = "lblTotalQty";
            lblTotalQty.Size = new Size(141, 25);
            lblTotalQty.TabIndex = 14;
            lblTotalQty.Text = "Total Quantity: 0";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.ForeColor = Color.DarkGreen;
            lblStatus.Location = new Point(1145, 676);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(60, 25);
            lblStatus.TabIndex = 15;
            lblStatus.Text = "Ready";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1691, 773);
            Controls.Add(lblStatus);
            Controls.Add(lblTotalQty);
            Controls.Add(dgInventory);
            Controls.Add(btnResetFilter);
            Controls.Add(btnApplyFilter);
            Controls.Add(txtSearch);
            Controls.Add(cmbFilterCategory);
            Controls.Add(chkConfirmDelete);
            Controls.Add(btnClearAll);
            Controls.Add(btnRemoveSelected);
            Controls.Add(btnUpdateStock);
            Controls.Add(btnAddProduct);
            Controls.Add(nudQuantity);
            Controls.Add(cmbCategory);
            Controls.Add(txtName);
            Controls.Add(txtSKU);
            Name = "Form1";
            Text = "Inventory Manager System";
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgInventory).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtSKU;
        private TextBox txtName;
        private ComboBox cmbCategory;
        private NumericUpDown nudQuantity;
        private Button btnAddProduct;
        private Button btnUpdateStock;
        private Button btnRemoveSelected;
        private Button btnClearAll;
        private CheckBox chkConfirmDelete;
        private ComboBox cmbFilterCategory;
        private TextBox txtSearch;
        private Button btnApplyFilter;
        private Button btnResetFilter;
        private DataGridView dgInventory;
        private DataGridViewTextBoxColumn colSKU;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colCategory;
        private DataGridViewTextBoxColumn colQuantity;
        private Label lblTotalQty;
        private Label lblStatus;
    }
}
