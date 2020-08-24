using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Constants
{
    public class FileConstants
    {
        public const string ZIP_FILE_EXTENTION = ".zip";

        // All extensions accepted by this application for upload
        public const string EXTENTIONS = FileTypePdf.EXTENTIONS + "," + 
                                         FileTypeTxt.EXTENTIONS + "," + 
                                         FileTypeImage.EXTENTIONS;

        public class FileTypePdf
        {
            public const string EXTENTION_PDF = ".pdf";
            public const string EXTENTIONS = EXTENTION_PDF;
            public const string THUMBNAIL = "../Content/Icons/pdf_icon_64_64.png";
        }

        public class FileTypeTxt
        {
            public const string EXTENTION_TXT = ".txt";
            public const string EXTENTIONS = EXTENTION_TXT;
            public const string THUMBNAIL = "../Content/Icons/txt_icon_64_64.png";
        }

        public class FileTypeImage
        {
            public const string EXTENTION_JPG       = ".jpg";
            public const string EXTENTION_JPEG      = ".jpeg";
            public const string EXTENTION_PNG       = ".png";
            public const string EXTENTION_GIF       = ".gif";
            public const string EXTENTIONS = EXTENTION_JPG + ", " + EXTENTION_JPEG + "," + EXTENTION_PNG + "," + EXTENTION_GIF;
            public const string THUMBNAIL_SUFFIX    = "thumb";
            public const int    THUMBNAIL_SIZE      = 64;
        }

        public class ContentTypes
        {
            public const string IMAGE   = "image/JPEG";
            public const string PDF     = "application/pdf";
            public const string TEXT    = "text/plain";
            public const string ZIP     = "application/zip";
            public const string UNDEF   = "UNDEFINED";
        }
    }
}