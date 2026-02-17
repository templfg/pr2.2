using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using pr2._2.DB;

namespace pr2._2
{
    public partial class Form2 : Form
    {
        private Product _product;

        public Form2( Product product )
        {
            InitializeComponent();
            _product = product;
            LoadData();
        }

        private void LoadData()
        {
            textBoxName.Text = _product.Title;
            textBoxPrice.Text = _product.Cost.ToString();
            textBoxProducer.Text = _product.Manufacturer.Name;
            textBoxDescription.Text = _product.Description;
            checkBox1.Checked = _product.IsActive;
            try
            {
                pictureBox1.Image = Image.FromFile(_product.MainImagePath);
            }
            catch
            {
                pictureBox1.Image = pr2._2.Properties.Resources.beauty_logo;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
