using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Collections;
using XMLData.Bussines;

namespace XMLData
{
    public partial class keysExpected : Form
    {
        KeyRec cat;
        public keysExpected()
        {
            InitializeComponent();
            txtKsi.Enabled = false;
        }
        void populate()
        {
            IList list = KeyList.GetKeyList();
            this.dataGrid1.DataSource = list;
        }
        void loadData(string item)
        {
            cat = KeyList.GetKey(item);
            if (cat != null)
            {
                this.txtId.Text = cat.Id;
                if (cat.KeyType.Equals("MS-DES PIN"))
                    this.comboBox1.SelectedIndex = 0;
                else if (cat.KeyType.Equals("MS-DES DADOS"))
                    this.comboBox1.SelectedIndex = 1;
                else if (cat.KeyType.Equals("MS-3DES PIN"))
                    this.comboBox1.SelectedIndex = 2;
                else if (cat.KeyType.Equals("MS-3DES DADOS"))
                    this.comboBox1.SelectedIndex = 3;
                else if (cat.KeyType.Equals("DUKPT-3DES PIN"))
                    this.comboBox1.SelectedIndex = 4;
                else if (cat.KeyType.Equals("DUKPT-3DES DADOS"))
                    this.comboBox1.SelectedIndex = 5;
                else
                    this.comboBox1.SelectedIndex = 0;
                this.txtSlot.Text = cat.Slot.ToString();
                this.txtKsi.Text = cat.Ksi;
                this.txtAlias.Text = cat.Alias;
            }
        }
        private void keysExpected_Load(object sender, EventArgs e)
        {
            populate();

        }
        private void dataGrid1_Click(object sender, System.EventArgs e)
        {
            loadData(dataGrid1[this.dataGrid1.CurrentRowIndex, 0].ToString());
        }
        private void IsAlreadyExist()
        {
            cat = KeyList.GetKey(this.txtId.Text);
            if (cat != null)
            {
                strAction = "update";
            }
            else
            {
                strAction = "insert";
            }

        }
        private bool isValidate()
        {
            if (txtId.Text != string.Empty)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        private void clearForm()
        {
            this.txtId.Text = "";
            this.comboBox1.SelectedIndex = 0;
            this.txtSlot.Text = "";
            this.txtKsi.Text = "";
            this.txtAlias.Text = "";
        }

        public void CancelData()
        {
            clearForm();
        }
        public void CloseForm()
        {
            this.Close();
        }
        public void DeleteData()
        {
            if (txtId.Text != string.Empty)
            {
                try
                {
                    DialogResult rslt = MessageBox.Show("Deseja apagar a chave com Id: " +
                        txtId.Text + "?", "Apagar", MessageBoxButtons.YesNo);
                    if (rslt == DialogResult.Yes)
                    {
                        string item;
                        item = txtId.Text;
                        KeyList.DeleteKey(item);
                        bResult = true;
                    }
                }
                catch (Exception exp)
                {
                    bResult = false;
                    strExp = "Apagamento da chave " + txtId.Text.Trim() + " falhou!\n Mensagem : " + exp.Message;
                    MessageBox.Show(strExp, "Apagar", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
                clearForm();
                populate();
            }
        }
        public void NewEntry()
        {
            clearForm();
            this.txtId.Focus();

        }
        public void PrintReport()
        {
        }
        public void RefreshData()
        {
            clearForm();
            populate();
        }
        public void SaveOrUpdateData()
        {
            if (isValidate())
            {
                IsAlreadyExist();
                SaveOrUpdateAction();
                if (!bResult)
                {
                    MessageBox.Show(strExp, "Gravar ou alterar", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
                else
                {
                    MessageBox.Show(strExp, "Gravar ou alterar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
        public void SaveOrUpdateAction()
        {
            cat = new KeyRec();
            cat.Id = this.txtId.Text;
            cat.KeyType = this.comboBox1.SelectedItem.ToString();
            cat.Slot = int.Parse(this.txtSlot.Text);
            cat.Ksi = this.txtKsi.Text;
            cat.Alias = this.txtAlias.Text;

            if (strAction.Equals("insert"))
            {
                try
                {
                    KeyList.InsertKey(cat);
                    bResult = true;
                    strExp = "Chave " + cat.Id.Trim() + " gravada com sucesso!";
                }
                catch (Exception exp)
                {
                    bResult = false;
                    strExp = "Gravação da chave " + cat.Id.Trim() + " falhou!\n Mensagem : " + exp.Message;
                }
            }
            else
            {
                try
                {
                    KeyList.UpdateKey(cat);
                    bResult = true;
                    strExp = "Chave " + cat.Id.Trim() + " atualizada com sucesso!";
                }
                catch (Exception exp)
                {
                    bResult = false;
                    strExp = "Atualização da chave " + cat.Id.Trim() + " falhou!\n Mensagem : " + exp.Message;
                }
            }
            populate();
        }

        private void btnNew_Click(object sender, EventArgs e)
		{
			NewEntry();
		}

		private void btnSave_Click(object sender, EventArgs e)
		{
			SaveOrUpdateData();
		}

		private void btnDelete_Click(object sender, EventArgs e)
		{
			DeleteData();
		}

		private void dataGrid1_Navigate(object sender, NavigateEventArgs ne)
		{
 		}

		private void btnExit_Click(object sender, EventArgs e)
		{
			CloseForm();
		}

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
        private void comboBox1_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == 4 || comboBox1.SelectedIndex == 5)
            {
                txtKsi.Enabled = true;
            }

        }
        private void comboBox1_SelectionChangeded(object sender, EventArgs e)
        {
        }
    }
}
