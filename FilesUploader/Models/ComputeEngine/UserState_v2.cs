using FilesUploader.Models.ComputeEngine.PenaltyInfo;
using FilesUploader.Utilities.JsonConverters;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace FilesUploader.Models.ComputeEngine
{
    /// <summary>
    /// Class representing user's state
    /// </summary>
    public class UserState_v2
    {
        #region CTOR
        public UserState_v2()
        {
            Points = new Dictionary<DateTime, int>();
            Amount = new Dictionary<DateTime, long>();
            Entries = new Dictionary<DateTime, List<IUserEntry>>();
            Penalties = new Dictionary<DateTime, List<IPenaltyInfo>>();
        }
        #endregion

        // Points obtained by the user with Date key as Date 
        // in user's timezone
        public Dictionary<DateTime, int> Points { get; set; }

        // Amount credited to the user with Date key as Date 
        // in user's timezone
        public Dictionary<DateTime, long> Amount { get; set; }

        // Entries which were responsible for change in state with Date key as Date 
        // in user's timezone
        [JsonConverter(typeof(EntryTypesListConverter))]
        public Dictionary<DateTime, List<IUserEntry>> Entries { get; set; }

        // Penalties which are imposed on user with Date key as Date 
        // in user's timezone
        [JsonConverter(typeof(PenaltyInfoListTypeConverter))]
        public Dictionary<DateTime, List<IPenaltyInfo>> Penalties { get; set; }

    }
}