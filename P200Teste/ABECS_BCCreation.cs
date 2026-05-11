using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Xml;

namespace XMLData
{
    public partial class ABECS_BCCreation : Form
    {
        // Created Command Data Components
        private DataSet dsCreatedCmd;
        private DataTable dtCmdID;
        private DataTable dtFields;
        // CommandIDs Data Components
        DataSet dsCommandIDs = new DataSet();
        DataTable dtCommandIDs = new DataTable();
        // Fields Data Components
        DataSet dsFields = new DataSet();
        DataTable dtTags = new DataTable();
        string[] cmdBlockBuff = new String[5];

        public ABECS_BCCreation()
        {
            InitializeComponent();
        }

        private void ABECS_BCCmdCreat_Load(object sender, EventArgs e)
        {
            loadCommandIDs();
            loadFields();
        }

        // ================================================================================
        // C O M M A N D   G E N E R A T E
        // ================================================================================
        public void generateCommand(byte[] vbyCmdBuff, ref int iLen)
        {
            string str = cmbCmdID.Text.ToString();
            string strAux;
            int iBlock = 0, i;
            int iOffset = 0;
            int[] viOffset = new int[5];
            byte[,] vvbyBlockBuff = new byte[5, 999];
            DataRow[] results;

            vbyCmdBuff.Initialize();

            // Command ID
            results = dtCommandIDs.Select("[CMD_NAME] = '" + str + "'");

            foreach (DataRow DRow in results)
            {
                strAux = DRow[1].ToString();
                for (i = 0; i < strAux.Length; i++) vbyCmdBuff[iOffset++] = (byte)strAux[i];
            }

            foreach (DataGridViewRow row in this.dataGridView1.Rows)
            {
                try
                {
                    string strFieldName, strFieldID = "";

                    iBlock = Convert.ToInt32(row.Cells[0].Value) - 1;
                    strFieldName = row.Cells[1].Value.ToString();

                    results = dtTags.Select("[TAG_NAME] = '" + strFieldName + "'");

                    foreach (DataRow DRow in results)
                    {
                        strFieldID = DRow[1].ToString();
                    }

                    if (strFieldID.Equals("NONE"))
                    {
                        // Do not include Tag
                        strAux = "";

                        // If CMD_PARLEM not Numeric do not include Field size. Otherwise include with the received format.
                        if (Utils.isNumeric(row.Cells[2].Value.ToString())) strAux += row.Cells[2].Value.ToString();
                    }
                    else
                    {
                        // 2 byte Hex Tag
                        strAux = Utils.HexString2Ascii(strFieldID);

                        // 2 byte Hex Len
                        strAux += Utils.HexString2Ascii(Convert.ToInt32(row.Cells[2].Value).ToString("X4"));
                    }

                    // Value
                    if (row.Cells[3].Value.ToString() == "True")
                    {
                        strAux += Utils.HexString2Ascii(row.Cells[4].Value.ToString());
                    }
                    else
                    {
                        strAux += row.Cells[4].Value.ToString();
                    }

                    for (i = 0; i < strAux.Length; i++) vvbyBlockBuff[iBlock, viOffset[iBlock]++] = (byte)strAux[i];
                }
                catch (System.NullReferenceException)
                {
                    break;
                }
            }
            for (iBlock = 0; iBlock < Convert.ToInt16(cmbMaxBlk.Text.ToString()); iBlock++)
            {
                strAux = viOffset[iBlock].ToString("000");

                for (i = 0; i < strAux.Length; i++) vbyCmdBuff[iOffset++] = (byte)strAux[i];
                for (i = 0; i < viOffset[iBlock]; i++) vbyCmdBuff[iOffset++] = vvbyBlockBuff[iBlock, i];
            }

            iLen = iOffset;
        }

        // ================================================================================
        // C O M M A N D   G E N E R A T E / I N S P E C T
        // ================================================================================
        private void button1_Click(object sender, EventArgs e)
        {
            byte[] vbyCmdBuff = new byte[2048];
            int iLen = 0;
            
            generateCommand(vbyCmdBuff, ref iLen);

            displayCreatedComm(vbyCmdBuff, iLen);

            textBox1.Enabled = true;
        }

