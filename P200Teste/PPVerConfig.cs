//====================================================================
// Copyright (C) 2006 Bernad Pakpahan. All rights reserved.
// Email me at bern4d@gmail.com
//====================================================================
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Collections;
using XMLData.Bussines;

namespace XMLData
{
    public partial class PPVerConfig : Form
    {
        Versions cat;
        public PPVerConfig()
        {
            InitializeComponent();
        }
        void populate()
        {
            IList list = VersionsList.GetVersionsList();
            this.dataGrid1.DataSource = list;
        }
        void loadData(string item)
        {
            cat = VersionsList.GetVersions(item);
            if (cat != null)
            {
                this.txtId.Text = cat.Id;
                this.txtManufac.Text = cat.Fabricante;
                this.txtModel.Text = cat.Modelo;
                this.txtFirmware.Text = cat.Firmware;
                this.txtABECS.Text = cat.EspecABECS;
                this.txtApp.Text = cat.VersaoApp;
            }
        }
        private void PPVerConfig_Load(object sender, System.EventArgs e)
        {
            populate();
        }

        private void dataGrid1_Click(object sender, System.EventArgs e)
        {
            loadData(dataGrid1[this.dataGrid1.CurrentRowIndex, 0].ToString());
        }
        private void IsAlreadyExist()
        {
            cat = VersionsList.GetVersions(this.txtId.Text);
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
            this.txtManufac.Text = "";
            this.txtModel.Text = "";
            this.txtFirmware.Text = "";
            this.txtABECS.Text = "";
            this.txtApp.Text = "";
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
                    DialogResult rslt = MessageBox.Show("Deseja apagar a versão com Id: " +
                        txtId.Text + "?", "Apagar", MessageBoxButtons.YesNo);
                    if (rslt == DialogResult.Yes)
                    {
                        string item;
                        item = txtId.Text;
                        VersionsList.DeleteVersions(item);
                        bResult = true;
                    }
                }
                catch (Exception exp)
                {
                    bResult = false;
                    strExp = "Apagamento da versão " + txtId.Text.Trim() + " falhou!\n Mensagem : " + exp.Message;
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
            cat = new Versions();
            cat.Id = this.txtId.Text;
            cat.Fabricante = this.txtManufac.Text;
            cat.Modelo = this.txtModel.Text;
            cat.Firmware = this.txtFirmware.Text;
            cat.EspecABECS = this.txtABECS.Text;
            cat.VersaoApp = this.txtApp.Text;
            
            if (strAction.Equals("insert"))
            {
                try
                {
                    VersionsList.InsertVersions(cat);
                    bResult = true;
                    strExp = "Versão " + cat.Id.Trim() + " gravada com sucesso!";
                }
                catch (Exception exp)
                {
                    bResult = false;
                    strExp = "Gravação da versão " + cat.Id.Trim() + " falhou!\n Mensagem : " + exp.Message;
                }
            }
            else
            {
                try
                {
                    VersionsList.UpdateVersions(cat);
                    bResult = true;
                    strExp = "Versão " + cat.Id.Trim() + " atualizada com sucesso!";
                }
                catch (Exception exp)
                {
                    bResult = false;
                    strExp = "Atualização da versão " + cat.Id.Trim() + " falhou!\n Mensagem : " + exp.Message;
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
    }
}