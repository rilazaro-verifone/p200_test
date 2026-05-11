using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Linq;

namespace XMLData
{
    public partial class openNameForm : Form
    {
        public openNameForm()
        {
            InitializeComponent();
            this.FormClosing += openNameForm_FormClosing;
        }

        private void openNameForm_Load(object sender, EventArgs e)
        {
            //MessageBox.Show("Dialog's owner is " + this.Owner.Name);

            if (this.Owner.Name.Equals("InitCreation"))
            {
                foreach (string file in Directory.EnumerateFiles(Constants.InitsDirectory, "*.XML"))
                {
                    string aux = "";

                    aux = file.Replace(Constants.InitsDirectory, "");
                    aux = aux.Replace(".XML", "");
                    this.nameCombo.Items.Add(aux);
                }
            }
            else
            {   // Owner = ABECS_BCCreation
                foreach (string file in Directory.EnumerateFiles(Constants.CommandsDirectory, "*.XML"))
                {
                    string aux = "";

                    aux = file.Replace(Constants.CommandsDirectory, "");
                    aux = aux.Replace(".XML", "");
                    this.nameCombo.Items.Add(aux);
                }
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void openNameForm_FormClosing(Object sender, FormClosingEventArgs e)
        {
            char[] charsToTrim = { ' ', '\t' };
            Globs.commandName = Globs.commandName.Trim(charsToTrim);
            if (!(Globs.commandName.Length > 0)) 
                Globs.gbCancel = true;
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            Globs.commandName = this.nameCombo.Text.ToString();
            this.Close();
        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            Globs.commandName = "";
            this.Close();
        }
    }

}
