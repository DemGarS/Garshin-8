using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Garshin_8.DataModel;

namespace Garshin_8.CustomElements
{
    public partial class PanelControls : UserControl
    {
        public PanelControls()
        {
            InitializeComponent();
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
        public void PanelControls_Load()
        {
            Model1 model1 = new Model1();
            model1.Product.ToList().ForEach(x =>
            flowLayoutPanel1.Controls.Add(
                new ProductControl(x)));
        }
    }
}
