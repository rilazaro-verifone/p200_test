namespace XMLData
{
    partial class ABECS_BCCreation
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ABECS_BCCreation));
            this.cmbCmdID = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.CMD_BLK = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.CMD_PARID = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.CMD_PARLEN = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CMD_HEX = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.CMD_PAR = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.btnNewCmd = new System.Windows.Forms.Button();
            this.tbCmdName = new System.Windows.Forms.TextBox();
            this.btnOpenCmd = new System.Windows.Forms.Button();
            this.btnAddTag = new System.Windows.Forms.Button();
            this.btnRemoveTag = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnSaveAs = new System.Windows.Forms.Button();
            this.cmbMaxBlk = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbCmdID
            // 
            this.cmbCmdID.Enabled = false;
            this.cmbCmdID.FormattingEnabled = true;
            this.cmbCmdID.Items.AddRange(new object[] {
            "GCX",
            "GED",
            "GOX",
            "FCX"});
            this.cmbCmdID.Location = new System.Drawing.Point(138, 65);
            this.cmbCmdID.Name = "cmbCmdID";
            this.cmbCmdID.Size = new System.Drawing.Size(329, 21);
            this.cmbCmdID.TabIndex = 0;
            this.cmbCmdID.TextChanged += new System.EventHandler(this.cmbCmdID_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(84, 68);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(48, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "CMD_ID";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.CMD_BLK,
            this.CMD_PARID,
            this.CMD_PARLEN,
            this.CMD_HEX,
            this.CMD_PAR});
            this.dataGridView1.Enabled = false;
            this.dataGridView1.Location = new System.Drawing.Point(21, 110);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(653, 187);
            this.dataGridView1.TabIndex = 2;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            this.dataGridView1.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellValueChanged);
            this.dataGridView1.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dataGridView1_DataError_1);
            // 
            // CMD_BLK
            // 
            this.CMD_BLK.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.CMD_BLK.HeaderText = "CMD_BLK";
            this.CMD_BLK.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5"});
            this.CMD_BLK.Name = "CMD_BLK";
            this.CMD_BLK.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.CMD_BLK.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.CMD_BLK.Width = 70;
            // 
            // CMD_PARID
            // 
            this.CMD_PARID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.CMD_PARID.HeaderText = "CMD_PARID";
            this.CMD_PARID.Items.AddRange(new object[] {
            "SPE_IDLIST",
            "SPE_MTHDPIN",
            "SPE_MTHDDAT",
            "SPE_TAGLIST",
            "SPE_EMVDATA",
            "SPE_CEXOPT"});
            this.CMD_PARID.Name = "CMD_PARID";
            this.CMD_PARID.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.CMD_PARID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.CMD_PARID.Width = 150;
            // 
            // CMD_PARLEN
            // 
            this.CMD_PARLEN.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.CMD_PARLEN.HeaderText = "CMD_PARLEN";
            this.CMD_PARLEN.Name = "CMD_PARLEN";
            this.CMD_PARLEN.Width = 90;
            // 
            // CMD_HEX
            // 
            this.CMD_HEX.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.CMD_HEX.HeaderText = "CMD_HEX";
            this.CMD_HEX.Name = "CMD_HEX";
            this.CMD_HEX.Width = 70;
            // 
            // CMD_PAR
            // 
            this.CMD_PAR.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.CMD_PAR.HeaderText = "CMD_PAR";
            this.CMD_PAR.Name = "CMD_PAR";
            this.CMD_PAR.Width = 300;
            // 
            // textBox1
            // 
            this.textBox1.BackColor = System.Drawing.SystemColors.Desktop;
            this.textBox1.Enabled = false;
            this.textBox1.Font = new System.Drawing.Font("Consolas", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.ForeColor = System.Drawing.SystemColors.Highlight;
            this.textBox1.Location = new System.Drawing.Point(21, 312);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBox1.Size = new System.Drawing.Size(653, 99);
            this.textBox1.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(12, 23);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(120, 30);
            this.label2.TabIndex = 6;
            this.label2.Text = "Nome para utilização futura:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // btnGenerate
            // 
            this.btnGenerate.Enabled = false;
            this.btnGenerate.Image = ((System.Drawing.Image)(resources.GetObject("btnGenerate.Image")));
            this.btnGenerate.Location = new System.Drawing.Point(22, 423);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(151, 54);
            this.btnGenerate.TabIndex = 8;
            this.btnGenerate.Text = "Visualizar Comando";
            this.btnGenerate.UseVisualStyleBackColor = true;
            this.btnGenerate.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnNewCmd
            // 
            this.btnNewCmd.Image = ((System.Drawing.Image)(resources.GetObject("btnNewCmd.Image")));
            this.btnNewCmd.Location = new System.Drawing.Point(684, 23);
            this.btnNewCmd.Name = "btnNewCmd";
            this.btnNewCmd.Size = new System.Drawing.Size(175, 54);
            this.btnNewCmd.TabIndex = 11;
            this.btnNewCmd.Text = "Novo Comando";
            this.btnNewCmd.UseVisualStyleBackColor = true;
            this.btnNewCmd.Click += new System.EventHandler(this.newButton_Click);
            // 
            // tbCmdName
            // 
            this.tbCmdName.Enabled = false;
            this.tbCmdName.Location = new System.Drawing.Point(138, 23);
            this.tbCmdName.Name = "tbCmdName";
            this.tbCmdName.Size = new System.Drawing.Size(536, 20);
            this.tbCmdName.TabIndex = 12;
            // 
            // btnOpenCmd
            // 
            this.btnOpenCmd.Image = ((System.Drawing.Image)(resources.GetObject("btnOpenCmd.Image")));
            this.btnOpenCmd.Location = new System.Drawing.Point(684, 83);
            this.btnOpenCmd.Name = "btnOpenCmd";
            this.btnOpenCmd.Size = new System.Drawing.Size(175, 54);
            this.btnOpenCmd.TabIndex = 13;
            this.btnOpenCmd.Text = "Abrir Comando";
            this.btnOpenCmd.UseVisualStyleBackColor = true;
            this.btnOpenCmd.Click += new System.EventHandler(this.btnOpenCmd_Click);
            // 
            // btnAddTag
            // 
            this.btnAddTag.Enabled = false;
            this.btnAddTag.Image = ((System.Drawing.Image)(resources.GetObject("btnAddTag.Image")));
            this.btnAddTag.Location = new System.Drawing.Point(684, 183);
            this.btnAddTag.Name = "btnAddTag";
            this.btnAddTag.Size = new System.Drawing.Size(175, 54);
            this.btnAddTag.TabIndex = 14;
            this.btnAddTag.Text = "Adicionar Campo";
            this.btnAddTag.UseVisualStyleBackColor = true;
            this.btnAddTag.Click += new System.EventHandler(this.btnAddTag_Click);
            // 
            // btnRemoveTag
            // 
            this.btnRemoveTag.Enabled = false;
            this.btnRemoveTag.Image = ((System.Drawing.Image)(resources.GetObject("btnRemoveTag.Image")));
            this.btnRemoveTag.Location = new System.Drawing.Point(684, 243);
            this.btnRemoveTag.Name = "btnRemoveTag";
            this.btnRemoveTag.Size = new System.Drawing.Size(175, 54);
            this.btnRemoveTag.TabIndex = 15;
            this.btnRemoveTag.Text = "Remover Campo";
            this.btnRemoveTag.UseVisualStyleBackColor = true;
            this.btnRemoveTag.Click += new System.EventHandler(this.btnRemoveTag_Click);
            // 
            // btnSave
            // 
            this.btnSave.Enabled = false;
            this.btnSave.Image = ((System.Drawing.Image)(resources.GetObject("btnSave.Image")));
            this.btnSave.Location = new System.Drawing.Point(684, 303);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(175, 54);
            this.btnSave.TabIndex = 16;
            this.btnSave.Text = "Salvar";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnExit
            // 
            this.btnExit.Image = ((System.Drawing.Image)(resources.GetObject("btnExit.Image")));
            this.btnExit.Location = new System.Drawing.Point(684, 423);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(175, 54);
            this.btnExit.TabIndex = 17;
            this.btnExit.Text = "Sair";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnSaveAs
            // 
            this.btnSaveAs.Enabled = false;
            this.btnSaveAs.Image = ((System.Drawing.Image)(resources.GetObject("btnSaveAs.Image")));
            this.btnSaveAs.Location = new System.Drawing.Point(684, 363);
            this.btnSaveAs.Name = "btnSaveAs";
            this.btnSaveAs.Size = new System.Drawing.Size(175, 54);
            this.btnSaveAs.TabIndex = 18;
            this.btnSaveAs.Text = "Salvar como";
            this.btnSaveAs.UseVisualStyleBackColor = true;
            this.btnSaveAs.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // cmbMaxBlk
            // 
            this.cmbMaxBlk.FormattingEnabled = true;
            this.cmbMaxBlk.Items.AddRange(new object[] {
            "01",
            "02",
            "03",
            "04",
            "05"});
            this.cmbMaxBlk.Location = new System.Drawing.Point(584, 65);
            this.cmbMaxBlk.Name = "cmbMaxBlk";
            this.cmbMaxBlk.Size = new System.Drawing.Size(90, 21);
            this.cmbMaxBlk.TabIndex = 19;
            this.cmbMaxBlk.Text = "01";
            this.cmbMaxBlk.TextChanged += new System.EventHandler(this.cmbMaxBlk_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(536, 68);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(42, 13);
            this.label3.TabIndex = 20;
            this.label3.Text = "Blocos:";
            // 
            // ABECS_BCCreation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.ClientSize = new System.Drawing.Size(871, 489);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cmbMaxBlk);
            this.Controls.Add(this.btnSaveAs);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnRemoveTag);
            this.Controls.Add(this.btnAddTag);
            this.Controls.Add(this.btnOpenCmd);
            this.Controls.Add(this.tbCmdName);
            this.Controls.Add(this.btnNewCmd);
            this.Controls.Add(this.btnGenerate);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbCmdID);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "ABECS_BCCreation";
            this.Text = "Editor de Comando Biblioteca Compartilhada & ABECS";
            this.Load += new System.EventHandler(this.ABECS_BCCmdCreat_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbCmdID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Button btnNewCmd;
        private System.Windows.Forms.TextBox tbCmdName;
        private System.Windows.Forms.Button btnOpenCmd;
        private System.Windows.Forms.Button btnAddTag;
        private System.Windows.Forms.Button btnRemoveTag;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnSaveAs;
        private System.Windows.Forms.ComboBox cmbMaxBlk;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridViewComboBoxColumn CMD_BLK;
        private System.Windows.Forms.DataGridViewComboBoxColumn CMD_PARID;
        private System.Windows.Forms.DataGridViewTextBoxColumn CMD_PARLEN;
        private System.Windows.Forms.DataGridViewCheckBoxColumn CMD_HEX;
        private System.Windows.Forms.DataGridViewTextBoxColumn CMD_PAR;
    }
}