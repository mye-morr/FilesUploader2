using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Models
{
    /// <summary>
    /// This is the master model of our Home Controller / View
    /// </summary>
    public class HomeModel
    {
        // Form which contains fields which user needs to enter
        // on the webpage
        public UploadForm UploadForm { get; set; }

        // Items or Files which are uploaded by the user and are
        // present in database
        public List<UploadedItem> UploadedItems { get; set; }

    }
}