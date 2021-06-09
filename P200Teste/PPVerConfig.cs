using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace XMLData
{
    public partial class PPVerConfig : Form
    {
        PPVersion PPVerObj = new PPVersion();

        public PPVerConfig()
        {
            InitializeComponent();
        }

        private void PPVerConfig_Load_1(object sender, EventArgs e)
        {
            PPVerObj.readConfig();

            textBox1.Text = PPVerObj.Vendor;
            textBox2.Text = PPVerObj.Model;
            textBox3.Text = PPVerObj.Firmware;
            textBox4.Text = PPVerObj.specABECS;
            textBox5.Text = PPVerObj.appVersion;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length != 20)
            {
                MessageBox.Show("Fabricante = 20 caracteres.", "Tamanho inválido!");
                return;
            }
            PPVerObj.Vendor = textBox1.Text;

            if (textBox2.Text.Length != 20)
            {
                MessageBox.Show("Modelo = 20 caracteres.", "Tamanho inválido!");
                return;
            }
            PPVerObj.Model = textBox2.Text;

            if (textBox3.Text.Length != 20)
            {
                MessageBox.Show("Firmware = 20 caracteres.", "Tamanho inválido!");
                return;
            }
            PPVerObj.Firmware = textBox3.Text;

            if (textBox4.Text.Length != 4)
            {
                MessageBox.Show("Spec ABECS = 4 caracteres.", "Tamanho inválido!");
                return;
            }
            PPVerObj.specABECS = textBox4.Text;

            if (textBox5.Text.Length != 13)
            {
                MessageBox.Show("Versão App = 13 caracteres.", "Tamanho inválido!");
                return;
            }
            PPVerObj.appVersion = textBox5.Text;

            PPVerObj.writeConfig();

            MessageBox.Show("Versão salva!");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
