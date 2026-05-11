namespace XMLData
{
    partial class InitCreation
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InitCreation));
            this.openInitBtn = new System.Windows.Forms.Button();
            this.newInitBtn = new System.Windows.Forms.Button();
            this.tbInitName = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tbTimeStamp = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.btnRemPK = new System.Windows.Forms.Button();
            this.dataGridView3 = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.btnAddPK = new System.Windows.Forms.Button();
            this.btnAddAID = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Rede = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.Reg = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.Aplicacao = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.btnRemAID = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.cmbAcq = new System.Windows.Forms.ComboBox();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnSaveAs = new System.Windows.Forms.Button();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // openInitBtn
            // 
            this.openInitBtn.Image = ((System.Drawing.Image)(resources.GetObject("openInitBtn.Image")));
            this.openInitBtn.Location = new System.Drawing.Point(842, 74);
            this.openInitBtn.Name = "openInitBtn";
            this.openInitBtn.Size = new System.Drawing.Size(160, 52);
            this.openInitBtn.TabIndex = 39;
            this.openInitBtn.Text = "Abrir Inicialização";
            this.openInitBtn.UseVisualStyleBackColor = true;
            this.openInitBtn.Click += new System.EventHandler(this.openInitBtn_Click);
            // 
            // newInitBtn
            // 
            this.newInitBtn.Image = ((System.Drawing.Image)(resources.GetObject("newInitBtn.Image")));
            this.newInitBtn.Location = new System.Drawing.Point(842, 12);
            this.newInitBtn.Name = "newInitBtn";
            this.newInitBtn.Size = new System.Drawing.Size(160, 56);
            this.newInitBtn.TabIndex = 38;
            this.newInitBtn.Text = "Nova Inicialização";
            this.newInitBtn.UseVisualStyleBackColor = true;
            this.newInitBtn.Click += new System.EventHandler(this.newInitBtn_Click);
            // 
            // tbInitName
            // 
            this.tbInitName.Enabled = false;
            this.tbInitName.Location = new System.Drawing.Point(143, 31);
            this.tbInitName.Name = "tbInitName";
            this.tbInitName.Size = new System.Drawing.Size(679, 20);
            this.tbInitName.TabIndex = 37;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(23, 34);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(114, 13);
            this.label5.TabIndex = 36;
            this.label5.Text = "Nome da Inicialização:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(23, 74);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(90, 13);
            this.label2.TabIndex = 42;
            this.label2.Text = "Rede Adquirente:";
            // 
            // tbTimeStamp
            // 
            this.tbTimeStamp.Enabled = false;
            this.tbTimeStamp.Location = new System.Drawing.Point(569, 75);
            this.tbTimeStamp.Name = "tbTimeStamp";
            this.tbTimeStamp.Size = new System.Drawing.Size(253, 20);
            this.tbTimeStamp.TabIndex = 46;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(490, 75);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(66, 13);
            this.label3.TabIndex = 45;
            this.label3.Text = "Time Stamp:";
            // 
            // panel3
            // 
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel3.Controls.Add(this.label6);
            this.panel3.Controls.Add(this.btnRemPK);
            this.panel3.Controls.Add(this.dataGridView3);
            this.panel3.Controls.Add(this.btnAddPK);
            this.panel3.Location = new System.Drawing.Point(17, 341);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1006, 191);
            this.panel3.TabIndex = 50;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(23, 11);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(26, 13);
            this.label6.TabIndex = 41;
            this.label6.Text = "PKs";
            // 
            // btnRemPK
            // 
            this.btnRemPK.Enabled = false;
            this.btnRemPK.Image = ((System.Drawing.Image)(resources.GetObject("btnRemPK.Image")));
            this.btnRemPK.Location = new System.Drawing.Point(828, 99);
            this.btnRemPK.Name = "btnRemPK";
            this.btnRemPK.Size = new System.Drawing.Size(155, 54);
            this.btnRemPK.TabIndex = 48;
            this.btnRemPK.Text = "remover PK";
            this.btnRemPK.UseVisualStyleBackColor = true;
            this.btnRemPK.Click += new System.EventHandler(this.btnRemPK_Click);
            // 
            // dataGridView3
            // 
            this.dataGridView3.AllowUserToAddRows = false;
            this.dataGridView3.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.dataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView3.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6});
            this.dataGridView3.Enabled = false;
            this.dataGridView3.Location = new System.Drawing.Point(17, 27);
            this.dataGridView3.Name = "dataGridView3";
            this.dataGridView3.Size = new System.Drawing.Size(784, 150);
            this.dataGridView3.TabIndex = 40;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.HeaderText = "Rede";
            this.dataGridViewTextBoxColumn4.Items.AddRange(new object[] {
            "01",
            "02",
            "03",
            "04",
            "05",
            "06",
            "07",
            "08",
            "09",
            "10",
            "11",
            "12",
            "13",
            "14",
            "15",
            "16",
            "17",
            "18",
            "19",
            "20"});
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewTextBoxColumn4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.dataGridViewTextBoxColumn4.Width = 70;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.HeaderText = "Reg";
            this.dataGridViewTextBoxColumn5.Items.AddRange(new object[] {
            "01",
            "02",
            "03",
            "04",
            "05",
            "06",
            "07",
            "08",
            "09",
            "10",
            "11",
            "12",
            "13",
            "14",
            "15",
            "16",
            "17",
            "18",
            "19",
            "20",
            "21",
            "22",
            "23",
            "24",
            "25",
            "26",
            "27",
            "28",
            "29",
            "30",
            "31",
            "32",
            "33",
            "34",
            "35",
            "36",
            "37",
            "38",
            "39",
            "40",
            "41",
            "42",
            "43",
            "44",
            "45",
            "46",
            "47",
            "48",
            "49",
            "50",
            "51",
            "52",
            "53",
            "54",
            "55",
            "56",
            "57",
            "58",
            "59",
            "60",
            "61",
            "62",
            "63",
            "64",
            "65",
            "66",
            "67",
            "68",
            "69",
            "70",
            "71",
            "72",
            "73",
            "74",
            "75",
            "76",
            "77",
            "78",
            "79",
            "80",
            "81",
            "82",
            "83",
            "84",
            "85",
            "86",
            "87",
            "88",
            "89",
            "90",
            "91",
            "92",
            "93",
            "94",
            "95",
            "96",
            "97",
            "98",
            "99"});
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewTextBoxColumn5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.dataGridViewTextBoxColumn5.Width = 70;
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.HeaderText = "Chave Pública";
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            this.dataGridViewTextBoxColumn6.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewTextBoxColumn6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.dataGridViewTextBoxColumn6.Width = 600;
            // 
            // btnAddPK
            // 
            this.btnAddPK.Enabled = false;
            this.btnAddPK.Image = ((System.Drawing.Image)(resources.GetObject("btnAddPK.Image")));
            this.btnAddPK.Location = new System.Drawing.Point(828, 27);
            this.btnAddPK.Name = "btnAddPK";
            this.btnAddPK.Size = new System.Drawing.Size(155, 54);
            this.btnAddPK.TabIndex = 47;
            this.btnAddPK.Text = "adicionar PK";
            this.btnAddPK.UseVisualStyleBackColor = true;
            this.btnAddPK.Click += new System.EventHandler(this.btnAddPK_Click);
            // 
            // btnAddAID
            // 
            this.btnAddAID.Enabled = false;
            this.btnAddAID.Image = ((System.Drawing.Image)(resources.GetObject("btnAddAID.Image")));
            this.btnAddAID.Location = new System.Drawing.Point(828, 27);
            this.btnAddAID.Name = "btnAddAID";
            this.btnAddAID.Size = new System.Drawing.Size(155, 54);
            this.btnAddAID.TabIndex = 47;
            this.btnAddAID.Text = "adicicionar AID";
            this.btnAddAID.UseVisualStyleBackColor = true;
            this.btnAddAID.Click += new System.EventHandler(this.btnAddAID_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Rede,
            this.Reg,
            this.Aplicacao});
            this.dataGridView1.Enabled = false;
            this.dataGridView1.Location = new System.Drawing.Point(17, 27);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(784, 150);
            this.dataGridView1.TabIndex = 40;
            // 
            // Rede
            // 
            this.Rede.HeaderText = "Rede";
            this.Rede.Items.AddRange(new object[] {
            "01",
            "02",
            "03",
            "04",
            "05",
            "06",
            "07",
            "08",
            "09",
            "10",
            "11",
            "12",
            "13",
            "14",
            "15",
            "16",
            "17",
            "18",
            "19",
            "20"});
            this.Rede.Name = "Rede";
            this.Rede.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Rede.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.Rede.Width = 70;
            // 
            // Reg
            // 
            this.Reg.HeaderText = "Reg";
            this.Reg.Items.AddRange(new object[] {
            "01",
            "02",
            "03",
            "04",
            "05",
            "06",
            "07",
            "08",
            "09",
            "10",
            "11",
            "12",
            "13",
            "14",
            "15",
            "16",
            "17",
            "18",
            "19",
            "20",
            "21",
            "22",
            "23",
            "24",
            "25",
            "26",
            "27",
            "28",
            "29",
            "30",
            "31",
            "32",
            "33",
            "34",
            "35",
            "36",
            "37",
            "38",
            "39",
            "40",
            "41",
            "42",
            "43",
            "44",
            "45",
            "46",
            "47",
            "48",
            "49",
            "50",
            "51",
            "52",
            "53",
            "54",
            "55",
            "56",
            "57",
            "58",
            "59",
            "60",
            "61",
            "62",
            "63",
            "64",
            "65",
            "66",
            "67",
            "68",
            "69",
            "70",
            "71",
            "72",
            "73",
            "74",
            "75",
            "76",
            "77",
            "78",
            "79",
            "80",
            "81",
            "82",
            "83",
            "84",
            "85",
            "86",
            "87",
            "88",
            "89",
            "90",
            "91",
            "92",
            "93",
            "94",
            "95",
            "96",
            "97",
            "98",
            "99"});
            this.Reg.Name = "Reg";
            this.Reg.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Reg.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.Reg.Width = 70;
            // 
            // Aplicacao
            // 
            this.Aplicacao.HeaderText = "Aplicação";
            this.Aplicacao.Name = "Aplicacao";
            this.Aplicacao.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Aplicacao.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.Aplicacao.Width = 600;
            // 
            // btnRemAID
            // 
            this.btnRemAID.Enabled = false;
            this.btnRemAID.Image = ((System.Drawing.Image)(resources.GetObject("btnRemAID.Image")));
            this.btnRemAID.Location = new System.Drawing.Point(828, 99);
            this.btnRemAID.Name = "btnRemAID";
            this.btnRemAID.Size = new System.Drawing.Size(155, 54);
            this.btnRemAID.TabIndex = 48;
            this.btnRemAID.Text = "remover AID";
            this.btnRemAID.UseVisualStyleBackColor = true;
            this.btnRemAID.Click += new System.EventHandler(this.btnRemAID_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(23, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(30, 13);
            this.label1.TabIndex = 41;
            this.label1.Text = "AIDs";
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.btnRemAID);
            this.panel1.Controls.Add(this.dataGridView1);
            this.panel1.Controls.Add(this.btnAddAID);
            this.panel1.Location = new System.Drawing.Point(17, 145);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1006, 190);
            this.panel1.TabIndex = 49;
            // 
            // cmbAcq
            // 
            this.cmbAcq.Enabled = false;
            this.cmbAcq.FormattingEnabled = true;
            this.cmbAcq.Items.AddRange(new object[] {
            "01 - AMEX",
            "02 - REDE",
            "03 - CIELO",
            "04",
            "05",
            "06",
            "07",
            "08",
            "09",
            "10",
            "11",
            "12",
            "13",
            "14",
            "15",
            "16",
            "17",
            "18",
            "19",
            "20"});
            this.cmbAcq.Location = new System.Drawing.Point(143, 72);
            this.cmbAcq.Name = "cmbAcq";
            this.cmbAcq.Size = new System.Drawing.Size(323, 21);
            this.cmbAcq.TabIndex = 51;
            // 
            // btnExit
            // 
            this.btnExit.Image = ((System.Drawing.Image)(resources.GetObject("btnExit.Image")));
            this.btnExit.Location = new System.Drawing.Point(847, 538);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(155, 54);
            this.btnExit.TabIndex = 52;
            this.btnExit.Text = "Sair";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnSave
            // 
            this.btnSave.Enabled = false;
            this.btnSave.Image = ((System.Drawing.Image)(resources.GetObject("btnSave.Image")));
            this.btnSave.Location = new System.Drawing.Point(481, 538);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(155, 54);
            this.btnSave.TabIndex = 53;
            this.btnSave.Text = "Salvar";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnSaveAs
            // 
            this.btnSaveAs.Enabled = false;
            this.btnSaveAs.Image = ((System.Drawing.Image)(resources.GetObject("btnSaveAs.Image")));
            this.btnSaveAs.Location = new System.Drawing.Point(665, 538);
            this.btnSaveAs.Name = "btnSaveAs";
            this.btnSaveAs.Size = new System.Drawing.Size(155, 54);
            this.btnSaveAs.TabIndex = 54;
            this.btnSaveAs.Text = "Salvar Como";
            this.btnSaveAs.UseVisualStyleBackColor = true;
            this.btnSaveAs.Click += new System.EventHandler(this.btnSaveAs_Click);
            // 
            // InitCreation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.ClientSize = new System.Drawing.Size(1035, 604);
            this.Controls.Add(this.btnSaveAs);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.cmbAcq);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.tbTimeStamp);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.openInitBtn);
            this.Controls.Add(this.newInitBtn);
            this.Controls.Add(this.tbInitName);
            this.Controls.Add(this.label5);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "InitCreation";
            this.Text = "Editor de Inicializações";
            this.Load += new System.EventHandler(this.InitCreation_Load);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button openInitBtn;
        private System.Windows.Forms.Button newInitBtn;
        private System.Windows.Forms.TextBox tbInitName;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbTimeStamp;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnRemPK;
        private System.Windows.Forms.DataGridView dataGridView3;
        private System.Windows.Forms.Button btnAddPK;
        private System.Windows.Forms.Button btnAddAID;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnRemAID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ComboBox cmbAcq;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnSaveAs;
        private System.Windows.Forms.DataGridViewComboBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewComboBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewComboBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.DataGridViewComboBoxColumn Rede;
        private System.Windows.Forms.DataGridViewComboBoxColumn Reg;
        private System.Windows.Forms.DataGridViewComboBoxColumn Aplicacao;
    }
}