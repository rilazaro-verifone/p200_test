using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
//using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace XMLData
{
    public partial class newNameForm : Form
    {
        public newNameForm()
        {
            InitializeComponent();
            //this.FormClosing += newNameForm_FormClosing;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Globs.commandName = "";
            this.Close();
        }

        private void newNameForm_Load(object sender, EventArgs e)
        {

        }

        //private void newNameForm_FormClosing(Object sender, FormClosingEventArgs e)
        //{
        //   char[] charsToTrim = { ' ', '\t' };
        //    Globs.dlinkName = Globs.dlinkName.Trim(charsToTrim);
        //    if (!(Globs.dlinkName.Length > 0)) 
        //        Globs.gbCancel = true;
        //}

        private void button2_Click(object sender, EventArgs e)
        {
            Globs.commandName = this.nameBox.Text.ToString();
            this.Close();
        }
    }
}
