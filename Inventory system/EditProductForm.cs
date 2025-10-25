using System;
using System.Linq;
using System.Windows.Forms;

namespace Inventory_system
{
    public partial class EditProductForm : Form
    {
        private readonly InventoryService _service;
        private readonly int _productId;
        private TextBox txtName;
        private TextBox txtDescription;
        private NumericUpDown numPrice;
        private ComboBox cmbSupplier;
        private NumericUpDown numMinStock;

        public EditProductForm(InventoryService service, int productId)
        {
            _service = service;
            _productId = productId;
            InitializeComponent();
            LoadProduct();
        }

        private void InitializeComponent()
        {
            this.Text = "Edit Product";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Width = 420;
            this.Height = 300;

            var lblName = new Label { Text = "Name:", Left = 10, Top = 20, Width = 100 };
            txtName = new TextBox { Left = 120, Top = 18, Width = 260 };

            var lblDesc = new Label { Text = "Description:", Left = 10, Top = 55, Width = 100 };
            txtDescription = new TextBox { Left = 120, Top = 53, Width = 260 };

            var lblPrice = new Label { Text = "Price:", Left = 10, Top = 90, Width = 100 };
            numPrice = new NumericUpDown { Left = 120, Top = 88, Width = 120, Minimum = 0, Maximum = 100000, DecimalPlaces = 2, Increment = 0.1M };

            var lblSupplier = new Label { Text = "Supplier:", Left = 10, Top = 125, Width = 100 };
            cmbSupplier = new ComboBox { Left = 120, Top = 123, Width = 260, DropDownStyle = ComboBoxStyle.DropDownList };

            var lblMin = new Label { Text = "Min Stock:", Left = 10, Top = 160, Width = 100 };
            numMinStock = new NumericUpDown { Left = 120, Top = 158, Width = 120, Minimum = 0, Maximum = 100000, Value = 1 };

            var btnOk = new Button { Text = "Save", Left = 200, Top = 200, Width = 80 };
            var btnCancel = new Button { Text = "Cancel", Left = 290, Top = 200, Width = 80 };

            btnOk.Click += BtnOk_Click;
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            this.Controls.AddRange(new Control[] { lblName, txtName, lblDesc, txtDescription, lblPrice, numPrice, lblSupplier, cmbSupplier, lblMin, numMinStock, btnOk, btnCancel });

            LoadSuppliers();
        }

        private void LoadSuppliers()
        {
            var suppliers = _service.GetAllSuppliers();
            cmbSupplier.Items.Clear();
            cmbSupplier.Items.Add(new Supplier { SupplierID = 0, SupplierName = "(None)" });
            foreach (var s in suppliers)
                cmbSupplier.Items.Add(s);
            cmbSupplier.DisplayMember = "SupplierName";
            cmbSupplier.ValueMember = "SupplierID";
            cmbSupplier.SelectedIndex = 0;
        }

        private void LoadProduct()
        {
            var product = _service.GetProduct(_productId);
            if (product == null)
            {
                MessageBox.Show("Product not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.DialogResult = DialogResult.Cancel;
                return;
            }

            txtName.Text = product.Name;
            txtDescription.Text = product.Description;
            numPrice.Value = product.Price;
            numMinStock.Value = product.MinStockLevel;

            // select supplier
            for (int i = 0; i < cmbSupplier.Items.Count; i++)
            {
                if ((cmbSupplier.Items[i] as Supplier)?.SupplierID == product.SupplierID)
                {
                    cmbSupplier.SelectedIndex = i;
                    break;
                }
            }
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Product name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var supplier = cmbSupplier.SelectedItem as Supplier;
            var product = new Product
            {
                ProductID = _productId,
                Name = txtName.Text.Trim(),
                Description = txtDescription.Text.Trim(),
                Price = numPrice.Value,
                SupplierID = supplier?.SupplierID ?? 0,
                MinStockLevel = (int)numMinStock.Value,
            };

            try
            {
                _service.UpdateProduct(product);
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}