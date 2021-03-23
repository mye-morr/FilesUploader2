using FilesUploader.Models.Goals;
using FilesUploader.Models.WebHook;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Models.Tests
{
    public class ChargeModel
    {
        public string ChosenUser { get; set; }
        public long ChosenUserId { get; set; }
        public double Amount { get; set; }
        public List<string> Usernames { get; set; }
    }
}