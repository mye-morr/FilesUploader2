using FilesUploader.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Utilities
{
    /// <summary>
    /// Holds any data stored until server restart
    /// </summary>
    public class TempDataStore
    {
        // Stores all Smses sent / received
        private static List<Sms> _smses = null;

        // Creates a new list for data storage
        public static void Initialize()
        {
            // create new list if not already there
            if(_smses == null)
                _smses = new List<Sms>();
        }

        // Adds Sms to store
        public static void Add(Sms sms)
        {
            if(_smses != null)
                _smses.Add(sms);
        }

        // Gets all smses in store
        public static List<Sms> GetAll()
        {
            return _smses;
        }

        // Clears Sms from store
        public static void Clear()
        {
            if (_smses != null && _smses.Count > 0)
                _smses.Clear();
        }
    }
}