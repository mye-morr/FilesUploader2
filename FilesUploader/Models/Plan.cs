using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace FilesUploader.Models
{
    /// <summary>
    /// This class represents the structure of each row which 
    /// is displayed on the Plans web page
    /// </summary>
    public class Plan
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public DateTime DtDue { get; set; }
    }
}