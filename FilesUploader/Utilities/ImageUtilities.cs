using FilesUploader.Constants;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace FilesUploader.Utilities
{
    public class ImageUtilities
    {
        /// <summary>
        /// Generates a unique name for the original image file name
        /// </summary>
        /// <param name="originalImageFileName">name of original file</param>
        /// <returns>unqiue name for the file</returns>
        public static string CreateUniqueImageFileName(string originalImageFileName)
        {
            // Have a unique time value as random number
            TimeSpan t = DateTime.UtcNow - new DateTime(1970, 1, 1);
            int secondsSinceEpoch = (int)t.TotalSeconds;

            // return a consolidated value
            return secondsSinceEpoch + GeneralConstants.FILE_UNIQUE_SEP + originalImageFileName;
        }

        /// <summary>
        /// Gets the original name for a file from the unique name generated
        /// </summary>
        /// <param name="uniqueImageFileName">name of unique file generated</param>
        /// <returns>name of original file</returns>
        public static string GetOriginalImageFileName(string uniqueImageFileName)
        {
            return uniqueImageFileName.Substring(uniqueImageFileName.IndexOf(GeneralConstants.FILE_UNIQUE_SEP) + 1);
        }

        /// <summary>
        /// Generates the unique thumbnail image name from the unqiue name generated
        /// </summary>
        /// <param name="uniqueImageFileName">unqiue anem generaetd</param>
        /// <returns>unique thumbnail image name</returns>
        public static string CreateUniqueThumbnailImageFileName(string uniqueImageFileName)
        {
            return Path.ChangeExtension(uniqueImageFileName, FileConstants.FileTypeImage.THUMBNAIL_SUFFIX + Path.GetExtension(uniqueImageFileName));
        }

        /// <summary>
        /// Gets the image name from the uniqueThumbnailImageFileName
        /// </summary>
        /// <param name="uniqueThumbnailImageFileName">unique name of the thumbnail</param>
        /// <returns>image name without thumb</returns>
        public static string GetImageNameFromThumbnail(string uniqueThumbnailImageFileName)
        {
            return Path.GetFileName(uniqueThumbnailImageFileName).Replace("." + FileConstants.FileTypeImage.THUMBNAIL_SUFFIX, string.Empty);
        }
    }
}