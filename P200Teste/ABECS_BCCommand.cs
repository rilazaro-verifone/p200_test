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
    public partial class ABECS_BCCommand : Form
    {
        private bool portOpenned = false;
        UARTComm UARTObj = new UARTComm();
        byte[] readBuff = new byte[2048];
        int bytesRead = 0;

        // CommandIDs Data Components
        DataSet dsCommandIDs = new DataSet();
        DataTable dtCommandIDs = new DataTable();
        // Fields Data Components
        DataSet dsFields = new DataSet();
        DataTable dtTags = new DataTable();

        public enum communicationWay
        {
            NONE = 0,
            SEND = 1,
            RECV = 2
        }

        private byte gWay = (byte)communicationWay.NONE;

        SerialPort sp = new SerialPort();

        public ABECS_BCCommand()
        {
            InitializeComponent();
        }

        private void ABECSComm_Load(object sender, EventArgs e)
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

            // Reads saved commands
            foreach (string file in Directory.EnumerateFiles(Constants.CommandsDirectory, "*.XML"))
            {
                string aux = "";

                aux = file.Replace(Constants.CommandsDirectory, "");
                aux = aux.Replace(".XML", "");
                this.comboBox1.Items.Add(aux);
            }

            // Reads Command
            dsCommandIDs.ReadXml(Constants.ConfigDirectory + Constants.CommandIDsFileName);

            dtCommandIDs = dsCommandIDs.Tables[0];

            // Reads Fields
            dsFields.ReadXml(Constants.ConfigDirectory + Constants.FieldsFileName);

            dtTags = dsFields.Tables[0];
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string fileName, strCmd;
            byte[] vbyCmdBuff = new byte[2048];
            int iLen = 0, i, numBlocks;
            DataSet dsCreatedCmd = new DataSet();
            DataTable dtCmdID = new DataTable();
            DataTable dtFields = new DataTable();

            dataGridView1.Rows.Clear();

            fileName = Constants.CommandsDirectory + comboBox1.Text + ".XML";

            if (!File.Exists(fileName))
            {
                MessageBox.Show("Erro na leitura do Comando!");
                return;
            }

            dsCreatedCmd.ReadXml(fileName);

            dtCmdID = dsCreatedCmd.Tables[0];

            strCmd = dtCmdID.Rows[0][0].ToString();
            numBlocks = Convert.ToInt32(dtCmdID.Rows[0][1]);

            if (dsCreatedCmd.Tables.Count > 1)
            {
                dtFields = dsCreatedCmd.Tables[1];

                for (i = 0; i < dtFields.Rows.Count; i++)
                {
                    dataGridView1.Rows.Add(dtFields.Rows[i][0], dtFields.Rows[i][1], dtFields.Rows[i][2], dtFields.Rows[i][3].ToString() == "0" ? false : true, dtFields.Rows[i][4]);
                }
            }

            generateCommand(strCmd, numBlocks, vbyCmdBuff, ref iLen);

            sendCommand(vbyCmdBuff, iLen);

            recResponse(1);

            recResponse(2048);
        }

        // ================================================================================
        // C O M M A N D   G E N E R A T E
        // ================================================================================
        public void generateCommand(string strCmd, int numBlocks, byte[] vbyCmdBuff, ref int iLen)
        {
            string strAux;
            int iBlock = 0, i;
            int iOffset = 0;
            int[] viOffset = new int[5];
            byte[,] vvbyBlockBuff = new byte[5, 999];
            DataRow[] results;

            vbyCmdBuff.Initialize();

            // Command ID
            results = dtCommandIDs.Select("[CMD_NAME] = '" + strCmd + "'");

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
            for (iBlock = 0; iBlock < numBlocks; iBlock++)
            {
                strAux = viOffset[iBlock].ToString("000");

                for (i = 0; i < strAux.Length; i++) vbyCmdBuff[iOffset++] = (byte)strAux[i];
                for (i = 0; i < viOffset[iBlock]; i++) vbyCmdBuff[iOffset++] = vvbyBlockBuff[iBlock, i];
            }

            iLen = iOffset;
        }

        // ================================================================================
        // Sends Command to PIN-Pad
        // ================================================================================
        private void sendCommand(byte[] command, int iLen)
        {
            byte[] writeBuff = new byte[2048];
            int i, iCount = 0;

            if (!portOpenned)
            {
                textBox1.Text = "port not openned";
                return;
            }

            writeBuff[iCount++] = (byte)protStart();

            for (i = 0; i < iLen; i++)
            {
                writeBuff[iCount++] = command[i];
            }

            writeBuff[iCount++] = (byte)protEnd();

            {   // SYN/ETB - CRC
                ushort usCRC = crcCalc(writeBuff, iCount);
                writeBuff[iCount++] = (byte)(usCRC / 0x100);
                writeBuff[iCount++] = (byte)(usCRC % 0x100);
            }

            insertDC3(writeBuff, ref iCount);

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
        // Protects DC3, SYN or ETB characters with DC3
        // ================================================================================
        private void insertDC3(byte[] writeBuff, ref int iCount)
        {
            byte[] auxBuff = new byte[2048];
            int i, iNewCount = 1;

            Array.Copy(writeBuff, 0, auxBuff, 0, iCount);

            for (i = 1; i < iCount - 3; i++)
            {
                if (auxBuff[i] == 0x13 || auxBuff[i] == 0x16 || auxBuff[i] == 0x17)
                {
                    writeBuff[iNewCount++] = 0x13;  // DC3
                    writeBuff[iNewCount++] = (byte)(auxBuff[i] + 0x20);
                }
                else
                {
                    writeBuff[iNewCount++] = auxBuff[i];
                }
            }
            writeBuff[iNewCount++] = auxBuff[i++];
            writeBuff[iNewCount++] = auxBuff[i++];
            writeBuff[iNewCount++] = auxBuff[i++];

            iCount = iNewCount;
        }

        // ================================================================================
        // Receives response from PIN-Pad
        // ================================================================================
        private void recResponse(int iMaxBytes)
        {
            CommTimer tmrComm = new CommTimer();

            if (portOpenned)
            {
                bytesRead = 0;

                tmrComm.Start(3000);

                while ((sp.BytesToRead == 0) && (tmrComm.timedout == false)) 
                { 
                    Application.DoEvents(); 
                }

                while (sp.BytesToRead > 0 && bytesRead < iMaxBytes)
                {
                    byte[] inbyte = new byte[1];          
            
                    sp.Read(inbyte, 0, 1);
                    
                    if (inbyte.Length > 0)
                    {
                        readBuff[bytesRead++] = (byte)inbyte.GetValue(0);
                    }
                }

                if (bytesRead > 0)
                {
                    displayComm((byte)communicationWay.RECV, readBuff, bytesRead);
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

        private void button3_Click(object sender, EventArgs e)
        {
            sendByte(0x06); // ACK
        }

        private void button4_Click(object sender, EventArgs e)
        {
            sendByte(0x15); // NAK
        }

        private void button5_Click(object sender, EventArgs e)
        {
            sendByte(0x04); // EOT
        }

        private void button7_Click(object sender, EventArgs e)
        {
            sendByte(0x18); // CAN
        }

        private void button8_Click(object sender, EventArgs e)
        {
            sendByte(0x05); // ENQ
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
            interpretBuffer();
        }

        private void cleanDC3()
        {
            byte[] auxBuff = new byte[2048];
            int i, newOffset = 0;

            Array.Copy(readBuff, 0, auxBuff, 0, bytesRead);

            for (i = 0; i < bytesRead; i++)
            {
                if (auxBuff[i] == 0x13 && (auxBuff[i + 1] == 0x33 || auxBuff[i + 1] == 0x36 || auxBuff[i + 1] == 0x37))
                {
                    readBuff[newOffset++] = (byte)(auxBuff[i + 1] - 0x20);
                }
                else
                {
                    readBuff[newOffset++] = auxBuff[i];
                }
            }
            bytesRead = newOffset;
        }

        private void interpretBuffer()
        {
            int i,  iBlockNumber = 0, iBlockSize, iOffset = 0, iBlockOffset = 0, iTagSize;
            string textDisplay = "", strCmd;

            if (readBuff[0] != 0x16)
            {   // Not a SYN
                MessageBox.Show("Formato Desconhecido!", "Interpretação da Resposta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            cleanDC3();

            strCmd = Encoding.UTF8.GetString(readBuff, 1, 3);
            textDisplay += "Comando = " + strCmd + "\n";
            textDisplay += "Status = " + Encoding.UTF8.GetString(readBuff, 4, 3) + "\n\n";

            iOffset = 7;

            while (iOffset < bytesRead - 3)
            {
                iBlockSize = Convert.ToInt32(Encoding.UTF8.GetString(readBuff, iOffset, 3));

                iOffset += 3;

                textDisplay += "Tamanho do Bloco " + (++iBlockNumber).ToString() + " = " + iBlockSize.ToString() + "\n";

                iBlockOffset = 0;

                if (isABECSCommand(strCmd))
                {
                    for (; ; )
                    {
                        textDisplay += "-> Tag = " + readBuff[iOffset + iBlockOffset].ToString("X2") + readBuff[iOffset + iBlockOffset + 1].ToString("X2") + " - Tam = ";

                        iBlockOffset += 2;

                        iTagSize = readBuff[iOffset + iBlockOffset] * 0x100 + readBuff[iOffset + iBlockOffset + 1];

                        iBlockOffset += 2;

                        textDisplay += iTagSize.ToString() + " - Valor = ";

                        for (i = 0; i < iTagSize; i++)
                        {
                            textDisplay += readBuff[i + iOffset + iBlockOffset].ToString("X2") + " ";
                        }
                        iBlockOffset += iTagSize;

                        textDisplay += "\n";

                        if (iBlockOffset >= iBlockSize) break;
                    }
                }
                else
                {
                    // Not ABECS command
                    for (iBlockOffset = 0; iBlockOffset < iBlockSize; iBlockOffset++)
                    {
                        textDisplay += readBuff[iBlockOffset + iOffset].ToString("X2") + " ";
                    }
                }
                iOffset += iBlockOffset;
            }

            MessageBox.Show(textDisplay, "Interpretação da Resposta", MessageBoxButtons.OK, MessageBoxIcon.None);

        }

        private bool isABECSCommand(string strCmd)
        {   // To be implemented - reading from XML
            if (strCmd.Equals("GIX")) return true;
            if (strCmd.Equals("GCX")) return true;
            if (strCmd.Equals("GOX")) return true;
            if (strCmd.Equals("FCX")) return true;

            return false;
        }

        private String byte2String(int iOffset, int iLen)
        {
            string strResult = "";

            strResult += Encoding.UTF8.GetString(readBuff, iOffset, iLen);
            
            return strResult;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            recResponse(2048);
        }
    }
}
