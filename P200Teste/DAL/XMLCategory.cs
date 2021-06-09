//====================================================================
// Copyright (C) 2006 Bernad Pakpahan. All rights reserved.
// Email me at bern4d@gmail.com
//====================================================================
using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Windows.Forms;

namespace XMLData.DAL
{
    public sealed class XMLPaymentApp
    {
        private XMLPaymentApp() { }
        static Boolean fileExist = new Boolean();
        static DataSet ds = new DataSet();
        static DataView dv = new DataView();
        
        /// <summary>
        /// Inserts a record into the PaymentApp table.
        /// </summary>
        /// 
        public static void save()
        {
            ds.WriteXml(Application.StartupPath + "\\XML\\PaymentApp.xml", XmlWriteMode.WriteSchema);
            fileExist = true;
        }
        public static void Insert(string AcquirerID, string RecIndex, string AppID, int AppType)
        {
            if (fileExist)
            {
                DataRow dr = dv.Table.NewRow();
                dr[0] = AcquirerID;
                dr[1] = RecIndex;
                dr[2] = AppID;
                dr[3] = AppType;

                dv.Table.Rows.Add(dr);
            }
            else
            {
                // File does not exist - Needs to create the table
                DataTable dt = new DataTable();

                DataColumn dc1 = new DataColumn("AcquirerID");
                DataColumn dc2 = new DataColumn("RecIndex");
                DataColumn dc3 = new DataColumn("AppID");
                DataColumn dc4 = new DataColumn("AppType");

                dt.Columns.Add(dc1);
                dt.Columns.Add(dc2);
                dt.Columns.Add(dc3);
                dt.Columns.Add(dc4);

                dt.Rows.Add(AcquirerID, RecIndex, AppID, AppType);

                ds.Tables.Add(dt);
            }
            save();
        }

        /// <summary>
        /// Updates a record in the PaymentApp table.
        /// </summary>
        public static void Update(string AcquirerID, string RecIndex, string AppID, int AppType)
        {
            DataRow dr = Select(AcquirerID, RecIndex);
            dr[1] = RecIndex;
            dr[2] = AppID;
            dr[3] = AppType;
            save();
        }

        /// <summary>
        /// Deletes a record from the PaymentApp table by a composite primary key.
        /// </summary>
        public static void Delete(string AcquirerID)
        {
            dv.RowFilter = "AcquirerID='" + AcquirerID + "'";
            dv.Sort = "AcquirerID";
            dv.Delete(0);
            dv.RowFilter = "";
            save();
        }

        /// <summary>
        /// Selects a single record from the PaymentApp table.
        /// </summary>
        public static DataRow Select(string AcquirerID, string RecIndex)
        {
            if (!fileExist) return null;

            dv.RowFilter = "AcquirerID='" + AcquirerID + "' AND RecIndex='" + RecIndex + "'";
            dv.Sort = "AcquirerID";
            DataRow dr = null;
            if (dv.Count > 0)
            {
                dr = dv[0].Row;
            }
            dv.RowFilter = "";
            return dr;
        }

        /// <summary>
        /// Selects all records from the PaymentApp table.
        /// </summary>
        public static DataView SelectAll()
        {
            ds.Clear();
            try
            {
                ds.ReadXml(Application.StartupPath + "\\XML\\PaymentApp.xml", XmlReadMode.ReadSchema);
                dv = ds.Tables[0].DefaultView;

                fileExist = true;
            }
            catch (Exception)
            {
                MessageBox.Show("Empty File", "[Status Dialog]", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                fileExist = false;
            }
            return dv;
        }
    }
}