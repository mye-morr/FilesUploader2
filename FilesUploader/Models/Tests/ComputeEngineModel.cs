using FilesUploader.Models.Goals;
using FilesUploader.Models.WebHook;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Models.Tests
{
    public class ComputeEngineModel
    {
        public string ChosenUser { get; set; }
        public long ChosenUserId { get; set; }
        public DateTime ChosenWeek { get; set; }
        public List<string> Usernames { get; set; }
        public List<DateTime> Weeks { get; set; }
        public UserState UserState { get; set; } = new UserState();
        public List<string> PenaltyCharges = new List<string>();
    }
}