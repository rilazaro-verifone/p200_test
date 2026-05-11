using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace XMLData
{
    public partial class mainFrm : Form
    {
        public mainFrm()
        {
            InitializeComponent();
        }

        // Init Creation
        private void criarEditarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            InitCreation initForm = new InitCreation();

            initForm.ShowDialog();
        }

        // Init Sending
        private void menuInitSend_Click_1(object sender, EventArgs e)
        {
            ABECS_BCInit abecsBcInitForm = new ABECS_BCInit();

            abecsBcInitForm.ShowDialog();
        }

        // Command Creation
        private void criarEditarToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ABECS_BCCreation CreateForm = new ABECS_BCCreation();

            CreateForm.ShowDialog();
        }

        // Command Sending
        private void enviarToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            ABECS_BCCommand abecsBcCommForm = new ABECS_BCCommand();

            abecsBcCommForm.ShowDialog();
        }

        // Manual Commands
        private void comandosManuaisToolStripMenuItem_Click(object sender, EventArgs e)
        {
            testWindow manualCommForm = new testWindow();

            manualCommForm.ShowDialog();
        }

        // Comm Config 
        private void comunicaçãoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            uartConfigForm configForm = new uartConfigForm();

            configForm.ShowDialog();
        }

        // About
        private void ajudaToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            About aboutBox = new About();
            aboutBox.ShowDialog();
        }

        // Exit Button
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void versõesDoP200ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PPVerConfig PPVerForm = new PPVerConfig();

            PPVerForm.ShowDialog();
        }

        private void chavesEsperadasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            keysExpected keysExpecForm = new keysExpected();

            keysExpecForm.ShowDialog();
        }
    }
}
