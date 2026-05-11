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
    class PPVersion
    {
        public string[] Vendor = new string[30];
        public string[] Model = new string[30];
        public string[] Firmware = new string[30];
        public string[] specABECS = new string[30];
        public string[] appVersion = new string[30];
        public int versionsCount = 0;

        private DataTable dtPPVer;
        private DataSet dsPPVer;

        public void readConfig()
        {
            dsPPVer = new DataSet(); ;

            if (!File.Exists(Constants.ConfigDirectory + Constants.PPVersionName))
            {
                dtPPVer = new DataTable();
                dtPPVer.TableName = "PPVersionTab";

                DataColumn dc0 = new DataColumn("Id");
                DataColumn dc1 = new DataColumn("Vendor");
                DataColumn dc2 = new DataColumn("Model");
                DataColumn dc3 = new DataColumn("Firmware");
                DataColumn dc4 = new DataColumn("specABECS");
                DataColumn dc5 = new DataColumn("appVersion");

                dtPPVer.Columns.Add(dc0);
                dtPPVer.Columns.Add(dc1);
                dtPPVer.Columns.Add(dc2);
                dtPPVer.Columns.Add(dc3);
                dtPPVer.Columns.Add(dc4);
                dtPPVer.Columns.Add(dc5);

                dtPPVer.Rows.Add("1", "VERIFONE            ", "P200;256MB         C", "31011100           @", "2.12", "002.50f210310");

                dsPPVer.DataSetName = "PPVersionSet";
                dsPPVer.Tables.Add(dtPPVer);

                dsPPVer.WriteXml(Constants.ConfigDirectory + Constants.PPVersionName);
            }
            else
            {
                dsPPVer.ReadXml(Constants.ConfigDirectory + Constants.PPVersionName);
                dtPPVer = dsPPVer.Tables[0];
            }

            versionsCount = dsPPVer.Tables[0].Rows.Count;
            if (versionsCount > 30) versionsCount = 30;

            for (int i = 0; i < versionsCount; i++)
            {
                Vendor[i] = dtPPVer.Rows[i][1].ToString();
                Model[i] = dtPPVer.Rows[i][2].ToString();
                Firmware[i] = dtPPVer.Rows[i][3].ToString();
                specABECS[i] = dtPPVer.Rows[i][4].ToString();
                appVersion[i] = dtPPVer.Rows[i][5].ToString();
            }
        }

        public void writeConfig()
        {
            dtPPVer.Rows[0][0] = "1";
            dtPPVer.Rows[0][1] = Vendor;
            dtPPVer.Rows[0][2] = Model;
            dtPPVer.Rows[0][3] = Firmware;
            dtPPVer.Rows[0][4] = specABECS;
            dtPPVer.Rows[0][5] = appVersion;

            dsPPVer.WriteXml(Constants.ConfigDirectory + Constants.PPVersionName);
        }
    }
}