        // ================================================================================
        // displayCreatedComm
        // ================================================================================
        private void displayCreatedComm(byte[] commBuff, int iLen)
        {
            int i;
            string traceAscBuff = "";
            string traceHexBuff = "";

            textBox1.Text = "";

            if (iLen > 0)
            {
                for (i = 0; i < iLen; i++)
                {
                    if (char.IsControl((char)commBuff[i]))
                    {
                        traceAscBuff += ".";
                    }
                    else
                    {
                        traceAscBuff += (char)commBuff[i];
                    }
                    traceHexBuff += Convert.ToByte(commBuff[i]).ToString("X2") + " ";

                    if ((i > 0) && (((i + 1) % 16) == 0))
                    {
                        textBox1.Text += "\r\n" + traceHexBuff + " | " + traceAscBuff;

                        traceHexBuff = "";
                        traceAscBuff = "";
                    }
                }
                if (traceHexBuff.Length > 0)
                {
                    for (i = (traceHexBuff.Length / 3); i < 16; i++) traceHexBuff += "   ";
                    textBox1.Text += "\r\n" + traceHexBuff + " | " + traceAscBuff;
                }
            }
            // Scrolls to the end
            textBox1.SelectionStart = textBox1.TextLength;
            textBox1.ScrollToCaret();
        }

        // ================================================================================
        // N E W   C O M M A N D
        // ================================================================================
        private void newButton_Click(object sender, EventArgs e)
        {
            newNameForm newNameDialog = new newNameForm();

            //Globs.gbCancel = false;

            this.tbCmdName.Text = "";

            cmbCmdID.Text = "";
            dataGridView1.Rows.Clear();
            textBox1.Clear();
            btnSave.Enabled = false;
            btnSaveAs.Enabled = false;

            newNameDialog.ShowDialog();

            //if (Globs.gbCancel) return;

            this.tbCmdName.Text = Globs.commandName.ToString();

            loadMaxBlocks();

            btnAddTag.Enabled = true;
            btnRemoveTag.Enabled = true;
            dataGridView1.Enabled = true;
            btnGenerate.Enabled = true;
            cmbCmdID.Enabled = true;
            btnSave.Enabled = false;
            btnSaveAs.Enabled = false;
        }

        // ================================================================================
        // O P E N   C O M M A N D
        // ================================================================================
        private void btnOpenCmd_Click(object sender, EventArgs e)
        {
            openNameForm openNameDialog = new openNameForm();

            Globs.gbCancel = false;
            Globs.commandName = "";

            this.tbCmdName.Text = "";

            cmbCmdID.Text = "";
            dataGridView1.Rows.Clear();
            textBox1.Clear();
            btnSave.Enabled = false;
            btnSaveAs.Enabled = false;

            openNameDialog.ShowDialog(this);

            if (Globs.gbCancel) return;

            this.tbCmdName.Text = Globs.commandName.ToString();

            readCreatedCmd(Constants.CommandsDirectory + Globs.commandName.ToString() + ".XML");

            loadMaxBlocks();

            btnAddTag.Enabled = true;
            btnRemoveTag.Enabled = true;
            dataGridView1.Enabled = true;
            btnGenerate.Enabled = true;
            cmbCmdID.Enabled = true;
            btnSave.Enabled = false;
            btnSaveAs.Enabled = false;
        }

        // ================================================================================
        // A D D   F I E L D
        // ================================================================================
        private void btnAddTag_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Add("1", "", "", false, "");

            btnSave.Enabled = true;
            btnSaveAs.Enabled = true;
            //salvarToolStripMenuItem.Enabled = true;
        }

        // ================================================================================
        // R E M O V E   F I E L D
        // ================================================================================
        private void btnRemoveTag_Click(object sender, EventArgs e)
        {
            int rowIndex;

            if (dataGridView1.Rows.Count > 0)
            {
                rowIndex = dataGridView1.CurrentCell.RowIndex;
                dataGridView1.Rows.RemoveAt(rowIndex);

                btnSave.Enabled = true;
                btnSaveAs.Enabled = true;
                //salvarToolStripMenuItem.Enabled = true;
            }
        }

