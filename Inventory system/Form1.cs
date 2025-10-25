using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Inventory_system
{
    public partial class Form1 : Form
    {
        private InventoryService _inventoryService;
        private string _connectionString = "Server=.;Database=InventoryDB;Integrated Security=true;";

        public Form1()
        {
            InitializeComponent();
            _inventoryService = new InventoryService(_connectionString);
            _inventoryService.StockChanged += InventoryService_StockChanged;
            dgvProducts.CellDoubleClick += DgvProducts_CellDoubleClick;
        }

        private void InventoryService_StockChanged(object sender, EventArgs e)
        {
            // Refresh UI when stock changes
            if (this.InvokeRequired)
            {
                this.BeginInvoke((Action)(() => { LoadProducts(); CheckAlerts(); }));
            }
            else
            {
                LoadProducts();
                CheckAlerts();
            }
        }

        private void DgvProducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var productId = (int)dgvProducts.Rows[e.RowIndex].Cells["ProductID"].Value;
                var editForm = new EditProductForm(_inventoryService, productId);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadProducts();
                    CheckAlerts();
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadProducts();
            CheckAlerts();
        }

        private void LoadProducts()
        {
            try
            {
                var products = _inventoryService.GetAllProducts();
                dgvProducts.DataSource = products;
                FormatProductsGrid();
                UpdateStatusBar();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading products: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatProductsGrid()
        {
            if (dgvProducts.Columns.Count > 0)
            {
                if (dgvProducts.Columns.Contains("ProductID")) dgvProducts.Columns["ProductID"].HeaderText = "ID";
                if (dgvProducts.Columns.Contains("Name")) dgvProducts.Columns["Name"].HeaderText = "Product Name";
                if (dgvProducts.Columns.Contains("Quantity")) dgvProducts.Columns["Quantity"].HeaderText = "Qty";
                if (dgvProducts.Columns.Contains("Price")) dgvProducts.Columns["Price"].HeaderText = "Price";
                if (dgvProducts.Columns.Contains("SupplierName")) dgvProducts.Columns["SupplierName"].HeaderText = "Supplier";
                if (dgvProducts.Columns.Contains("MinStockLevel")) dgvProducts.Columns["MinStockLevel"].HeaderText = "Min Stock";
                if (dgvProducts.Columns.Contains("StockStatus")) dgvProducts.Columns["StockStatus"].HeaderText = "Status";

                // Hide unnecessary columns safely
                var hideCols = new[] { "Description", "SupplierID", "IsActive", "CreatedDate", "IsLowStock" };
                foreach (var c in hideCols)
                    if (dgvProducts.Columns.Contains(c)) dgvProducts.Columns[c].Visible = false;

                // Format price
                if (dgvProducts.Columns.Contains("Price"))
                    dgvProducts.Columns["Price"].DefaultCellStyle.Format = "C2";

                dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        private void UpdateStatusBar()
        {
            var products = _inventoryService.GetAllProducts();
            var totalProducts = products.Count;
            var lowStockCount = products.Count(p => p.IsLowStock);
            var outOfStockCount = products.Count(p => p.Quantity == 0);

            lblStatus.Text = $"Total Products: {totalProducts} | Low Stock: {lowStockCount} | Out of Stock: {outOfStockCount}";
        }

        private void CheckAlerts()
        {
            var alerts = _inventoryService.GetAlerts();
            if (alerts.Any())
            {
                btnAlerts.Text = $"Alerts ({alerts.Count})";
                btnAlerts.BackColor = Color.Orange;

                // Show alert notification
                if (alerts.Count > 0)
                {
                    string alertMessage = string.Join("\n", alerts.Take(3).Select(a => a.Message));
                    if (alerts.Count > 3)
                        alertMessage += $"\n... and {alerts.Count - 3} more alerts";

                    toolTip1.SetToolTip(btnAlerts, alertMessage);
                }
            }
            else
            {
                btnAlerts.Text = "Alerts";
                btnAlerts.BackColor = SystemColors.Control;
                toolTip1.SetToolTip(btnAlerts, string.Empty);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadProducts();
            CheckAlerts();
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            var addForm = new AddProductForm(_inventoryService);
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                LoadProducts();
                CheckAlerts();
            }
        }

        private void btnEditProduct_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow != null)
            {
                var productId = (int)dgvProducts.CurrentRow.Cells["ProductID"].Value;
                var editForm = new EditProductForm(_inventoryService, productId);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadProducts();
                    CheckAlerts();
                }
            }
            else
            {
                MessageBox.Show("Please select a product to edit.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnReceiveStock_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow != null)
            {
                var productId = (int)dgvProducts.CurrentRow.Cells["ProductID"].Value;
                var productName = dgvProducts.CurrentRow.Cells["Name"].Value.ToString();
                var stockForm = new StockTransactionForm(_inventoryService, productId, productName, "IN");
                if (stockForm.ShowDialog() == DialogResult.OK)
                {
                    LoadProducts();
                    CheckAlerts();
                }
            }
            else
            {
                MessageBox.Show("Please select a product to receive stock.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSellProduct_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow != null)
            {
                var productId = (int)dgvProducts.CurrentRow.Cells["ProductID"].Value;
                var productName = dgvProducts.CurrentRow.Cells["Name"].Value.ToString();
                var stockForm = new StockTransactionForm(_inventoryService, productId, productName, "OUT");
                if (stockForm.ShowDialog() == DialogResult.OK)
                {
                    LoadProducts();
                    CheckAlerts();
                }
            }
            else
            {
                MessageBox.Show("Please select a product to sell.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnViewTransactions_Click(object sender, EventArgs e)
        {
            var transactionsForm = new TransactionsForm(_inventoryService);
            transactionsForm.ShowDialog();
        }

        private void btnAlerts_Click(object sender, EventArgs e)
        {
            var alertsForm = new AlertsForm(_inventoryService);
            alertsForm.ShowDialog();
            LoadProducts();
            CheckAlerts();
        }

        private void dgvProducts_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvProducts.Rows[e.RowIndex].DataBoundItem is Product product)
            {
                if (product.Quantity == 0)
                {
                    dgvProducts.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightCoral;
                }
                else if (product.IsLowStock)
                {
                    dgvProducts.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightYellow;
                }
                else
                {
                    dgvProducts.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightGreen;
                }
            }
        }

        private void btnSuppliers_Click(object sender, EventArgs e)
        {
            var suppliersForm = new SuppliersForm(_inventoryService);
            suppliersForm.ShowDialog();
            LoadProducts(); // Refresh in case suppliers were added
        }
    }
}