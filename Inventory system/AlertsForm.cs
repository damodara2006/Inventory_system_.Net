using System;
using System.Linq;
using System.Windows.Forms;

namespace Inventory_system
{
    public partial class AlertsForm : Form
    {
        private readonly InventoryService _service;
        private ListBox lst;

        public AlertsForm(InventoryService service)
        {
            _service = service;
            InitializeComponent();
            LoadAlerts();
        }

        private void InitializeComponent()
        {
            this.Text = "Alerts";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Width = 400;
            this.Height = 300;

            lst = new ListBox { Dock = DockStyle.Fill };
            this.Controls.Add(lst);
        }

        private void LoadAlerts()
        {
            var alerts = _service.GetAlerts();
            lst.Items.Clear();
            foreach (var a in alerts)
                lst.Items.Add(a.Message);
        }
    }
}