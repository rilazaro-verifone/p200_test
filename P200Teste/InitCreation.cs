using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Xml;

namespace XMLData
{
    public partial class InitCreation : Form
    {
        // Inits Data Components
        private DataSet dsInit;
        private DataTable dtInitConfig;
        private DataTable dtAIDs;
        private DataTable dtPKs;
        // AIDs Components
        DataSet dsAIDBase = new DataSet();
        DataTable dtAIDBase = new DataTable();
        // PKs Components
        DataSet dsPKBase = new DataSet();
        DataTable dtPKBase = new DataTable();

        public InitCreation()
        {
            InitializeComponent();
        }

        private void InitCreation_Load(object sender, EventArgs e)
        {
            loadAIDBase();
            loadPKBase();
        }

        // ================================================================================
        // N E W   I N I T
        // ================================================================================
        private void newInitBtn_Click(object sender, EventArgs e)
        {
            newNameForm newNameDialog = new newNameForm();

            //Globs.gbCancel = false;

            this.tbInitName.Text = "";

            cmbAcq.Text = "";
            tbTimeStamp.Text = "";
            dataGridView1.Rows.Clear();
            dataGridView3.Rows.Clear();
            tbInitName.Clear();
            btnSave.Enabled = false;
            btnSaveAs.Enabled = false;

            newNameDialog.ShowDialog();

            //if (Globs.gbCancel) return;

            this.tbInitName.Text = Globs.commandName.ToString();

            btnAddAID.Enabled = true;
            btnRemAID.Enabled = true;
            dataGridView1.Enabled = true;
            btnAddPK.Enabled = true;
            btnRemPK.Enabled = true;
            dataGridView3.Enabled = true;
            cmbAcq.Enabled = true;
            tbTimeStamp.Enabled = true;
            btnSave.Enabled = false;
            btnSaveAs.Enabled = false;
        }

        // ================================================================================
        // O P E N   I N I T
        // ================================================================================
        private void openInitBtn_Click(object sender, EventArgs e)
        {
            openNameForm openNameDialog = new openNameForm();

            Globs.gbCancel = false;
            Globs.commandName = "";

            this.tbInitName.Text = "";

            cmbAcq.Text = "";
            tbTimeStamp.Text = "";
            dataGridView1.Rows.Clear();
            dataGridView3.Rows.Clear();
            tbInitName.Clear();
            btnSave.Enabled = false;
            btnSaveAs.Enabled = false;

            openNameDialog.ShowDialog(this);

            if (Globs.gbCancel) return;

            this.tbInitName.Text = Globs.commandName.ToString();

            readInit(Constants.InitsDirectory + Globs.commandName.ToString() + ".XML");

            btnAddAID.Enabled = true;
            btnRemAID.Enabled = true;
            dataGridView1.Enabled = true;
            btnAddPK.Enabled = true;
            btnRemPK.Enabled = true;
            dataGridView3.Enabled = true;
            cmbAcq.Enabled = true;
            tbTimeStamp.Enabled = true;
            btnSave.Enabled = false;
            btnSaveAs.Enabled = false;
        }

        // ================================================================================
        // A D D   A I D
        // ================================================================================
        private void btnAddAID_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Add("", "", "");

            btnSave.Enabled = true;
            btnSaveAs.Enabled = true;
        }

        // ================================================================================
        // R E M O V E   A I D
        // ================================================================================
        private void btnRemAID_Click(object sender, EventArgs e)
        {
            int rowIndex;

            if (dataGridView1.Rows.Count > 0)
            {
                rowIndex = dataGridView1.CurrentCell.RowIndex;
                dataGridView1.Rows.RemoveAt(rowIndex);

                btnSave.Enabled = true;
                btnSaveAs.Enabled = true;
            }
        }

        // ================================================================================
        // A D D   P K
        // ================================================================================
        private void btnAddPK_Click(object sender, EventArgs e)
        {
            dataGridView3.Rows.Add("", "", "");

            btnSave.Enabled = true;
            btnSaveAs.Enabled = true;
        }

        // ================================================================================
        // R E M O V E   P K
        // ================================================================================
        private void btnRemPK_Click(object sender, EventArgs e)
        {
            int rowIndex;

            if (dataGridView3.Rows.Count > 0)
            {
                rowIndex = dataGridView3.CurrentCell.RowIndex;
                dataGridView3.Rows.RemoveAt(rowIndex);

                btnSave.Enabled = true;
                btnSaveAs.Enabled = true;
            }
        }