        // ================================================================================
        // S A V E   C O M M A N D
        // ================================================================================
        private void btnSave_Click(object sender, EventArgs e)
        {
            string fileName;

            fileName = Constants.CommandsDirectory + Globs.commandName + ".XML";

            writeCreatedCmd(fileName);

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
        // Checks if all command fields are filled
        // ================================================================================
        bool checkCommandFields()
        {
            int i;

            if (tbCmdName.Text.Equals("")) return false;
            if (cmbCmdID.Text.Equals("")) return false;
            for (i = 0; i < dataGridView1.Rows.Count; i++)
            {
                if (!dataGridView1.Rows[i].Cells[0].Value.Equals(""))
                {
                    if (dataGridView1.Rows[i].Cells[1].Value.Equals("")) return false;
                    if (dataGridView1.Rows[i].Cells[2].Value.Equals("")) return false;
                    //if (dataGridView1.Rows[i].Cells[3].Value.Equals("")) return false;
                    if (dataGridView1.Rows[i].Cells[4].Value.Equals("")) return false;
                }
            }

            return true;
        }

        // ================================================================================
        // Reads Created command XML
        // ================================================================================
        public void readCreatedCmd(string fileName)
        {
            int i;
            DataSet dsCreatedCmd = new DataSet();
            dtCmdID = new DataTable();
            dtFields = new DataTable();

            if (!File.Exists(fileName))
            {
                MessageBox.Show("Erro na leitura do Comando!");
                return;
            }

            dsCreatedCmd.ReadXml(fileName);

            dtCmdID = dsCreatedCmd.Tables[0];

            cmbCmdID.Text = dtCmdID.Rows[0][0].ToString();
            cmbMaxBlk.Text = dtCmdID.Rows[0][1].ToString();

            if (dsCreatedCmd.Tables.Count > 1)
            {
                dtFields = dsCreatedCmd.Tables[1];

                for (i = 0; i < dtFields.Rows.Count; i++)
                {
                    dataGridView1.Rows.Add(dtFields.Rows[i][0], dtFields.Rows[i][1], dtFields.Rows[i][2], dtFields.Rows[i][3].ToString() == "0" ? false : true, dtFields.Rows[i][4]);
                }
            }
        }

        // ================================================================================
        // Writes Created command XML
        // ================================================================================
        public void writeCreatedCmd(string fileName)
        {
            int i;
            dsCreatedCmd = new DataSet();
            dsCreatedCmd.DataSetName = "CreatedCommand";

            if (!checkCommandFields())
            {
                MessageBox.Show("Informações Incompletas!");
                return;
            }

            dtCmdID = new DataTable();
            dtCmdID.TableName = "CommandID";
            dtFields = new DataTable();
            dtFields.TableName = "Field";

            DataColumn dc1 = new DataColumn("CMD_ID");
            DataColumn dc2 = new DataColumn("MAX_BLK");

            DataColumn dc3 = new DataColumn("CMD_BLK");
            DataColumn dc4 = new DataColumn("CMD_PARID");
            DataColumn dc5 = new DataColumn("CMD_PARLEN");
            DataColumn dc6 = new DataColumn("CMD_HEX");
            DataColumn dc7 = new DataColumn("CMD_PAR");

            dtCmdID.Columns.Add(dc1);
            dtCmdID.Columns.Add(dc2);
            dtFields.Columns.Add(dc3);
            dtFields.Columns.Add(dc4);
            dtFields.Columns.Add(dc5);
            dtFields.Columns.Add(dc6);
            dtFields.Columns.Add(dc7);

            dsCreatedCmd.Tables.Add(dtCmdID);
            dsCreatedCmd.Tables.Add(dtFields);

            dtCmdID.Rows.Add(cmbCmdID.Text, cmbMaxBlk.Text);

            for (i = 0; i < dataGridView1.Rows.Count; i++)
            {
                dtFields.Rows.Add(dataGridView1.Rows[i].Cells[0].Value,
                    dataGridView1.Rows[i].Cells[1].Value,
                    dataGridView1.Rows[i].Cells[2].Value,
                    dataGridView1.Rows[i].Cells[3].Value.ToString() == "True" ? "1" : "0",
                    dataGridView1.Rows[i].Cells[4].Value);
            }

            dsCreatedCmd.WriteXml(fileName);
        }

        // ================================================================================
        // Reads Command IDs from XML
        // ================================================================================
        public void loadCommandIDs()
        {
            int i;
            DataGridViewComboBoxColumn cbCol = (DataGridViewComboBoxColumn)dataGridView1.Columns[1];

            if (!File.Exists(Constants.ConfigDirectory + Constants.CommandIDsFileName))
            {
                MessageBox.Show("Erro na leitura dos Comandos Disponíves!");
                return;
            }

            dsCommandIDs.ReadXml(Constants.ConfigDirectory + Constants.CommandIDsFileName);

            dtCommandIDs = dsCommandIDs.Tables[0];

            cmbCmdID.Items.Clear();

            for (i = 0; i < dtCommandIDs.Rows.Count; i++)
            {
                cmbCmdID.Items.Add(dtCommandIDs.Rows[i][0].ToString());
            }
        }

        // ================================================================================
        // Reads Fields from XML
        // ================================================================================
        public void loadFields()
        {
            int i;
            DataGridViewComboBoxColumn cbCol = (DataGridViewComboBoxColumn)dataGridView1.Columns[1];

            if (!File.Exists(Constants.ConfigDirectory + Constants.FieldsFileName))
            {
                MessageBox.Show("Erro na leitura dos Campos!");
                return;
            }

            dsFields.ReadXml(Constants.ConfigDirectory + Constants.FieldsFileName);

            dtTags = dsFields.Tables[0];

            cbCol.Items.Clear();

            for (i = 0; i < dtTags.Rows.Count; i++)
            {
                cbCol.Items.Add(dtTags.Rows[i][0].ToString());
            }
        }

        // ================================================================================
        // Reads Specific Fields from XML (based on chosen command)
        // ================================================================================
        public void loadSpecificFields()
        {
            int i;
            DataGridViewComboBoxColumn cbCol = (DataGridViewComboBoxColumn)dataGridView1.Columns[1];

            if (!File.Exists(Constants.ConfigDirectory + Constants.FieldsFileName))
            {
                MessageBox.Show("Erro na leitura dos Campos!");
                return;
            }

            dsFields.ReadXml(Constants.ConfigDirectory + Constants.FieldsFileName);

            dtTags = dsFields.Tables[0];

            cbCol.Items.Clear();

            string prefix = getCommandPrefix(cmbCmdID.Text.ToString());

            for (i = 0; i < dtTags.Rows.Count; i++)
            {
                if (prefix.Equals(dtTags.Rows[i][0].ToString().Substring(0, 3)))
                    cbCol.Items.Add(dtTags.Rows[i][0].ToString());
            }

            if (cbCol.Items.Count <= 0)
            {
                for (i = 0; i < dtTags.Rows.Count; i++)
                {
                    if (dtTags.Rows[i][0].ToString().Substring(0, 3).Equals("BC?"))
                    {
                        cbCol.Items.Add(dtTags.Rows[i][0].ToString());
                        break;
                    }
                }
            }
        }

        // ================================================================================
        // isCommandABECS
        // ================================================================================
        private bool isCommandABECS(string commandName)
        {
            bool retVal = false;
            DataRow[] results = dtCommandIDs.Select("[CMD_NAME] = '" + commandName + "'");

            foreach (DataRow DRow in results)
            {
                if (DRow[2].ToString().Equals("ABECS")) retVal = true ;
            }
            
            return retVal;
        }

        // ================================================================================
        // getCommandPrefix
        // ================================================================================
        private string getCommandPrefix(string commandName)
        {
            DataRow[] results = dtCommandIDs.Select("[CMD_NAME] = '" + commandName + "'");
            string prefix = "XXX";

            foreach (DataRow DRow in results)
            {
                if (DRow[2].ToString().Equals("ABECS"))
                    prefix = "SPE";
                else
                    prefix = DRow[1].ToString();
            }
            
            return prefix;
        }

        // ================================================================================
        // Fills Max Blobk combo column
        // ================================================================================
        public void loadMaxBlocks()
        {
            int i;
            DataGridViewComboBoxColumn cbCol = (DataGridViewComboBoxColumn)dataGridView1.Columns[0];

            cbCol.Items.Clear();

            for (i = 1; i <= Convert.ToInt16(cmbMaxBlk.Text.ToString()); i++)
            {
                cbCol.Items.Add(i.ToString("00"));
            }
        }

        // ================================================================================
        // Field Info Message Box
        // ================================================================================
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 1)
            {
                string str = (dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex]).Value.ToString();
                DataRow[] results = dtTags.Select("[TAG_NAME] = '" + str + "'");

