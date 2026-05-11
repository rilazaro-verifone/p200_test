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
    public sealed class XMLKey
    {
        private XMLKey() { }
        static Boolean fileExist = new Boolean();
        static DataSet ds = new DataSet();
        static DataView dv = new DataView();
        
        /// <summary>
        /// Inserts a record into the PaymentApp table.
        /// </summary>
        /// 
        public static void save()
        {
            ds.WriteXml(Constants.ConfigDirectory + Constants.PPKeysName, XmlWriteMode.WriteSchema);
            fileExist = true;
        }
        public static void Insert(string Id, string KeyType, int Slot, string Ksi, string Alias)
        {
            if (fileExist)
            {
                DataRow dr = dv.Table.NewRow();
                dr[0] = Id;
                dr[1] = KeyType;
                dr[2] = Slot;
                dr[3] = Ksi;
                dr[4] = Alias;

                dv.Table.Rows.Add(dr);
            }
            else
            {
                // File does not exist - Needs to create the table
                DataTable dt = new DataTable();

                DataColumn dc1 = new DataColumn("Id");
                DataColumn dc2 = new DataColumn("KeyType");
                DataColumn dc3 = new DataColumn("Slot");
                DataColumn dc4 = new DataColumn("Ksi");
                DataColumn dc5 = new DataColumn("Alias");

                dt.Columns.Add(dc1);
                dt.Columns.Add(dc2);
                dt.Columns.Add(dc3);
                dt.Columns.Add(dc4);
                dt.Columns.Add(dc5);

                dt.Rows.Add(Id, KeyType, Slot, Ksi, Alias);

                ds.Tables.Add(dt);
            }
            save();
        }

        /// <summary>
        /// Updates a record in the PaymentApp table.
        /// </summary>
        public static void Update(string Id, string KeyType, int Slot, string Ksi, string Alias)
        {
            DataRow dr = Select(Id);
            dr[1] = KeyType;
            dr[2] = Slot;
            dr[3] = Ksi;
            dr[4] = Alias;
            save();
        }

        /// <summary>
        /// Deletes a record from the PaymentApp table by a composite primary key.
        /// </summary>
        public static void Delete(string Id)
        {
            dv.RowFilter = "Id='" + Id + "'";
            dv.Sort = "Id";
            dv.Delete(0);
            dv.RowFilter = "";
            save();
        }

        /// <summary>
        /// Selects a single record from the PaymentApp table.
        /// </summary>
        public static DataRow Select(string Id)
        {
            if (!fileExist) return null;

            dv.RowFilter = "Id='" + Id +  "'";
            dv.Sort = "Id";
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
                ds.ReadXml(Constants.ConfigDirectory + Constants.PPKeysName, XmlReadMode.ReadSchema);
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