using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace excepcioness
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnDolar_Click(object sender, EventArgs e)
        {
            try
            {
                int num = Convert.ToInt32(txbCambio.Text);
                MessageBox.Show("Tienes: " + (num / 20).ToString() + " Dolares");
                txbCambio.Text = "";
            }
            catch (Exception ex)
            {
                txbCambio.Text = "";
                MessageBox.Show("Error" + ex.Message);
            }
        }

        private void btnbolivares_Click(object sender, EventArgs e)
        {
            try
            {

                int num = Convert.ToInt32(txbCambio.Text);
                MessageBox.Show("Tienes: " + (num * 9.78).ToString() + " Bolivares");
                txbCambio.Text = "";
            }
            catch (Exception ex)
            {
                txbCambio.Text = "";
                MessageBox.Show("Error" + ex.Message);
            }
        }

        private void btnYens_Click(object sender, EventArgs e)
        {
            try
            {
                int num = Convert.ToInt32(txbCambio.Text);
                MessageBox.Show("Tienes: " + (num * 8.02).ToString() + " Yenes");
                txbCambio.Text = "";
            }
            catch (Exception ex)
            {
                txbCambio.Text = "";
                MessageBox.Show("Error" + ex.Message);
            }
        }

        private void btnEuro_Click(object sender, EventArgs e)
        {
            try
            {
                int num = Convert.ToInt32(txbCambio.Text); 
                MessageBox.Show("Tienes: " + (num * 0.047).ToString() + " Euros");
                txbCambio.Text = "";
            }
            catch (Exception ex)
            {
                txbCambio.Text = "";
                MessageBox.Show("Error"+ ex.Message );
                throw;
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