        // ================================================================================
        // S A V E   C O M M A N D
        // ================================================================================
        private void btnSave_Click(object sender, EventArgs e)
        {
            string fileName;

            fileName = Constants.InitsDirectory + Globs.commandName + ".XML";

            writeInit(fileName);

            string errMessage = "Arquivo gravado:\r\n" + fileName;
            string errCaption = "Sucesso";
            MessageBoxButtons buttons = MessageBoxButtons.OK;

            MessageBox.Show(errMessage, errCaption, buttons);

            btnSave.Enabled = false;
            btnSaveAs.Enabled = false;
        }
        // ================================================================================
        // E X I T
        // ================================================================================
        private void btnExit_Click(object sender, EventArgs e)
        {
            string saveMessage = "Deseja salvar o Comando?";
            string saveCaption = "Arquivo não salvo";
            string exitMessage = "Deseja realmente sair?";
            string exitCaption = "Até breve";
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result;

            if (btnSave.Enabled)
            {
                result = MessageBox.Show(saveMessage, saveCaption, buttons);

                if (result == System.Windows.Forms.DialogResult.Yes)
                {
                    btnSave_Click(sender, e);
                }
            }

            result = MessageBox.Show(exitMessage, exitCaption, buttons);

            if (result == System.Windows.Forms.DialogResult.Yes)
            {
                this.Close();
            }
        }

        // ================================================================================
        // Reads Init XML
        // ================================================================================
        public void readInit(string fileName)
        {
            int i;
            DataSet dsInit = new DataSet();
            dtInitConfig = new DataTable();
            dtAIDs = new DataTable();
            dtPKs = new DataTable();

            if (!File.Exists(fileName))
            {
                MessageBox.Show("Erro na leitura do Comando!");
                return;
            }

            dsInit.ReadXml(fileName);

            dtInitConfig = dsInit.Tables[0];
            dtAIDs = dsInit.Tables[1];
            dtPKs = dsInit.Tables[2];

            cmbAcq.Text = dtInitConfig.Rows[0][0].ToString();
            tbTimeStamp.Text = dtInitConfig.Rows[0][1].ToString();

            for (i = 0; i < dtAIDs.Rows.Count; i++)
            {
                dataGridView1.Rows.Add(dtAIDs.Rows[i][0], dtAIDs.Rows[i][1], dtAIDs.Rows[i][2]);
            }

            for (i = 0; i < dtPKs.Rows.Count; i++)
            {
                dataGridView3.Rows.Add(dtPKs.Rows[i][0], dtPKs.Rows[i][1], dtPKs.Rows[i][2]);
            }
        }

        // ================================================================================
        // Writes Init XML
        // ================================================================================
        public void writeInit(string fileName)
        {
            int i;
            dsInit = new DataSet();
            dsInit.DataSetName = "INIT";

            if (!checkInitFields())
            {
                MessageBox.Show("Informações Incompletas!");
                return;
            }

            dtInitConfig = new DataTable();
            dtInitConfig.TableName = "INIT_CONF";
            dtAIDs = new DataTable();
            dtAIDs.TableName = "AID";
            dtPKs = new DataTable();
            dtPKs.TableName = "PK";

            DataColumn dc1 = new DataColumn("INIT_ACQ");
            DataColumn dc2 = new DataColumn("INIT_TSTAMP");

            DataColumn dc3 = new DataColumn("AID_ACQ");
            DataColumn dc4 = new DataColumn("AID_REC");
            DataColumn dc5 = new DataColumn("AID_AID");

            DataColumn dc6 = new DataColumn("PK_ACQ");
            DataColumn dc7 = new DataColumn("PK_REC");
            DataColumn dc8 = new DataColumn("PK_PK");

            dtInitConfig.Columns.Add(dc1);
            dtInitConfig.Columns.Add(dc2);

            dtAIDs.Columns.Add(dc3);
            dtAIDs.Columns.Add(dc4);
            dtAIDs.Columns.Add(dc5);

            dtPKs.Columns.Add(dc6);
            dtPKs.Columns.Add(dc7);
            dtPKs.Columns.Add(dc8);

            dsInit.Tables.Add(dtInitConfig);
            dsInit.Tables.Add(dtAIDs);
            dsInit.Tables.Add(dtPKs);

            dtInitConfig.Rows.Add(cmbAcq.Text, tbTimeStamp.Text);

            for (i = 0; i < dataGridView1.Rows.Count; i++)
            {
                dtAIDs.Rows.Add(dataGridView1.Rows[i].Cells[0].Value,
                    dataGridView1.Rows[i].Cells[1].Value,
                    dataGridView1.Rows[i].Cells[2].Value);
            }

            for (i = 0; i < dataGridView3.Rows.Count; i++)
            {
                dtPKs.Rows.Add(dataGridView3.Rows[i].Cells[0].Value,
                    dataGridView3.Rows[i].Cells[1].Value,
                    dataGridView3.Rows[i].Cells[2].Value);
            }

            dsInit.WriteXml(fileName);
        }

