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