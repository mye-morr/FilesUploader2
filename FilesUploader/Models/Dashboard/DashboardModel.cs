using FilesUploader.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Models.Dashboard
{
    public class DashboardModel
    {
        public string Date { get; set; }
        public List<EventRow> EventsRows { get; set; } = new List<EventRow>();
        public List<WalletRow> WalletRows { get; set; } = new List<WalletRow>();
        public double WalletBalance { get; set; }
        public int PointsBalance { 
            get {
                int balance = 0;
                foreach(var row in EventsRows)
                    if(row is PointsEventRow)
                        balance += (row as PointsEventRow).Points;
                return balance;
            } 
        }
    }
}