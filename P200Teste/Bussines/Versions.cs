//====================================================================
// Copyright (C) 2006 Bernad Pakpahan. All rights reserved.
// Email me at bern4d@gmail.com
//====================================================================
using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;
using XMLData.DAL;
using System.Data;

namespace XMLData.Bussines
{
    /// <summary>
    /// Summary description for Versions.
    /// </summary>
    public class Versions
    {
        private string id;
        private string fabricante;
        private string modelo;
        private string firmware;
        private string abecs;
        private string app;
        public Versions()
        {
            //
            // TODO: Add constructor logic here
            //
        }
        public string Id
        {
            get { return id; }
            set { id = value; }
        }
        public string Fabricante
        {
            get { return fabricante; }
            set { fabricante = value; }
        }
        public string Modelo
        {
            get { return modelo; }
            set { modelo = value; }
        }
        public string Firmware
        {
            get { return firmware; }
            set { firmware = value; }
        }
        public string EspecABECS
        {
            get { return abecs; }
            set { abecs = value; }
        }
        public string VersaoApp
        {
            get { return app; }
            set { app = value; }
        }
    }
    public class VersionsList
    {
        public static Versions GetVersions(string id)
        {
            DataRow iDr = null;
            iDr = XMLVersions.Select(id);
            Versions cat = null;
            if (iDr != null)
            {
                cat = new Versions();
                cat.Id = iDr[0] != DBNull.Value ? iDr[0].ToString() : string.Empty; ;
                cat.Fabricante = iDr[1] != DBNull.Value ? iDr[1].ToString() : string.Empty;
                cat.Modelo = iDr[2] != DBNull.Value ? iDr[2].ToString() : string.Empty;
                cat.Firmware = iDr[3] != DBNull.Value ? iDr[3].ToString() : string.Empty;
                cat.EspecABECS = iDr[4] != DBNull.Value ? iDr[4].ToString() : string.Empty;
                cat.VersaoApp = iDr[5] != DBNull.Value ? iDr[5].ToString() : string.Empty;
            }
            return cat;
        }
        public static IList GetVersionsList()
        {
            return XMLVersions.SelectAll();
        }

        public static void UpdateVersions(Versions cat)
        {
            XMLVersions.Update(cat.Id, cat.Fabricante, cat.Modelo, cat.Firmware, cat.EspecABECS, cat.VersaoApp);
        }

        public static void InsertVersions(Versions cat)
        {
            XMLVersions.Insert(cat.Id, cat.Fabricante, cat.Modelo, cat.Firmware, cat.EspecABECS, cat.VersaoApp);
        }

        public static void DeleteVersions(string id)
        {
            XMLVersions.Delete(id);
        }
    }

}
