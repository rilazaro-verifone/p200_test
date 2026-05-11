using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace XMLData
{
    public partial class uartConfigForm : Form
    {
        UARTComm UARTObj = new UARTComm();

        public uartConfigForm()
        {
            InitializeComponent();
        }

        private void uartConfigForm_Load(object sender, EventArgs e)
        {
            UARTObj.readConfig();

            comboPort.Text = UARTObj.strCOM;
            comboBaud.Text = UARTObj.strBaudRate;
            comboDBits.Text = UARTObj.strDataBits;
            comboParity.Text = UARTObj.strParity;
            comboStopB.Text = UARTObj.strStopBits;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            UARTObj.strCOM = comboPort.Text;
            UARTObj.strBaudRate = comboBaud.Text;
            UARTObj.strDataBits = comboDBits.Text;
            UARTObj.strParity = comboParity.Text;
            UARTObj.strStopBits = comboStopB.Text;
   
            UARTObj.writeConfig();

            MessageBox.Show("Configuração salva!");
        }
    }
}
