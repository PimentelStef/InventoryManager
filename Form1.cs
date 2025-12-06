using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace InventoryManager
{
    public partial class Form1 : Form
    {
        private readonly List<Product> _catalog = new();

        public Form1()
        {
            InitializeComponent();

            btnAddProduct.Enabled = false;
            btnUpdateStock.Enabled = false;
            btnApplyFilter.Enabled = false;

            cmbFilterCategory.SelectedIndex = 0;
            lblStatus.Text = "Ready";
        }

        private void RenderInventory(IEnumerable<Product>? source = null)
        {
            dgInventory.Rows.Clear();

            var list = source ?? _catalog;

            foreach (var p in list)
            {
                dgInventory.Rows.Add(p.SKU, p.Name, p.Category, p.Quantity);
            }
        }

        private void UpdateTotalQuantity()
        {
            int total = _catalog.Sum(p => p.Quantity);
            lblTotalQty.Text = $"Total Quantity: {total}";
        }

        private void ClearInputs()
        {
            txtSKU.Clear();
            txtName.Clear();
            cmbCategory.SelectedIndex = -1;
            nudQuantity.Value = 0;
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSKU.Text) ||
                string.IsNullOrWhiteSpace(txtName.Text) ||
                cmbCategory.SelectedIndex == -1 ||
                nudQuantity.Value < 0)
            {
                lblStatus.Text = "Invalid input! Please complete all fields";
                return;
            }

            string sku = txtSKU.Text.Trim();

            if (_catalog.Any(p => p.SKU.Equals(sku, StringComparison.OrdinalIgnoreCase)))
            {
                lblStatus.Text = "Duplicate SKU not allowed!";
                MessageBox.Show("This SKU already exists!", "Duplicate SKU",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Product product = new Product
            {
                SKU = sku,
                Name = txtName.Text.Trim(),
                Category = cmbCategory.SelectedItem.ToString()!,
                Quantity = (int)nudQuantity.Value
            };

            _catalog.Add(product);
            RenderInventory();
            UpdateTotalQuantity();
            ClearInputs();

            lblStatus.Text = "Product added successfully!";
        }

        private void btnUpdateStock_Click(object sender, EventArgs e)
        {
            string sku = txtSKU.Text.Trim();

            var product = _catalog.FirstOrDefault(p =>
                p.SKU.Equals(sku, StringComparison.OrdinalIgnoreCase));

            if (product == null)
            {
                lblStatus.Text = "Product not found!";
                MessageBox.Show("SKU not found!", "Update Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            product.Quantity = (int)nudQuantity.Value;

            RenderInventory();
            UpdateTotalQuantity();

            lblStatus.Text = "Stock updated successfully!";
        }

        private void btnRemoveSelected_Click(object sender, EventArgs e)
        {
            if (dgInventory.SelectedRows.Count == 0)
            {
                lblStatus.Text = "No item selected!";
                return;
            }

            if (chkConfirmDelete.Checked)
            {
                var result = MessageBox.Show(
                    "Are you sure you want to delete the selected item?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result != DialogResult.Yes)
                    return;
            }

            foreach (DataGridViewRow row in dgInventory.SelectedRows)
            {
                string sku = row.Cells[0].Value.ToString();
                var product = _catalog.FirstOrDefault(p => p.SKU == sku);
                if (product != null)
                    _catalog.Remove(product);
            }

            RenderInventory();
            UpdateTotalQuantity();

            lblStatus.Text = "Product removed!";
        }

        private void btnClearAll_Click(object sender, EventArgs e)
        {
            if (_catalog.Count == 0)
                return;

            var result = MessageBox.Show(
                "Clear all inventory items?",
                "Confirm Clear",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            _catalog.Clear();
            RenderInventory();
            UpdateTotalQuantity();

            lblStatus.Text = "All products cleared!";
        }

        private void btnApplyFilter_Click(object sender, EventArgs e)
        {
            string category = cmbFilterCategory.SelectedItem.ToString()!;
            string search = txtSearch.Text.Trim().ToLower();

            var filtered = _catalog.Where(p =>
                (category == "All" || p.Category == category) &&
                (p.SKU.ToLower().Contains(search) || p.Name.ToLower().Contains(search))
            ).ToList();

            RenderInventory(filtered);

            lblStatus.Text = filtered.Count == 0 ? "No matching results!" : "Filter applied!";
        }

        private void btnResetFilter_Click(object sender, EventArgs e)
        {
            cmbFilterCategory.SelectedIndex = 0;
            txtSearch.Clear();

            RenderInventory();
            lblStatus.Text = "Filter reset!";

            btnApplyFilter.Enabled = false;
        }

        private void dgInventory_SelectionChanged(object sender, EventArgs e)
        {
            if (dgInventory.SelectedRows.Count == 0)
                return;

            var row = dgInventory.SelectedRows[0];

            lblStatus.Text =
                $"{row.Cells[0].Value} | {row.Cells[1].Value} | {row.Cells[2].Value} | Qty: {row.Cells[3].Value}";
        }

        private void InputChanged(object sender, EventArgs e)
        {
            bool valid =
                !string.IsNullOrWhiteSpace(txtSKU.Text) &&
                !string.IsNullOrWhiteSpace(txtName.Text) &&
                cmbCategory.SelectedIndex != -1 &&
                nudQuantity.Value >= 0;

            btnAddProduct.Enabled = valid;
            btnUpdateStock.Enabled = !string.IsNullOrWhiteSpace(txtSKU.Text);
        }
        private void FilterInputChanged(object sender, EventArgs e)
        {
            bool hasCategoryFilter = cmbFilterCategory.SelectedIndex > 0;
            bool hasSearchText = !string.IsNullOrWhiteSpace(txtSearch.Text);

            btnApplyFilter.Enabled = hasCategoryFilter || hasSearchText;

            if (hasCategoryFilter || hasSearchText)
                lblStatus.Text = "Ready";
        }
    }
}