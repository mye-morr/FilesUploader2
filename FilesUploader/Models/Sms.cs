using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Models
{
    // Representation of SMS
    public class Sms
    {
        public string Timestamp { get; set; }
        public string From { get; set; }
        public string Body { get; set; }
        public string Reply { get; set; }
    }
}