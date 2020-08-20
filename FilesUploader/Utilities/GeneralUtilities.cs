using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace FilesUploader.Utilities
{
    public class GeneralUtilities
    {
        /// <summary>
        /// Creates a unique path name where files related to 
        /// this 'description' can be stored
        /// </summary>
        /// <param name="dirPath">Path where file otherwise would have been stored</param>
        /// <param name="uploadDescription">description which user provided for this upload</param>
        /// <returns>path where is unique to this upload decsription</returns>
        public static string CreateUniquePath(string dirPath, string uploadDescription)
        {
            // append hashcode to the path and also the path separator at the end
            return dirPath + Math.Abs(uploadDescription.GetHashCode()) + dirPath.ToCharArray()[dirPath.Length - 1];
        }

        /// <summary>
        /// Gets a unique folder name where file is stored
        /// </summary>
        /// <param name="pathWhereFileIsStored">absolute or relative path where file is stored</param>
        /// <returns>Unique folder name where file is stored</returns>
        public static string GetUniqueFolderName(string pathWhereFileIsStored)
        {
            // Split the path into directories and return the
            // second one from last
            string[] directories = pathWhereFileIsStored.Split('/');
            return directories[directories.Length - 2];
        }
    }
}