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
    public class PaymentApp
    {
        private string  acquirerID;
        private string  recIndex;
        private string  appID;
        private int     appType;
        public PaymentApp()
        {
            //
            // TODO: Add constructor logic here
            //
        }
        public string AcquirerID
        {
            get { return acquirerID; }
            set { acquirerID = value; }
        }
        public string RecIndex
        {
            get { return recIndex; }
            set { recIndex = value; }
        }
        public string AppID
        {
            get { return appID; }
            set { appID = value; }
        }
        public int AppType
        {
            get { return appType; }
            set { appType = value; }
        }
    }
    public class PaymentAppList
    {
        public static PaymentApp GetPaymentApp(string AcquirerID, string RecIndex)
        {
            DataRow iDr = null;
            iDr = XMLPaymentApp.Select(AcquirerID, RecIndex);
            PaymentApp payApp = null;
            if (iDr != null)
            {
                payApp = new PaymentApp();
                payApp.AcquirerID = iDr[0] != DBNull.Value ? iDr[0].ToString() : string.Empty; ;
                payApp.RecIndex = iDr[1] != DBNull.Value ? iDr[1].ToString() : string.Empty;
                payApp.AppID = iDr[2] != DBNull.Value ? iDr[2].ToString() : string.Empty;
                payApp.AppType = Convert.ToInt16(iDr[3] != DBNull.Value ? iDr[3].ToString() : string.Empty);
            }
            return payApp;
        }
        public static IList GetPaymentAppList()
        {
            return XMLPaymentApp.SelectAll();
        }

        public static void UpdatePaymentApp(PaymentApp payApp)
        {
            XMLPaymentApp.Update(payApp.AcquirerID, payApp.RecIndex, payApp.AppID, payApp.AppType);
        }

        public static void InsertPaymentApp(PaymentApp payApp)
        {
            XMLPaymentApp.Insert(payApp.AcquirerID, payApp.RecIndex, payApp.AppID, payApp.AppType);
        }

        public static void DeletePaymentApp(string AcquirerID)
        {
            XMLPaymentApp.Delete(AcquirerID);
        }
    }

}