                foreach (DataRow DRow in results)
                {
                    MessageBox.Show(DRow[2].ToString() + "\r\n\nFormato: " + DRow[3].ToString());
                }
            }
        }

        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            // Something changed in DataGridView
            if (dataGridView1.Columns[e.ColumnIndex].Name != "")
            {
                btnSave.Enabled = true;
                btnSaveAs.Enabled = true;
            }
        }

        private void cmbCmdID_TextChanged(object sender, EventArgs e)
        {
            btnSave.Enabled = true;
            btnSaveAs.Enabled = true;
            loadSpecificFields();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            newNameForm newNameDialog = new newNameForm();
            string fileName;

            this.tbCmdName.Text = "";

            newNameDialog.ShowDialog();

            this.tbCmdName.Text = Globs.commandName.ToString();

            fileName = Constants.CommandsDirectory + Globs.commandName + ".XML";

            writeCreatedCmd(fileName);

            string errMessage = "Arquivo gravado:\r\n" + fileName;
            string errCaption = "Sucesso";
            MessageBoxButtons buttons = MessageBoxButtons.OK;

            MessageBox.Show(errMessage, errCaption, buttons);

            btnSave.Enabled = false;
            btnSaveAs.Enabled = false;
        }

        private void cmbMaxBlk_TextChanged(object sender, EventArgs e)
        {
            if (!Utils.isNumeric(cmbMaxBlk.Text))
            {
                MessageBox.Show("Valor deve ser numérico");
                cmbMaxBlk.Text = "01";
            }

            loadMaxBlocks();
            btnSave.Enabled = true;
            btnSaveAs.Enabled = true;
        }

        private void dataGridView1_DataError_1(object sender, DataGridViewDataErrorEventArgs e)
        {
            ;
        }
    }

    public class Globs
    {
        public static Boolean gbCancel;
        public static string commandName;
    }
}
