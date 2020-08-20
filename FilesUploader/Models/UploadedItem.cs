using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Models
{
    /// <summary>
    /// This class represents the structure of each row which 
    /// is displayed on the web page
    /// </summary>
    public class UploadedItem
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public List<string> FilePaths { get; set; }
        public List<string> IconPaths { get; set; }
    }
}