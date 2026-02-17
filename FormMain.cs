using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;
using pr2._2.DB;

namespace pr2._2
{
    public partial class FormMain : Form
    {
        private enum SvipeType
        {
            Left,
            Right
        }

        private Model1 model = new Model1();
        private List<Product> products = new List<Product>();
        private int SvipeId;

        public FormMain()
        {
            InitializeComponent();
        }

        private void LoadProducts()
        {
            products.Clear();
            SvipeId = 0;
            products = model.Product.ToList();
        }

        private void SetTe

        private void buttonLeft_Click(object sender, EventArgs e)
        {

        }

        private void buttonLeftx2_Click(object sender, EventArgs e)
        {

        }

        private void buttonRight_Click(object sender, EventArgs e)
        {

        }

        private void buttonRightx2_Click(object sender, EventArgs e)
        {

        }
    }
}