        // ================================================================================
        // Reads AIDBase from XML
        // ================================================================================
        public void loadAIDBase()
        {
            int i;
            DataGridViewComboBoxColumn cbCol = (DataGridViewComboBoxColumn)dataGridView1.Columns[2];

            if (!File.Exists(Constants.ConfigDirectory + Constants.AIDsFileName))
            {
                MessageBox.Show("Erro na leitura dos AIDs!");
                return;
            }

            dsAIDBase.ReadXml(Constants.ConfigDirectory + Constants.AIDsFileName);

            dtAIDBase = dsAIDBase.Tables[0];

            cbCol.Items.Clear();

            for (i = 0; i < dtAIDBase.Rows.Count; i++)
            {
                cbCol.Items.Add(dtAIDBase.Rows[i][0].ToString());
            }
        }

        // ================================================================================
        // Reads PKBase from XML
        // ================================================================================
        public void loadPKBase()
        {
            int i;
            DataGridViewComboBoxColumn cbCol = (DataGridViewComboBoxColumn)dataGridView3.Columns[2];

            if (!File.Exists(Constants.ConfigDirectory + Constants.PKsFileName))
            {
                MessageBox.Show("Erro na leitura dos PKs!");
                return;
            }

            dsPKBase.ReadXml(Constants.ConfigDirectory + Constants.PKsFileName);

            dtPKBase = dsPKBase.Tables[0];

            cbCol.Items.Clear();

            for (i = 0; i < dtPKBase.Rows.Count; i++)
            {
                cbCol.Items.Add(dtPKBase.Rows[i][0].ToString());
            }
        }
        // ================================================================================
        // Checks if all Init fields are filled
        // ================================================================================
        bool checkInitFields()
        {
            int i;

            if (cmbAcq.Text.ToString().Length < 2) return false;
            if (tbTimeStamp.Text.ToString().Length != 10) return false;

            //if (dataGridView1.Rows.Count < 1 && dataGridView3.Rows.Count < 1) return false;
            
            for (i = 0; i < dataGridView1.Rows.Count; i++)
            {
                if (dataGridView1.Rows[i].Cells[0].Value.Equals("")) return false;
                if (dataGridView1.Rows[i].Cells[1].Value.Equals("")) return false;
                if (dataGridView1.Rows[i].Cells[2].Value.Equals("")) return false;
            }
            
            for (i = 0; i < dataGridView3.Rows.Count; i++)
            {
                if (dataGridView3.Rows[i].Cells[0].Value.Equals("")) return false;
                if (dataGridView3.Rows[i].Cells[1].Value.Equals("")) return false;
                if (dataGridView3.Rows[i].Cells[2].Value.Equals("")) return false;
            }

            return true;
        }

        private void btnSaveAs_Click(object sender, EventArgs e)
        {
            newNameForm newNameDialog = new newNameForm();
            string fileName;

            this.tbInitName.Text = "";

            newNameDialog.ShowDialog();

            this.tbInitName.Text = Globs.commandName.ToString();

            fileName = Constants.InitsDirectory + Globs.commandName + ".XML";

            writeInit(fileName);

            string errMessage = "Arquivo gravado:\r\n" + fileName;
            string errCaption = "Sucesso";
            MessageBoxButtons buttons = MessageBoxButtons.OK;

            MessageBox.Show(errMessage, errCaption, buttons);

            btnSave.Enabled = false;
            btnSaveAs.Enabled = false;
        }
    }
}
