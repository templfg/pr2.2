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
    public partial class UserControl1 : UserControl
    {
        private Product _product;
        private Model1 _model = new Model1();

        public UserControl1(Product product)
        {
            InitializeComponent();
            Fill(product);
        }

        public void Fill( Product product )
        {
            _product = product;
            labelName.Text = _product.Title;
            labelPrice.Text = $"Стоимость: {_product.Cost} руб.";
            try
            {
                pictureBox1.Image = Image.FromFile(_product.MainImagePath);
            }
            catch
            {
                pictureBox1.Image = pr2._2.Properties.Resources.beauty_logo;
            }
            BackColor = _product.IsActive ? Color.White : Color.LightGray;
        }

        private void Delete()
        {
            DialogResult dr = MessageBox.Show(
                $"Вы действительно хотите удалить товар с ID {_product.ID}",
                "Сообщение", MessageBoxButtons.YesNo);

            if (dr == DialogResult.Yes)
            {
                try
                {
                    _model.Product.Remove(
                        _model.Product.First(x => x.ID == _product.ID));
                    _model.SaveChanges();
                    this.Dispose();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        public void Clicked(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Form2 f = new Form2(_product);
                f.ShowDialog();
            }
            else if (e.Button == MouseButtons.Right)
            {
                Delete();
            }
        }

        private void UserControl1_MouseClick(object sender, MouseEventArgs e)
        {
            Clicked(e);
        }
    }
}
