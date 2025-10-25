using System;
using System.Windows.Forms;

namespace Inventory_system
{
    public partial class StockTransactionForm : Form
    {
        private readonly InventoryService _service;
        private readonly int _productId;
        private readonly string _type;
        private NumericUpDown numQuantity;
        private TextBox txtReference;
        private TextBox txtNotes;

        public StockTransactionForm(InventoryService service, int productId, string productName, string type)
        {
            _service = service;
            _productId = productId;
            _type = type;
            InitializeComponent(productName);
        }

        private void InitializeComponent(string productName)
        {
            this.Text = _type == "IN" ? $"Receive Stock - {productName}" : $"Sell Product - {productName}";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Width = 420;
            this.Height = 260;

            var lblQty = new Label { Text = "Quantity:", Left = 10, Top = 20, Width = 100 };
            numQuantity = new NumericUpDown { Left = 120, Top = 18, Width = 120, Minimum = 1, Maximum = 100000, Value = 1 };

            var lblRef = new Label { Text = "Reference:", Left = 10, Top = 55, Width = 100 };
            txtReference = new TextBox { Left = 120, Top = 53, Width = 260 };

            var lblNotes = new Label { Text = "Notes:", Left = 10, Top = 90, Width = 100 };
            txtNotes = new TextBox { Left = 120, Top = 88, Width = 260 };

            var btnOk = new Button { Text = "Save", Left = 200, Top = 140, Width = 80 };
            var btnCancel = new Button { Text = "Cancel", Left = 290, Top = 140, Width = 80 };

            btnOk.Click += BtnOk_Click;
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            this.Controls.AddRange(new Control[] { lblQty, numQuantity, lblRef, txtReference, lblNotes, txtNotes, btnOk, btnCancel });
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            var qty = (int)numQuantity.Value;
            var reference = string.IsNullOrWhiteSpace(txtReference.Text) ? null : txtReference.Text.Trim();
            var notes = string.IsNullOrWhiteSpace(txtNotes.Text) ? null : txtNotes.Text.Trim();

            try
            {
                bool result = _type == "IN" ? _service.ReceiveStock(_productId, qty, reference, notes) : _service.SellProduct(_productId, qty, reference, notes);
                if (!result)
                {
                    MessageBox.Show("Operation failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error processing transaction: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}