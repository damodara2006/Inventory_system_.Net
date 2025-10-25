using System;
using System.Windows.Forms;

namespace Inventory_system
{
    public partial class TransactionsForm : Form
    {
        private readonly InventoryService _service;
        private DataGridView dgv;

        public TransactionsForm(InventoryService service)
        {
            _service = service;
            InitializeComponent();
            LoadTransactions();
        }

        private void InitializeComponent()
        {
            this.Text = "Transactions";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Width = 800;
            this.Height = 500;

            dgv = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            this.Controls.Add(dgv);
        }

        private void LoadTransactions()
        {
            var list = _service.GetTransactionHistory();
            dgv.DataSource = list;
        }
    }
}