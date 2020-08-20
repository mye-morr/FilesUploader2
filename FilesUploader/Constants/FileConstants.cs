using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Constants
{
    public class FileConstants
    {
        public const string ZIP_FILE_EXTENTION = ".zip";

        public class FileTypeImage
        {
            public const string EXTENTIONS          = ".jpg, .png, .jpeg, .gif";
            public const string THUMBNAIL_SUFFIX    = "thumb";
            public const int    THUMBNAIL_SIZE      = 64;
        }

        public class ContentTypes
        {
            public const string IMAGE   = "image/JPEG";
            public const string ZIP     = "application/zip";
        }
    }
}