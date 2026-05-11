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
    class UARTComm
    {
        public string strCOM;
        public string strBaudRate;
        public string strDataBits;
        public string strParity;
        public string strStopBits;

        private DataTable dtConf;
        private DataSet dsConf;
        
        public void readConfig()
        {
            dsConf = new DataSet(); ;

            if (!File.Exists(Constants.ConfigDirectory + Constants.ConfigFileName))
            {
                dtConf = new DataTable();
                dtConf.TableName = "ConfigTab";

                DataColumn dc1 = new DataColumn("COM");
                DataColumn dc2 = new DataColumn("BaudRate");
                DataColumn dc3 = new DataColumn("DataBits");
                DataColumn dc4 = new DataColumn("Parity");
                DataColumn dc5 = new DataColumn("StopBits");

                dtConf.Columns.Add(dc1);
                dtConf.Columns.Add(dc2);
                dtConf.Columns.Add(dc3);
                dtConf.Columns.Add(dc4);
                dtConf.Columns.Add(dc5);

                dtConf.Rows.Add("COM1", "19200", "8", "NENHUMA", "1");

                dsConf.DataSetName = "configSet";
                dsConf.Tables.Add(dtConf);

                dsConf.WriteXml(Constants.ConfigDirectory + Constants.ConfigFileName);
            }
            else
            {
                dsConf.ReadXml(Constants.ConfigDirectory + Constants.ConfigFileName);
                dtConf = dsConf.Tables[0];
            }

            strCOM      = dtConf.Rows[0][0].ToString();
            strBaudRate = dtConf.Rows[0][1].ToString();
            strDataBits = dtConf.Rows[0][2].ToString();
            strParity   = dtConf.Rows[0][3].ToString();
            strStopBits = dtConf.Rows[0][4].ToString();
        }

        public void writeConfig()
        {
            dtConf.Rows[0][0] = strCOM;
            dtConf.Rows[0][1] = strBaudRate;
            dtConf.Rows[0][2] = strDataBits;
            dtConf.Rows[0][3] = strParity;
            dtConf.Rows[0][4] = strStopBits;

            dsConf.WriteXml(Constants.ConfigDirectory + Constants.ConfigFileName);
        }
    }
}
