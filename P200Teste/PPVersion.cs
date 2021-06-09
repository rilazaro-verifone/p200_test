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
        public string Vendor;
        public string Model;
        public string Firmware;
        public string specABECS;
        public string appVersion;

        private DataTable dtPPVer;
        private DataSet dsPPVer;

        public void readConfig()
        {
            dsPPVer = new DataSet(); ;

            if (!File.Exists(Constants.ConfigDirectory + Constants.PPVersionName))
            {
                dtPPVer = new DataTable();
                dtPPVer.TableName = "PPVersionTab";

                DataColumn dc1 = new DataColumn("Vendor");
                DataColumn dc2 = new DataColumn("Model");
                DataColumn dc3 = new DataColumn("Firmware");
                DataColumn dc4 = new DataColumn("specABECS");
                DataColumn dc5 = new DataColumn("appVersion");

                dtPPVer.Columns.Add(dc1);
                dtPPVer.Columns.Add(dc2);
                dtPPVer.Columns.Add(dc3);
                dtPPVer.Columns.Add(dc4);
                dtPPVer.Columns.Add(dc5);

                dtPPVer.Rows.Add("VERIFONE            ", "P200;256MB         C", "31011100           @", "2.12", "002.50f210310");

                dsPPVer.DataSetName = "PPVersionSet";
                dsPPVer.Tables.Add(dtPPVer);

                dsPPVer.WriteXml(Constants.ConfigDirectory + Constants.PPVersionName);
            }
            else
            {
                dsPPVer.ReadXml(Constants.ConfigDirectory + Constants.PPVersionName);
                dtPPVer = dsPPVer.Tables[0];
            }

            Vendor = dtPPVer.Rows[0][0].ToString();
            Model = dtPPVer.Rows[0][1].ToString();
            Firmware = dtPPVer.Rows[0][2].ToString();
            specABECS = dtPPVer.Rows[0][3].ToString();
            appVersion = dtPPVer.Rows[0][4].ToString();
        }

        public void writeConfig()
        {
            dtPPVer.Rows[0][0] = Vendor;
            dtPPVer.Rows[0][1] = Model;
            dtPPVer.Rows[0][2] = Firmware;
            dtPPVer.Rows[0][3] = specABECS;
            dtPPVer.Rows[0][4] = appVersion;

            dsPPVer.WriteXml(Constants.ConfigDirectory + Constants.PPVersionName);
        }
    }
}
