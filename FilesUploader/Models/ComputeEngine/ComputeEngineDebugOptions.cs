using FilesUploader.Utilities.JsonConverters;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Models.ComputeEngine
{
    /// <summary>
    /// Debug options for the Compute engine
    /// </summary>
    public class ComputeEngineDebugOptions
    {
        // If of the user who is to be debugged
        public long UserId { get; set; }

        // Entries which are to be inputted to the 
        // Compute engine
        [JsonConverter(typeof(EntryTypesListConverter))]
        public List<IUserEntry> UserEntries { get; set; }

        // Whether the entries stored in user state are to be ignored 
        // during computation of penalty
        public bool IgnoreStoredEntries { get; set; } = false;
    }
}