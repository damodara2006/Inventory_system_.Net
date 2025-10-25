using System;
using System.Linq;
using System.Windows.Forms;

namespace Inventory_system
{
    public partial class AddProductForm : Form
    {
        private readonly InventoryService _service;
        private TextBox txtName;
        private TextBox txtDescription;
        private NumericUpDown numQuantity;
        private NumericUpDown numPrice;
        private ComboBox cmbSupplier;
        private NumericUpDown numMinStock;

        public AddProductForm(InventoryService service)
        {
            _service = service;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Add Product";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Width = 420;
            this.Height = 300;

            var lblName = new Label { Text = "Name:", Left = 10, Top = 20, Width = 100 };
            txtName = new TextBox { Left = 120, Top = 18, Width = 260 };

            var lblDesc = new Label { Text = "Description:", Left = 10, Top = 55, Width = 100 };
            txtDescription = new TextBox { Left = 120, Top = 53, Width = 260 };

            var lblQty = new Label { Text = "Quantity:", Left = 10, Top = 90, Width = 100 };
            numQuantity = new NumericUpDown { Left = 120, Top = 88, Width = 120, Minimum = 0, Maximum = 100000, Value = 0 };

            var lblPrice = new Label { Text = "Price:", Left = 10, Top = 125, Width = 100 };
            numPrice = new NumericUpDown { Left = 120, Top = 123, Width = 120, Minimum = 0, Maximum = 100000, DecimalPlaces = 2, Increment = 0.1M };

            var lblSupplier = new Label { Text = "Supplier:", Left = 10, Top = 160, Width = 100 };
            cmbSupplier = new ComboBox { Left = 120, Top = 158, Width = 260, DropDownStyle = ComboBoxStyle.DropDownList };

            var lblMin = new Label { Text = "Min Stock:", Left = 10, Top = 195, Width = 100 };
            numMinStock = new NumericUpDown { Left = 120, Top = 193, Width = 120, Minimum = 0, Maximum = 100000, Value = 1 };

            var btnOk = new Button { Text = "Save", Left = 200, Top = 230, Width = 80 };
            var btnCancel = new Button { Text = "Cancel", Left = 290, Top = 230, Width = 80 };

            btnOk.Click += BtnOk_Click;
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            this.Controls.AddRange(new Control[] { lblName, txtName, lblDesc, txtDescription, lblQty, numQuantity, lblPrice, numPrice, lblSupplier, cmbSupplier, lblMin, numMinStock, btnOk, btnCancel });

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
                Name = txtName.Text.Trim(),
                Description = txtDescription.Text.Trim(),
                Quantity = (int)numQuantity.Value,
                Price = numPrice.Value,
                SupplierID = supplier?.SupplierID ?? 0,
                MinStockLevel = (int)numMinStock.Value,
            };

            try
            {
                _service.AddProduct(product);
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}