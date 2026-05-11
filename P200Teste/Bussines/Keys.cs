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
    /// Summary description for PaymentApp.
    /// </summary>
    public class KeyRec
    {
        private string id;
        private string keyType;
        private int    slot;
        private string ksi;
        private string alias;
        public KeyRec()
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
        public string KeyType
        {
            get { return keyType; }
            set { keyType = value; }
        }
        public int Slot
        {
            get { return slot; }
            set { slot = value; }
        }
        public string Ksi
        {
            get { return ksi; }
            set { ksi = value; }
        }
        public string Alias
        {
            get { return alias; }
            set { alias = value; }
        }
    }
    public class KeyList
    {
        public static KeyRec GetKey(string id)
        {
            DataRow iDr = null;
            iDr = XMLKey.Select(id);
            KeyRec keyRec = null;
            if (iDr != null)
            {
                keyRec = new KeyRec();
                keyRec.Id = iDr[0] != DBNull.Value ? iDr[0].ToString() : string.Empty;
                keyRec.KeyType = iDr[1] != DBNull.Value ? iDr[1].ToString() : string.Empty;
                keyRec.Slot = Convert.ToInt16(iDr[2] != DBNull.Value ? iDr[2].ToString() : string.Empty);
                keyRec.Ksi = iDr[3] != DBNull.Value ? iDr[3].ToString() : string.Empty; 
                keyRec.Alias = iDr[4] != DBNull.Value ? iDr[4].ToString() : string.Empty;
            }
            return keyRec;
        }
        public static IList GetKeyList()
        {
            return XMLKey.SelectAll();
        }

        public static void UpdateKey(KeyRec keyRec)
        {
            XMLKey.Update(keyRec.Id, keyRec.KeyType, keyRec.Slot, keyRec.Ksi, keyRec.Alias);
        }

        public static void InsertKey(KeyRec keyRec)
        {
            XMLKey.Insert(keyRec.Id, keyRec.KeyType, keyRec.Slot, keyRec.Ksi, keyRec.Alias);
        }

        public static void DeleteKey(string Id)
        {
            XMLKey.Delete(Id);
        }
    }

}