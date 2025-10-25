using System;
using System.Linq;
using System.Windows.Forms;

namespace Inventory_system
{
    public partial class SuppliersForm : Form
    {
        private readonly InventoryService _service;
        private DataGridView dgv;

        public SuppliersForm(InventoryService service)
        {
            _service = service;
            InitializeComponent();
            LoadSuppliers();
        }

        private void InitializeComponent()
        {
            this.Text = "Suppliers";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Width = 600;
            this.Height = 400;

            dgv = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            this.Controls.Add(dgv);
        }

        private void LoadSuppliers()
        {
            dgv.DataSource = _service.GetAllSuppliers();
        }
    }
}