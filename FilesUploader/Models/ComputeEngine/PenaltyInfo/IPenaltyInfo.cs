using FilesUploader.Utilities.JsonConverters;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Models.ComputeEngine.PenaltyInfo
{
    /// <summary>
    /// Information outputted by the Compute engine
    /// </summary>
    public interface IPenaltyInfo
    {
        // penalty amount as set in goal
        long Amount { get; set; }

        // text for why was penalty charged
        string Reason { get; set; }

        // which enteries were considered when computing goal penalty
        // these will be either from TblEvent or TblSchedule
        List<IUserEntry> EntriesConsidered { get; set; }

        // Type of the penalty
        PenaltyInfoTypes Type { get; set; }
    }
}