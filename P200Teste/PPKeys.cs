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
    class PPKeys
    {
        public string[] KeyType = new string[100];
        public int[] Slot = new int[100];
        public string[] Ksi = new string[100];
        public string[] Alias = new string[100];
        public int keysCount = 0;

        private DataTable dtPPKeys;
        private DataSet dsPPKeys;

        public void readConfig()
        {
            dsPPKeys = new DataSet(); ;

            if (File.Exists(Constants.ConfigDirectory + Constants.PPKeysName))
            {
                dsPPKeys.ReadXml(Constants.ConfigDirectory + Constants.PPKeysName);
                dtPPKeys = dsPPKeys.Tables[0];

				keysCount = dsPPKeys.Tables[0].Rows.Count;
				if (keysCount > 100) keysCount = 100;

				for (int i = 0; i < keysCount; i++)
				{
					KeyType[i] = dtPPKeys.Rows[i][1].ToString();
					Slot[i] = int.Parse(dtPPKeys.Rows[i][2].ToString());
					Ksi[i] = dtPPKeys.Rows[i][3].ToString();
					Alias[i] = dtPPKeys.Rows[i][4].ToString();
				}
            }
        }
    }
}
