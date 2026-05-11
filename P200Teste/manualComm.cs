using System;
using System.Threading;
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
    public partial class testWindow : Form
    {
        private bool portOpenned = false;
        UARTComm UARTObj = new UARTComm();
        byte[] readBuff = new byte[2048];
        string LogFileName;
        System.IO.StreamWriter LogFile;

        public enum communicationWay
        {
            NONE = 0,
            SEND = 1,
            RECV = 2
        }
        public enum protocolTypes
        {
            NONE = 0,
            SYN = 1,
            STX = 2
        }

        private byte gWay = (byte)communicationWay.NONE;

        SerialPort sp = new SerialPort();

        private byte gProtocolUsed = (byte)protocolTypes.SYN;

        public testWindow()
        {
            InitializeComponent();
        }

        private void manualComm_Load(object sender, EventArgs e)
        {
            UARTObj.readConfig();
            int i;
            bool bOK = false;
            var time = DateTime.Now;

            //sp.PortName = "COM1";
            sp.PortName = UARTObj.strCOM;
            //textBox1.Text = "Port = " + sp.PortName;

            //sp.BaudRate = 19200;
            sp.BaudRate = Convert.ToInt32(UARTObj.strBaudRate);
            //textBox1.Text += "\r\nBaud Rate = " + sp.BaudRate.ToString();

            //sp.DataBits = 8;
            sp.DataBits = Convert.ToInt32(UARTObj.strDataBits);
            //textBox1.Text += "\r\nData Bits = " + sp.DataBits.ToString();
            
            //sp.Parity = Parity.None;
            if (UARTObj.strParity.Equals("PAR"))
                sp.Parity = Parity.Even;
            else if (UARTObj.strParity.Equals("IMPAR"))
                sp.Parity = Parity.Odd;
            else
                sp.Parity = Parity.None;
            //textBox1.Text += "\r\nParity = " + sp.Parity.ToString();
            //textBox1.Text += "\r\n";

            if (UARTObj.strCOM.Equals("AUTO"))
            {
                for (i = 1; i <= 20; i++)
                {
                    bool bPortExists = true;
                    string PortName = "COM" + i.ToString();
                    sp.PortName = PortName;

                    try
                    {
                        //open serial port
                        sp.Open();
                        //set read time out to 500 ms
                        sp.ReadTimeout = 500;
                        //textBox1.Text += "\r\nReadTimeout = " + sp.ReadTimeout.ToString();
                    }
                    catch (System.Exception /*ex*/)
                    {
                        //textBox1.Text += ex.Message;
                        bPortExists = false;
                    }
                    if (bPortExists)
                    {
                        string command, response;
                        //textBox1.Text += "\r\n" + PortName;
                        portOpenned = true;
                        command = "OPN";
                        response = send_receive(command, 2);
                        if (response.Length == 7 && response.Equals("TIMEOUT")) bPortExists = false;
                    }
                    if (bPortExists)
                    {
                        //textBox1.Text += " OK!";
                        bOK = true;
                    }

                    if (bOK)
                    {
                        break;
                    }
                    else
                    {
                        sp.Close();
                        portOpenned = false;
                    }
                }
            }
            else
            { 
                sp.PortName = UARTObj.strCOM;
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
            }
            string formattedTime2 = time.ToString("yyyyMMdd");
            LogFileName = "LOGS\\" + formattedTime2 + ".txt";

            bool bTitle = true;

            if (File.Exists(LogFileName)) bTitle = false;

            LogFile = new System.IO.StreamWriter(LogFileName, append: true);

            if (bTitle) LogFile.WriteLine("VERIFONE P200 TESTE");
        }

        private void button1_Click_ori(object sender, EventArgs e)
        {
            byte[] writeBuff = new byte[2048];
            int i, iCount = 0, iRead = 0;
            string command;

            if (!portOpenned)
            {
                textBox1.Text = "port not openned";
                return;
            }

            if (!noProtocol()) writeBuff[iCount++] = (byte)protStart();

            command = "OPN";

            for (i = 0; i < command.Length; i++)
            {
                writeBuff[iCount++] = (byte)command[i];
            }

            if (!noProtocol()) writeBuff[iCount++] = (byte)protEnd();

            if (!noProtocol())
            {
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

            Thread.Sleep(2000);

            try
            {
                iRead = sp.Read(readBuff, 0, 256);
            }
            catch (System.Exception /*ex*/)
            {
                //textBox1.Text += "\r\n" + ex.Message;
            }

            if (iRead > 0)
            {
                displayComm((byte)communicationWay.RECV, readBuff, iRead);
            }

            iCount = 0;
            command = "GIN00200";

            for (i = 0; i < command.Length; i++)
            {
                writeBuff[iCount++] = (byte)command[i];
            }

            if (!noProtocol()) writeBuff[iCount++] = (byte)protEnd();

            if (!noProtocol())
            {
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
        private String send_receive (String command, int seconds)
        {
            byte[] writeBuff = new byte[2048];
            int i, iCount = 0, iRead = 0, iLoops = 0;
            String response = "";
            bool bNewABECS = false;

            if (!portOpenned)
            {
                textBox1.Text = "port not openned";
                return response;
            }

            if (!noProtocol()) writeBuff[iCount++] = (byte)protStart();

            for (i = 0; i < command.Length; i++)
            {
                if (command[i].Equals('@'))
                {
                    String aux = command.Substring(i + 1, 2);
                    uint decval = Convert.ToUInt32(aux, 16);
                    writeBuff[iCount++] = Convert.ToByte(decval);
                    i += 2;
                    bNewABECS = true;
                }
                else
                {
                    writeBuff[iCount++] = (byte)command[i];
                }
            }

            if (!noProtocol()) writeBuff[iCount++] = (byte)protEnd();

            if (!noProtocol())
            {
                if (gProtocolUsed == (byte)protocolTypes.STX)
                {
                    writeBuff[iCount++] = lrcByte(writeBuff, iCount);
                }
                else
                {
                    ushort usCRC = crcCalc(writeBuff, iCount);
                    writeBuff[iCount++] = (byte)(usCRC / 0x100);
                    writeBuff[iCount++] = (byte)(usCRC % 0x100);
                }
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

            for (iLoops = 0;;iLoops++)
            {
                if (iLoops == seconds) return "TIMEOUT";

                Thread.Sleep(1000);

                try
                {
                    iRead = sp.Read(readBuff, 0, 2048);
                }
                catch (System.Exception /*ex*/)
                {
                    //textBox1.Text += "\r\n" + ex.Message;
                }

                if (iRead > 0)
                {
                    displayComm((byte)communicationWay.RECV, readBuff, iRead);

                    if (iRead == 1) continue;

                    response = "";

                    bool bStart = true;

                    for (i = 0; i < iRead; i++)
                    {
                        if (bStart && readBuff[i] == 0x06) continue;
                        bStart = false;

                        if (gProtocolUsed == (byte)protocolTypes.SYN)
                        {
                            if (readBuff[i] == 0x16) continue;
                            if (readBuff[i] == 0x17) break;
                        }
                        else
                        {
                            if (readBuff[i] == 0x02 || readBuff[i] == 0x04 || readBuff[i] == 0x06) continue;
                            if (readBuff[i] == 0x03) break;
                        }

                        // Cleans DC3
                        if (readBuff[i] == 0x13)
                        {
                            i++;
                            readBuff[i] -= 0x20;
                        }

                        if (response.Length >= 9 && bNewABECS)
                        {
                            StringBuilder hex = new StringBuilder(2);
                            hex.AppendFormat("{0:x2}", readBuff[i]);
                            
                            response += "@";
                            response += hex.ToString();
                        }
                        else
                        {
                            response += (char)readBuff[i];
                        }
                    }

                    break;
                }
            }
            return response;
        }

        private bool bTreatTimeout (String message)
        {
            String command;

            if (message.Length == 7 && message.Equals("TIMEOUT"))
            {
                MessageBox.Show("Teste Encerrado", "TEMPO ESGOTADO!");

                textBox1.Text += "\r\n[REPROVADO] TIMEOUT de comunicação";
                LogFile.WriteLine("[REPROVADO] TIMEOUT de comunicação");
                textBox1.ForeColor = System.Drawing.Color.Red;
                textBox1.Text += "\r\nPIN-Pad REPROVADO!";
                LogFile.WriteLine("PIN-Pad REPROVADO!");

                //               12345678901234561234567890123456
                command = "DSP032                                ";
                send_receive(command, 5);

                return true;
            }
            return false;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            String command, response, responseDsp;
            bool success = true;
            var time = DateTime.Now;
            char chDispTest;
            PPVersion PPVerObj = new PPVersion();
            PPKeys PPKeysObj = new PPKeys();
            String strMKTDESP = "0000000000000000000000000000000000000000000000000000000000000000";
            String strMKTDESD = "0000000000000000000000000000000000000000000000000000000000000000";
            String strDKPTTDESP = "0000000000000000000000000000000000000000000000000000000000000000";
            String strDKPTTDESD = "0000000000000000000000000000000000000000000000000000000000000000";

            this.KeyPreview = true;

            textBox1.ForeColor = System.Drawing.Color.Lime;

            string formattedTime = time.ToString("dd/MM/yyyy - hh:mm:ss");
            chDispTest = Convert.ToChar(formattedTime.Substring(20, 1));

            textBox1.Text = formattedTime;
            textBox1.Text += "\r\nComm=" + sp.PortName + "," + sp.BaudRate.ToString() + "," + sp.DataBits.ToString() + "," + sp.Parity.ToString();
            this.Refresh();

            LogFile.WriteLine("============================================================");

            // ======================================================
            // CONEXÃO PIN-PAD
            // ======================================================
            command = "OPN";
            response = send_receive(command, 5);
            if (bTreatTimeout(response)) return;

            if (response.Equals("OPN000"))
            {
                textBox1.Text += "\r\n[APROVADO] PIN-Pad conectado";
                LogFile.WriteLine("[APROVADO] PIN-Pad conectado");
            }
            else
            {
                success = false;
                textBox1.Text += "\r\n[REPROVADO] PIN-Pad não conectado (NOK)";
                LogFile.WriteLine("[REPROVADO] PIN-Pad não conectado(NOK)");
            }

            // ======================================================
            // PIN-PAD INFO
            // ======================================================
            command = "GIN00200";
            response = send_receive(command, 5);
            if (bTreatTimeout(response)) return;

            if (response.Substring(0,9).Equals("GIN000100"))
            {
                PPVerObj.readConfig();

                textBox1.Text += "\r\n[APROVADO] ";
                textBox1.Text += response.Substring(9, 80);

                string GINVendor = response.Substring(9, 20);
                string GINModel = response.Substring(29, 20);
                string GINFirmware = response.Substring(49, 20);
                string GINspecABECS = response.Substring(69, 4);
                string GINappVersion = response.Substring(73, 13);

                int matchesCount = 0;
                int higherCount = 0;
                int higherCountIndex = 0;


                // Counts the field matches for each Version record and takes the higher one
                for (int i = 0; i < PPVerObj.versionsCount; i++)
                {
                    matchesCount = 0;

                    if (GINVendor.Equals(PPVerObj.Vendor[i])) matchesCount++;
                    if (GINModel.Equals(PPVerObj.Model[i])) matchesCount++;
                    if (GINFirmware.Equals(PPVerObj.Firmware[i])) matchesCount++;
                    if (GINspecABECS.Equals(PPVerObj.specABECS[i])) matchesCount++;
                    if (GINappVersion.Equals(PPVerObj.appVersion[i])) matchesCount++;

                    if (matchesCount == 5) // Maximum
                    {
                        higherCountIndex = i;
                        break;
                    }
                    else
                    {
                        if (matchesCount > higherCount)
                        {
                            higherCount = matchesCount;
                            higherCountIndex = i;
                        }
                    }
                }

                if (GINVendor.Equals(PPVerObj.Vendor[higherCountIndex]))
                {
                    textBox1.Text += "\r\n[APROVADO] Fabricante: " + GINVendor;
                    LogFile.WriteLine("[APROVADO] Fabricante: " + GINVendor);
                }
                else
                {
                    success = false;
                    textBox1.Text += "\r\n[REPROVADO] Fabricante: " + GINVendor + " INVALIDO - Fabricante Esperado: " + PPVerObj.Vendor[higherCountIndex];
                    LogFile.WriteLine("[REPROVADO] Fabricante: " + GINVendor + " INVALIDO - Fabricante Esperado: " + PPVerObj.Vendor[higherCountIndex]);
                }

                if (GINModel.Equals(PPVerObj.Model[higherCountIndex]))
                {
                    textBox1.Text += "\r\n[APROVADO] Modelo: " + GINModel;
                    LogFile.WriteLine("[APROVADO] Modelo: " + GINModel);
                }
                else
                {
                    success = false;
                    textBox1.Text += "\r\n[REPROVADO] Modelo: " + GINModel + " INVALIDO - Modelo Esperado: " + PPVerObj.Model[higherCountIndex];
                    LogFile.WriteLine("[REPROVADO] Modelo: " + GINModel + " INVALIDO - Modelo Esperado: " + PPVerObj.Model[higherCountIndex]);
                }

                if (GINFirmware.Equals(PPVerObj.Firmware[higherCountIndex]))
                {
                    textBox1.Text += "\r\n[APROVADO] Firmware: " + GINFirmware;
                    LogFile.WriteLine("[APROVADO] Firmware: " + GINFirmware);
                }
                else
                {
                    success = false;
                    textBox1.Text += "\r\n[REPROVADO] Firmware: " + GINFirmware + " INVALIDO - Firmware Esperado: " + PPVerObj.Firmware[higherCountIndex];
                    LogFile.WriteLine("[REPROVADO] Firmware: " + GINFirmware + " INVALIDO - Firmware Esperado: " + PPVerObj.Firmware[higherCountIndex]);
                }

                if (GINspecABECS.Equals(PPVerObj.specABECS[higherCountIndex]))
                {
                    textBox1.Text += "\r\n[APROVADO] Spec ABECS: " + GINspecABECS;
                    LogFile.WriteLine("[APROVADO] Spec ABECS: " + GINspecABECS);
                }
                else
                {
                    success = false;
                    textBox1.Text += "\r\n[REPROVADO] Spec ABECS: " + GINspecABECS + " INVALIDA - Spec ABECS Esperada: " + PPVerObj.specABECS[higherCountIndex];
                    LogFile.WriteLine("[REPROVADO] Spec ABECS: " + GINspecABECS + " INVALIDA - Spec ABECS Esperada: " + PPVerObj.specABECS[higherCountIndex]);
                }

                if (GINappVersion.Equals(PPVerObj.appVersion[higherCountIndex]))
                {
                    textBox1.Text += "\r\n[APROVADO] APP: " + GINappVersion;
                    LogFile.WriteLine("[APROVADO] APP: " + GINappVersion);
                }
                else
                {
                    success = false;
                    textBox1.Text += "\r\n[REPROVADO] APP: " + GINappVersion + " INVALIDA - APP Esperada: " + PPVerObj.appVersion[higherCountIndex];
                    LogFile.WriteLine("[REPROVADO] APP: " + GINappVersion + " INVALIDA - APP Esperada: " + PPVerObj.appVersion[higherCountIndex]);
                }
            }
            else
            {
                success = false;
                textBox1.Text += "\r\n[REPROVADO] PIN-Pad info";
                LogFile.WriteLine("[REPROVADO] PIN-Pad info");
            }

            // ======================================================
            // NÚMERO DE SÉRIE
            // ======================================================
            //               12345678901234561234567890123456
            command = "DSP032Digite o S/N do PIN-Pad no PC   ";
            responseDsp = send_receive(command, 5);
            if (bTreatTimeout(responseDsp)) return;

            label1.Text = "Digite o Número de Série do PIN-Pad";
            this.Refresh();

            SN SNForm = new SN();

            SNForm.textBox1.Text = "";
            SNForm.ShowDialog();

            if (!SNForm.textBox1.Text.Contains("-") && SNForm.textBox1.Text.Length == 9)
            {
                string aux = SNForm.textBox1.Text.Substring(0, 3) + "-" + SNForm.textBox1.Text.Substring(3, 3) + "-" + SNForm.textBox1.Text.Substring(6, 3);
                SNForm.textBox1.Text = aux;
            }

            if (SNForm.textBox1.Text.Equals(response.Substring(89, 11)))
            {
                textBox1.Text += "\r\n[APROVADO] S/N: " + response.Substring(89, 11);
                LogFile.WriteLine("[APROVADO] S/N: " + response.Substring(89, 11));
            }
            else
            {
                success = false;
                textBox1.Text += "\r\n[REPROVADO] S/N - Digitado: " + SNForm.textBox1.Text + " - Lido do PP: " + response.Substring(89, 11);
                LogFile.WriteLine("[REPROVADO] S/N - Digitado: " + SNForm.textBox1.Text + " - Lido do PP: " + response.Substring(89, 11));
            }

            // ======================================================
            // PIN-PAD KEYS
            // ======================================================

            command = "DSP032Checando Chaves.   Aguarde...   ";
            responseDsp = send_receive(command, 5);
            if (bTreatTimeout(responseDsp)) return;

            label1.Text = "Checando Chaves. Aguarde...";
            this.Refresh();

            command = "GIX";
            response = send_receive(command, 5);
            if (bTreatTimeout(response)) return;

            if (response.Substring(0, 6).Equals("GIX000"))
            {
                int iOffset = 0;

                for (int j = 0; j < 2; j++)
                {
                    int iSize = Convert.ToInt32(response.Substring(6 + iOffset, 3));

                    for (int i = 0; i < iSize; i++)
                    {
                        //textBox1.Text += "[" + i + "," + Convert.ToString(response[9 + i], 16) + "]";

                        if (response[9 + iOffset + i] == '\x80')
                        {
                            switch (response[9 + iOffset + i + 1])
                            {
                                case '\x32':
                                    //textBox1.Text += "\r\n[PP_MKTDESP]=";
                                    strMKTDESP = response.Substring(9 + iOffset + i + 4, 64);
                                    //textBox1.Text += strMKTDESP;
                                    break;
                                case '\x33':
                                    //textBox1.Text += "\r\n[PP_MKTDESD]=";
                                    strMKTDESD = response.Substring(9 + iOffset + i + 4, 64);
                                    //textBox1.Text += strMKTDESD;
                                    break;
                                case '\x35':
                                    //textBox1.Text += "\r\n[PP_DKPTTDESP]=";
                                    strDKPTTDESP = response.Substring(9 + iOffset + i + 4, 64);
                                    //textBox1.Text += strDKPTTDESP;
                                    break;
                                case '\x36':
                                    //textBox1.Text += "\r\n[PP_DKPTTDESD]=";
                                    strDKPTTDESD = response.Substring(9 + iOffset + i + 4, 64);
                                    //textBox1.Text += strDKPTTDESD;
                                    break;
                                default:
                                    break;
                            }
                        }
                    }
                    iOffset = 3 + iSize;
                }
            }

            // ======================================================
            // Verificar Chaves Esperadas
            // ======================================================
            PPKeysObj.readConfig();

            if (PPKeysObj.keysCount > 0)
            {
                for (int iKey = 0; iKey < PPKeysObj.keysCount; iKey++)
                {
                    int keyType = 0;
                    bool bKeyFound = false;

                    if (PPKeysObj.KeyType[iKey].CompareTo("MS-DES PIN") == 0)
                        keyType = 0;
                    else if (PPKeysObj.KeyType[iKey].CompareTo("MS-DES DADOS") == 0)
                        keyType = 1;
                    else if (PPKeysObj.KeyType[iKey].CompareTo("MS-3DES PIN") == 0)
                        keyType = 2;
                    else if (PPKeysObj.KeyType[iKey].CompareTo("MS-3DES DADOS") == 0)
                        keyType = 3;
                    else if (PPKeysObj.KeyType[iKey].CompareTo("DUKPT-3DES PIN") == 0)
                        keyType = 4;
                    else if (PPKeysObj.KeyType[iKey].CompareTo("DUKPT-3DES DADOS") == 0)
                        keyType = 5;

                    switch (keyType)
                    {
                        case 0:
                        case 1:
                            // Checar chave DES de PIN ou dados
                            gProtocolUsed = (byte)protocolTypes.STX;
                            command = "04#" + PPKeysObj.Slot[iKey].ToString("D3");
                            response = send_receive(command, 5);
                            gProtocolUsed = (byte)protocolTypes.SYN;
                            if (response.Length >= 3 && response.Substring(0, 3).Equals("04F")) bKeyFound = true;
                            Thread.Sleep(500);
                            break;
                        case 2:
                            if (strMKTDESP[PPKeysObj.Slot[iKey]] == '1') bKeyFound = true;
                            break;
                        case 3:
                            if (strMKTDESD[PPKeysObj.Slot[iKey]] == '1') bKeyFound = true;
                            break;
                        case 4:
                            if (strDKPTTDESP[PPKeysObj.Slot[iKey]] == '1') bKeyFound = true;
                            break;
                        case 5:
                            if (strDKPTTDESD[PPKeysObj.Slot[iKey]] == '1') bKeyFound = true;
                            break;
                        default:
                            break;
                    }

                    string strKsiStat = "";

                    if (keyType == 4 || keyType == 5)   // DUKPT key
                    {
                        if (PPKeysObj.Ksi[iKey].Length > 0) // Ksi defined
                        {
                            strKsiStat = ", KSI=" + PPKeysObj.Ksi[iKey];

                            //command = string.Format("GDU0033{0,2}", PPKeysObj.Slot[iKey]);
                            command = "GIX006@00@01@00@02@" + (keyType == 4 ? "91" : "92") + "@" + PPKeysObj.Slot[iKey].ToString("X2");
                            response = send_receive(command, 5);
                            if (bTreatTimeout(response)) return;

                            if (response.Length >= 9 && response.Substring(0, 9).Equals("GIX000014"))
                            {
                                string strKsiRead = response.Substring(22, 2) + response.Substring(25, 2) + response.Substring(28, 2) + response.Substring(31, 2) + response.Substring(34, 2);

                                if (!strKsiRead.ToUpper().Equals(PPKeysObj.Ksi[iKey].ToUpper()))
                                {
                                    bKeyFound = false;
                                }
                            }
                            else
                            {   // Could not get the KSI
                                bKeyFound = false;
                            }
                        }
                    }

                    if (bKeyFound)
                    {
                        textBox1.Text += "\r\n[APROVADO] Chave de criptografia " + PPKeysObj.Alias[iKey].ToString() + strKsiStat + " encontrada!";
                        LogFile.WriteLine("[APROVADO] Chave de criptografia " + PPKeysObj.Alias[iKey].ToString() + strKsiStat + " encontrada!");
                    }
                    else
                    {
                        success = false;
                        textBox1.Text += "\r\n[REPROVADO] Chave de criptografia " + PPKeysObj.Alias[iKey].ToString() + strKsiStat + " NÃO encontrada!";
                        LogFile.WriteLine("[REPROVADO] Chave de criptografia " + PPKeysObj.Alias[iKey].ToString() + strKsiStat + " NÃO encontrada!");
                    }
                }
            }
            else
            {
                textBox1.Text += "\r\n[APROVADO] Nenhuma chave de criptografia esperada!";
                LogFile.WriteLine("[APROVADO] Nenhuma chave de criptografia esperada!");
            }

            // ======================================================
            // Teclas 1 a 0 + ENTER
            // ======================================================
            label1.Text = "Digite 1234567890 e ENTER no PIN-Pad";
            this.Refresh();

            cleanSerial();

            //               12345678901234561234567890123456
            command = "GCD016@00@0E@00@01@0A@00@0D@00@01@0A@00@0B@00@02@00@09";
            response = send_receive(command, 10);
            if (bTreatTimeout(response)) return;

            if (response.Length == 51)
            {
                if (response.Substring(21, 30).Equals("@31@32@33@34@35@36@37@38@39@30"))
                {
                    textBox1.Text += "\r\n[APROVADO] 1234567890 e ENTER digitados";
                    LogFile.WriteLine("[APROVADO] 1234567890 e ENTER digitados");
                }
                else
                {
                    success = false;
                    textBox1.Text += "\r\n[REPROVADO] Digitado: ";
                    for (int i = 23; i < 51; i += 3)
                    {
                        textBox1.Text += response.Substring(i, 1);
                    }
                    textBox1.Text += " e ENTER";

                    string aux = "[REPROVADO] Digitado: ";
                    for (int i = 23; i < 51; i += 3)
                    {
                        aux += response.Substring(i, 1);
                    }
                    aux += " e ENTER";

                    LogFile.WriteLine(aux);
                }
            }
            else
            {
                success = false;
                textBox1.Text += "\r\n[REPROVADO] 1234567890 e ENTER não digitados";
                LogFile.WriteLine("[REPROVADO] 1234567890 e ENTER não digitados");
            }

            /*
            // ======================================================
            // Tecla ENTER
            // ======================================================
            //               12345678901234561234567890123456
            command = "DSP032Tecle ENTER no  PIN-Pad         ";
            responseDsp = send_receive(command, 5);
            if (bTreatTimeout(responseDsp)) return;

            label1.Text = "Tecle ENTER no PIN-Pad";
            this.Refresh();

            // Tecla ENTER
            command = "CKE0041000";
            response = send_receive(command, 5);
            if (bTreatTimeout(response)) return;

            if (response.Substring(0, 12).Equals("CKE000003000"))
            {
                textBox1.Text += "\r\n[APROVADO] OK ou ENTER pressionado ";
            }
            else
            {
                success = false;
                textBox1.Text += "\r\n[REPROVADO] OK ou ENTER";
            }
            */

            // ======================================================
            // Tecla BACKSPACE
            // ======================================================
            //               12345678901234561234567890123456
            command = "DSP032Tecle BACKSPACE no  PIN-Pad     ";
            responseDsp = send_receive(command, 5);
            if (bTreatTimeout(responseDsp)) return;

            label1.Text = "Tecle BACKSPACE no PIN-Pad";
            this.Refresh();

            // Tecla Backspace
            command = "CKE0041000";
            response = send_receive(command, 5);
            if (bTreatTimeout(response)) return;

            if (response.Substring(0, 12).Equals("CKE000003008"))
            {
                textBox1.Text += "\r\n[APROVADO] BACKSPACE pressionado";
                LogFile.WriteLine("[APROVADO] BACKSPACE pressionado");
            }
            else
            {
                success = false;
                textBox1.Text += "\r\n[REPROVADO] BACKSPACE";
                LogFile.WriteLine("[REPROVADO] BACKSPACE");
            }

            // ======================================================
            // Tecla CANCEL
            // ======================================================
            //               12345678901234561234567890123456
            command = "DSP032Tecle CANCEL no PIN-Pad         ";
            responseDsp = send_receive(command, 5);
            if (bTreatTimeout(responseDsp)) return;

            label1.Text = "Tecle CANCEL no PIN-Pad";
            this.Refresh();

            // Tecla CANCEL
            command = "CKE0041000";
            response = send_receive(command, 5);
            if (bTreatTimeout(response)) return;

            if (response.Substring(0, 12).Equals("CKE000003013"))
            {
                textBox1.Text += "\r\n[APROVADO] CANCEL pressionado";
                LogFile.WriteLine("[APROVADO] CANCEL pressionado");
            }
            else
            {
                success = false;
                textBox1.Text += "\r\n[REPROVADO] CANCEL";
                LogFile.WriteLine("[REPROVADO] CANCEL");
            }

            // ======================================================
            // TESTE DE DISPLAY
            // ======================================================
            command = "DSP032";
            for (int i = 0; i < 32; i++) command += chDispTest.ToString();
            responseDsp = send_receive(command, 5);
            if (bTreatTimeout(responseDsp)) return;

            label1.Text = "Digite o número apresentado no PIN-Pad";
            this.Refresh();

            SNForm.Text = "Teste de Display";
            SNForm.label1.Text = "Digite o número apresentado no PIN-Pad:";
            SNForm.textBox1.Text = "";
            SNForm.ShowDialog();

            if (SNForm.textBox1.Text.Equals(chDispTest.ToString()))
            {
                textBox1.Text += "\r\n[APROVADO] Número apresentado (" + chDispTest.ToString() + ") foi digitado";
                LogFile.WriteLine("[APROVADO] Número apresentado (" + chDispTest.ToString() + ") foi digitado");
            }
            else
            {
                success = false;
                textBox1.Text += "\r\n[REPROVADO] Número digitado: (" + SNForm.textBox1.Text + ") - apresentado no PP: (" + chDispTest.ToString() + ")";
                LogFile.WriteLine("[REPROVADO] Número digitado: (" + SNForm.textBox1.Text + ") - apresentado no PP: (" + chDispTest.ToString() + ")");
            }


            // ======================================================
            // INSERÇÃO CARTÃO CT
            // ======================================================
            //               12345678901234561234567890123456
            command = "DSP032INSIRA UM CARTÃOCOM CHIP CONTATO";
            responseDsp = send_receive(command, 5);
            if (bTreatTimeout(responseDsp)) return;

            label1.Text = "Insira um cartão com Chip de Contato";
            this.Refresh();

            // Inserção do cartão CT
            command = "CKE0040010";
            response = send_receive(command, 5);
            if (bTreatTimeout(response)) return;

            if (response.Substring(0, 11).Equals("CKE00000221"))
            {
                textBox1.Text += "\r\n[APROVADO] Cartão CT inserido";
                LogFile.WriteLine("[APROVADO] Cartão CT inserido");
            }
            else
            {
                success = false;
                textBox1.Text += "\r\n[REPROVADO] Cartão CT não inserido";
                LogFile.WriteLine("[REPROVADO] Cartão CT não inserido");
            }

            // ======================================================
            // RESET CARTÃO CT
            // ======================================================
            // PP_ChipDirect - RESET
            command = "CHP00501000";
            response = send_receive(command, 5);
            if (bTreatTimeout(response)) return;

            if (!response.Substring(0, 6).Equals("CHP000"))
            {
                success = false;
                textBox1.Text += "\r\n[REPROVADO] Cartão CT não responde";
                LogFile.WriteLine("[REPROVADO] Cartão CT não responde");
            }

            // ======================================================
            // INSERÇÃO CARTÃO CT
            // ======================================================
            //               12345678901234561234567890123456
            command = "DSP032RETIRE O CARTÃO                 ";
            responseDsp = send_receive(command, 5);
            if (bTreatTimeout(responseDsp)) return;

            label1.Text = "Retire o cartão";
            this.Refresh();

            // Remoção do cartão CT
            command = "CKE0040020";
            response = send_receive(command, 5);
            if (bTreatTimeout(response)) return;

            if (response.Substring(0, 11).Equals("CKE00000220"))
            {
                textBox1.Text += "\r\n[APROVADO] Cartão CT removido";
                LogFile.WriteLine("[APROVADO] Cartão CT removido");
            }
            else
            {
                success = false;
                textBox1.Text += "\r\n[REPROVADO] Cartão CT não removido";
                LogFile.WriteLine("[REPROVADO] Cartão CT não removido");
            }

            // ======================================================
            // PASSAGEM CARTÃO MAGNÉTICO
            // ======================================================
            //               12345678901234561234567890123456
            command = "DSP032PASSE UM CARTÃO MAGNÉTICO       ";
            responseDsp = send_receive(command, 5);
            if (bTreatTimeout(responseDsp)) return;

            label1.Text = "Passe um cartão com Trilha Magnética";
            this.Refresh();

            // Passagem cartão magnético
            command = "CKE0040100";
            response = send_receive(command, 5);
            if (bTreatTimeout(response)) return;

            if (response.Substring(0, 6).Equals("CKE000") && response.Substring(9, 1).Equals("1"))
            {
                textBox1.Text += "\r\n[APROVADO] Cartão Magnético lido";
                LogFile.WriteLine("[APROVADO] Cartão Magnético lido");
            }
            else
            {
                success = false;
                textBox1.Text += "\r\n[REPROVADO] Cartão Magnético não lido";
                LogFile.WriteLine("[REPROVADO] Cartão Magnético não lido");
            }

            // ======================================================
            // APROXIMAÇÃO CARTÃO CTLS
            // ======================================================
            //               12345678901234561234567890123456
            command = "DSP032APROXIME UM     CARTÃO CNTCTLESS";
            responseDsp = send_receive(command, 5);
            if (bTreatTimeout(responseDsp)) return;

            label1.Text = "Aproxime um cartão Contactless";
            this.Refresh();

            //Aproximação do cartão CTLS
            command = "CKE0040001";
            response = send_receive(command, 5);
            if (bTreatTimeout(response)) return;

            if (response.Substring(0, 11).Equals("CKE00000231"))
            {
                textBox1.Text += "\r\n[APROVADO] Cartão CTLS aproximado";
                LogFile.WriteLine("[APROVADO] Cartão CTLS aproximado");
            }
            else
            {
                success = false;
                textBox1.Text += "\r\n[REPROVADO] Cartão CTLS não aproximado";
                LogFile.WriteLine("[REPROVADO] Cartão CTLS não aproximado");
            }

            if (success)
            {
                textBox1.Text += "\r\nPIN-Pad APROVADO!";
                LogFile.WriteLine("PIN-Pad APROVADO!");
            }
            else
            {
                textBox1.ForeColor = System.Drawing.Color.Red;
                textBox1.Text += "\r\nPIN-Pad REPROVADO!";
                LogFile.WriteLine("PIN-Pad REPROVADO!");
            }

            //               12345678901234561234567890123456
            command = "DSP032                                ";
            responseDsp = send_receive(command, 5);
            if (bTreatTimeout(responseDsp)) return;

            this.label1.Text = "Conecte o PIN - Pad e pressione o botão para iniciar";
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            //byte[] readBuff = null;
            int iRead;

            //readBuff = new byte[2048];

            if (portOpenned)
            {
                try
                {
                    iRead = sp.Read(readBuff, 0, 256);
                }
                catch (System.Exception /*ex*/)
                {
                    //textBox1.Text += "\r\n" + ex.Message;
                    return;
                }

                if (iRead > 0)
                {
                    displayComm((byte)communicationWay.RECV, readBuff, iRead);
                }
            }
        }

        private void cleanSerial()
        {
            int iRead;

            if (portOpenned)
            {
                try
                {
                    iRead = sp.Read(readBuff, 0, 256);
                }
                catch (System.Exception /*ex*/)
                {
                    //textBox1.Text += "\r\n" + ex.Message;
                    return;
                }

                if (iRead > 0)
                {
                    displayComm((byte)communicationWay.RECV, readBuff, iRead);
                }
            }
        }

        private void displayComm (byte way, byte[] commBuff, int iLen)
        {
	        int i;
	        string traceAscBuff = "";
	        string traceHexBuff = "";
            bool commLog = false;

            if (!commLog) return;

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
            switch (gProtocolUsed)
            {
                case (byte)protocolTypes.STX:
                    return 0x02;  // STX/ETX
                default:
                    return 0x16;  // SYN/ETB
            }
        }

        private byte protEnd()
        {
            switch (gProtocolUsed)
            {
                case (byte)protocolTypes.STX:
                    return 0x03;  // STX/ETX
                default:
                    return 0x17;  // SYN/ETB
            }
        }

        private bool noProtocol()
        {
            return false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DataTable dt;
            DataSet ds = new DataSet();;

            if (!File.Exists(Constants.ManualCmdsDirectory + Constants.ManCmdFileName))
            {
                dt = new DataTable();
                dt.TableName = "manCommand";

                DataColumn dc1 = new DataColumn("cmdString");

                dt.Columns.Add(dc1);

                ds.DataSetName = "CommandsAvailable";
                ds.Tables.Add(dt);
            }
            else
            {
                ds.ReadXml(Constants.ManualCmdsDirectory + Constants.ManCmdFileName);
                dt = ds.Tables[0];
            }
            
            //dt.Rows.Add(comboBox1.Text);

            ds.WriteXml(Constants.ManualCmdsDirectory + Constants.ManCmdFileName);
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

        private void manualComm_FormClosing_1(object sender, FormClosingEventArgs e)
        {
            //if (string.Equals((sender as Button).Name, @"button9"))
                // Do something proper to CloseButton.
                sp.Close();
            //else
            // Then assume that X has been clicked and act accordingly.
            //sp.Close();
            LogFile.Close();
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)27)
            {
                MessageBox.Show("Esc pressionado!", "Esc pressionado!", MessageBoxButtons.OK);
            }
        }

        private void testWindow_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                //MessageBox.Show("Esc pressionado!", "Esc pressionado!", MessageBoxButtons.OK);
                sp.Close();
                this.Close();
            }
        }

        private void testWindow_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                //MessageBox.Show("Esc pressionado!", "Esc pressionado!", MessageBoxButtons.OK);
                sp.Close();
                this.Close();
            }
        }

        private void testWindow_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                MessageBox.Show("Mouse pressionado!", "Mouse pressionado!", MessageBoxButtons.OK);
            }
        }
        /*
protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
{
if (keyData == Keys.F1)
{
MessageBox.Show("You pressed the F1 key");
return true;    // indicate that you handled this keystroke
}

// Call the base class
return base.ProcessCmdKey(ref msg, keyData);
}
*/
    }
}
