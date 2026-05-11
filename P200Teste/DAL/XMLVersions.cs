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
    public sealed class XMLVersions
    {
        private XMLVersions() { }
        static DataSet ds = new DataSet();
        static DataView dv = new DataView();
        /// <summary>
        /// Inserts a record into the Versions table.
        /// </summary>
        /// 
        public static void save()
        {
            ds.WriteXml(Constants.ConfigDirectory + Constants.PPVersionName, XmlWriteMode.WriteSchema);
        }
        public static void Insert(string id, string fabricante, string modelo, string firmware, string abecs, string app)
        {
            DataRow dr = dv.Table.NewRow();
            dr[0] = id;
            dr[1] = fabricante;
            dr[2] = modelo;
            dr[3] = firmware;
            dr[4] = abecs;
            dr[5] = app;
            dv.Table.Rows.Add(dr);
            save();
        }

        /// <summary>
        /// Updates a record in the Versions table.
        /// </summary>
        public static void Update(string id, string fabricante, string modelo, string firmware, string abecs, string app)
        {
            DataRow dr = Select(id);
            dr[1] = fabricante;
            dr[2] = modelo;
            dr[3] = firmware;
            dr[4] = abecs;
            dr[5] = app;
            save();
        }

        /// <summary>
        /// Deletes a record from the Versions table by a composite primary key.
        /// </summary>
        public static void Delete(string id)
        {
            dv.RowFilter = "id='" + id + "'";
            dv.Sort = "Id";
            dv.Delete(0);
            dv.RowFilter = "";
            save();
        }

        /// <summary>
        /// Selects a single record from the Versions table.
        /// </summary>
        public static DataRow Select(string id)
        {
            dv.RowFilter = "id='" + id + "'";
            dv.Sort = "id";
            DataRow dr = null;
            if (dv.Count > 0)
            {
                dr = dv[0].Row;
            }
            dv.RowFilter = "";
            return dr;
        }

        /// <summary>
        /// Selects all records from the Versions table.
        /// </summary>
        public static DataView SelectAll()
        {
            ds.Clear();
            ds.ReadXml(Constants.ConfigDirectory + Constants.PPVersionName, XmlReadMode.ReadSchema);
            dv = ds.Tables[0].DefaultView;
            return dv;
        }
    }
}
