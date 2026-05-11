using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.IO.Ports;

namespace XMLData
{
    public partial class ABECS_BCInit : Form
    {
        private bool portOpenned = false;
        private bool gbCancel = false;
        UARTComm UARTObj = new UARTComm();

        public enum communicationWay
        {
            NONE = 0,
            SEND = 1,
            RECV = 2
        }

        private byte gWay = (byte)communicationWay.NONE;

        SerialPort sp = new SerialPort();

        public ABECS_BCInit()
        {
            InitializeComponent();
        }

        private void ABECSInit_Load(object sender, EventArgs e)
        {
            UARTObj.readConfig();

            //sp.PortName = "COM1";
            sp.PortName = UARTObj.strCOM;
            textBox1.Text = "Port = " + sp.PortName;

            //sp.BaudRate = 19200;
            sp.BaudRate = Convert.ToInt32(UARTObj.strBaudRate);
            textBox1.Text += "\r\nBaud Rate = " + sp.BaudRate.ToString();

            //sp.DataBits = 8;
            sp.DataBits = Convert.ToInt32(UARTObj.strDataBits);
            textBox1.Text += "\r\nData Bits = " + sp.DataBits.ToString();
            
            //sp.Parity = Parity.None;
            if (UARTObj.strParity.Equals("PAR"))
                sp.Parity = Parity.Even;
            else if (UARTObj.strParity.Equals("IMPAR"))
                sp.Parity = Parity.Odd;
            else
                sp.Parity = Parity.None;
            textBox1.Text += "\r\nParity = " + sp.Parity.ToString();
            textBox1.Text += "\r\n";

            try
            {
                //open serial port
                sp.Open();
                //set read time out to 500 ms
                sp.ReadTimeout = 500;
                //textBox1.Text += "\r\nReadTimeout = " + sp.ReadTimeout.ToString();
            }
            catch (System.Exception ex)
            {
                textBox1.Text += ex.Message;
            }
            portOpenned = true;

            // Reads init files
            foreach (string file in Directory.EnumerateFiles(Constants.InitsDirectory, "*.XML"))
            {
                string aux = "";

                aux = file.Replace(Constants.InitsDirectory, "");
                aux = aux.Replace(".XML", "");
                this.comboBox1.Items.Add(aux);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string fileName, command;
            int i;
            DataSet dsInit = new DataSet();
            DataTable dtInitConfig = new DataTable();
            DataTable dtAIDs = new DataTable();
            DataTable dtPKs = new DataTable();

            fileName = Constants.InitsDirectory + comboBox1.Text + ".XML";

            if (!File.Exists(fileName))
            {
                MessageBox.Show("Erro na leitura da Inicialização!");
                return;
            }

            dsInit.ReadXml(fileName);

            dtInitConfig = dsInit.Tables[0];
            dtAIDs = dsInit.Tables[1];
            dtPKs = dsInit.Tables[2];

            command = "OPN000";

            sendCommand(command);

            recResponse(1);

            recResponse(2048);

            command = "TLI012" + dtInitConfig.Rows[0][0].ToString().Substring(0, 2) + dtInitConfig.Rows[0][1].ToString();

            sendCommand(command);

            recResponse(1);

            recResponse(2048);

            for (i = 0; i < dtAIDs.Rows.Count; i++)
            {
                string tempRecord = "";
                string AIDRecord = "";

                if (gbCancel) break;

                loadAIDRecord(dtAIDs.Rows[i][2].ToString(), ref AIDRecord);
                
                tempRecord = "1" + dtAIDs.Rows[i][0].ToString() + dtAIDs.Rows[i][1].ToString() + AIDRecord;

                command = "TLR" + (tempRecord.Length + 5).ToString("000") + "01" + (tempRecord.Length + 3).ToString("000") + tempRecord;

                sendCommand(command);

                recResponse(1);

                recResponse(2048);
            }

            for (i = 0; i < dtPKs.Rows.Count; i++)
            {
                string tempRecord = "";
                string PKRecord = "";

                if (gbCancel) break;

                loadPKRecord(dtPKs.Rows[i][2].ToString(), ref PKRecord);

                tempRecord = "2" + dtPKs.Rows[i][0].ToString() + dtPKs.Rows[i][1].ToString() + PKRecord;

                command = "TLR" + (tempRecord.Length + 5).ToString("000") + "01" + (tempRecord.Length + 3).ToString("000") + tempRecord;

                sendCommand(command);

                recResponse(1);

                recResponse(2048);
            }

            if (gbCancel)
            {
                MessageBox.Show("Cancelado!");
                return;
            }

            command = "TLE000";

            sendCommand(command);

            recResponse(1);

            recResponse(2048);
        }

        // ================================================================================
        // Reads AID from XML based on its name
        // ================================================================================
        public void loadAIDRecord(string AIDName, ref string AIDRecord)
        {
            DataSet dsAIDBase = new DataSet();
            DataTable dtAIDBase = new DataTable();

            if (!File.Exists(Constants.ConfigDirectory + Constants.AIDsFileName))
            {
                MessageBox.Show("Erro na leitura dos AIDs!");
                return;
            }

            dsAIDBase.ReadXml(Constants.ConfigDirectory + Constants.AIDsFileName);

            dtAIDBase = dsAIDBase.Tables[0];

            DataRow[] result = dtAIDBase.Select("AID_NAME = '" + AIDName + "'");

            if (result.Length > 0)
            {
                AIDRecord = result[0][1].ToString();
            }
        }

        // ================================================================================
        // Reads PK from XML based on its name
        // ================================================================================
        public void loadPKRecord(string PKName, ref string PKRecord)
        {
            DataSet dsPKBase = new DataSet();
            DataTable dtPKBase = new DataTable();

            if (!File.Exists(Constants.ConfigDirectory + Constants.PKsFileName))
            {
                MessageBox.Show("Erro na leitura das PKs!");
                return;
            }

            dsPKBase.ReadXml(Constants.ConfigDirectory + Constants.PKsFileName);

            dtPKBase = dsPKBase.Tables[0];

            DataRow[] result = dtPKBase.Select("PK_NAME = '" + PKName + "'");

            if (result.Length > 0)
            {
                PKRecord = result[0][1].ToString();
            }
        }

        // ================================================================================
        // Sends Command to PIN-Pad
        // ================================================================================
        private void sendCommand(string command)
        {
            byte[] writeBuff = new byte[2048];
            int i, iCount = 0;

            if (!portOpenned)
            {
                textBox1.Text = "port not openned";
                return;
            }

            writeBuff[iCount++] = (byte)protStart();

            for (i = 0; i < command.Length; i++)
            {
                writeBuff[iCount++] = (byte)command[i];
            }

            writeBuff[iCount++] = (byte)protEnd();

            {   // SYN/ETB - CRC
                ushort usCRC = crcCalc(writeBuff, iCount);
                writeBuff[iCount++] = (byte)(usCRC / 0x100);
                writeBuff[iCount++] = (byte)(usCRC % 0x100);
            }

            try
            {
                sp.Write(writeBuff, 0, iCount);
            }
            catch (System.Exception ex)
            {
                textBox1.Text = ex.Message;
            }

            displayComm((byte)communicationWay.SEND, writeBuff, iCount);
        }

        // ================================================================================
        // Receives response from PIN-Pad
        // ================================================================================
        private void recResponse(int iMaxBytes)
        {
            byte[] readBuff = null;
            int iRead = 0;
            CommTimer tmrComm = new CommTimer();
            readBuff = new byte[2048];

            if (portOpenned)
            {
                tmrComm.Start(3000);

                while ((sp.BytesToRead == 0) && (tmrComm.timedout == false)) 
                { 
                    Application.DoEvents(); 
                }

                while (sp.BytesToRead > 0 && iRead < iMaxBytes)
                {
                    byte[] inbyte = new byte[1];          
            
                    sp.Read(inbyte, 0, 1);
                    
                    if (inbyte.Length > 0)
                    {
                        readBuff[iRead++] = (byte)inbyte.GetValue(0);
                    }
                }

                if (iRead > 0)
                {
                    displayComm((byte)communicationWay.RECV, readBuff, iRead);
                }
            }
            tmrComm.tmrComm.Dispose();

            // Buffer Clearing - may be useful sometime
            //sp.DiscardInBuffer(); 
            //sp.DiscardOutBuffer(); 
        }

        // ================================================================================
        // Displays communication trace
        // ================================================================================
        private void displayComm(byte way, byte[] commBuff, int iLen)
        {
	        int i;
	        string traceAscBuff = "";
	        string traceHexBuff = "";

	        if (iLen > 0)
	        {	
                if (gWay != way)
                {
                    gWay = way;
                    switch (way)
                    {
                        case (byte)communicationWay.RECV:
                            textBox1.Text += "\r\nRECV:";
                            break;
                        case (byte)communicationWay.SEND:
                            textBox1.Text += "\r\nSEND:";
                            break;
                    }
                }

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

        private byte lrcByte(byte[] commBuff, int iLen)
        {
            int i;
            byte byLrc = 0;

            for (i = 1; i < iLen; i++)
            {
                byLrc = byLrc ^= (byte)commBuff[i];
            }
            return byLrc;
        }

        private byte protStart()
        {
            return 0x16;  // SYN/ETB
        }

        private byte protEnd()
        {
            return 0x17;  // SYN/ETB
        }

        private void sendByte(byte byB)
        {
            byte[] writeBuff = new byte[1];
            writeBuff[0] = (byte)byB;
            try
            {
                sp.Write(writeBuff, 0, 1);
            }
            catch (System.Exception ex)
            {
                textBox1.Text = ex.Message;
                return;
            }

            displayComm((byte)communicationWay.SEND, writeBuff, 1);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
        }

        private void button9_Click(object sender, EventArgs e)
        {
            sp.Close();
            this.Close();
        }

        /**************************************************************************
         usCRC_Calc
         --------------------------------------------------------------------------
         Calculates the new CRC based in one message byte.

         Return: new CRC

         **************************************************************************/
        private ushort usCRC_Calc (byte cMessageByte, ushort usCRC)
        {
            int i;
            ushort usData;
            // CRC_MASK = 0x1021   /* x^16 + x^12 + x^5 + x^0 */

            usData = (ushort)(((ushort)cMessageByte) << 8);

            for (i = 0; i < 8; i++, usData <<= 1)
            {
                if (((usCRC ^ usData) & 0x8000) != 0)
                    usCRC = (ushort)((usCRC << 1) ^ 0x1021);
                else
                    usCRC <<= 1;
            }

            return usCRC;
        }

        private ushort crcCalc(byte[] commBuff, int iLen)
        {
            int i;
            ushort usCrc = 0;

            for (i = 1; i < iLen; i++)
            {
                usCrc = usCRC_Calc (commBuff[i], usCrc);
            }
            return usCrc;
        }

        private void ABECSComm_FormClosing_1(object sender, FormClosingEventArgs e)
        {
            //if (string.Equals((sender as Button).Name, @"button9"))
                // Do something proper to CloseButton.
                sp.Close();
            //else
                // Then assume that X has been clicked and act accordingly.
                //sp.Close();
        }

        private void newABECSCmd_Click(object sender, EventArgs e)
        {
        }

        private void button2_Click(object sender, EventArgs e)
        {
            gbCancel = true;
        }
    }
}
