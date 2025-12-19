using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using LR1_UserContron_Gorevoy.FolderModel;

namespace LR1_UserContron_Gorevoy
{
    public partial class UserControlName : UserControl
    {
        public UserControlName() // Горевой Степан 46ИС
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void UserControlName_Load(object sender, EventArgs e)
        {

        }
        public void Fill(Table_Motorbike Motorbike)
        {
            labelIDData.Text = Motorbike.ID.ToString();
            labelModelData.Text = Motorbike.Model;
            labelBrandData.Text = Motorbike.Brand;
            labelPriceData.Text = Motorbike.Price.ToString();
            labelHorcepowerData.Text = Motorbike.Horcepower.ToString();
            labelMileageData.Text = Motorbike.Mileage.ToString();
            pictureBox1.Image = Image.FromFile($@"Pictures\{Motorbike.Picture}");

        }
    }
}
