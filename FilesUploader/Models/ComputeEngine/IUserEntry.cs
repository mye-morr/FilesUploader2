using FilesUploader.Utilities.JsonConverters;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Models.ComputeEngine
{
    /// <summary>
    /// Interface indicating an entry from a particular userId 
    /// to a system for a goal. The entry may be for a Tblschedule or a TblEvent
    /// </summary>
    public interface IUserEntry
    {
        // Date Time in the user's timezone when the event / schedule occured
        DateTime DateTime { get; set; }

        // Type of object
        EntryTypes ObjectType { get; set; }
    }
}