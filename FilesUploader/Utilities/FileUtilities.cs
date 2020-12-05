using FilesUploader.Constants;
using System;
using System.IO;
using System.Linq;


namespace FilesUploader.Utilities
{
    public class FileUtilities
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
        public static string GetUniqueFolderName(string pathWhereFileIsStored, char sep = '/')
        {
            // Split the path into directories and return the
            // second one from last
            string[] directories = pathWhereFileIsStored.Split(sep);
            return directories[directories.Length - 2];
        }

        /// <summary>
        /// Gets the original name for a file from the unique name generated
        /// It removes the hash prefix at the beginning of the file name
        /// </summary>
        /// <param name="uniqueFileName">name of unique file generated</param>
        /// <returns>name of original file</returns>
        public static string GetOriginalFileName(string uniqueFileName)
        {
            return uniqueFileName.Substring(uniqueFileName.IndexOf(GeneralConstants.FILE_UNIQUE_SEP) + 1);
        }

        /// <summary>
        /// Generates a unique name for the original image file name
        /// </summary>
        /// <param name="originalImageFileName">name of original file</param>
        /// <returns>unqiue name for the file</returns>
        public static string CreateUniqueFileName(string originalImageFileName)
        {
            // Have a unique time value as random number
            TimeSpan t = DateTime.UtcNow - new DateTime(1970, 1, 1);
            int secondsSinceEpoch = (int)t.TotalSeconds;

            // return a consolidated value
            return secondsSinceEpoch + GeneralConstants.FILE_UNIQUE_SEP + originalImageFileName;
        }

        /// <summary>
        /// Gets the thumbnail image path for the input path of the file
        /// </summary>
        /// <param name="relativePathOfFile"></param>
        /// <returns>thumbnail image relative path</returns>
        public static string GetThumbnailImagePath(string relativePathOfFile)
        {
            // initially we don't know the path
            string thumbPath = string.Empty;

            // on the basis of type of file, find a thumbnail path
            switch(GetFileType(relativePathOfFile))
            {
                case FileConstants.ContentTypes.IMAGE: thumbPath = ImageUtilities.CreateUniqueThumbnailImageFileName(relativePathOfFile); break;
                case FileConstants.ContentTypes.PDF: thumbPath = FileConstants.FileTypePdf.THUMBNAIL;  break;
                case FileConstants.ContentTypes.TEXT: thumbPath = FileConstants.FileTypeTxt.THUMBNAIL; break;

                case FileConstants.ContentTypes.AUDIO_MP3:
                case FileConstants.ContentTypes.AUDIO_WAV:
                case FileConstants.ContentTypes.AUDIO_OGG: thumbPath = FileConstants.FileTypeAudio.THUMBNAIL; break;
            }

            // return what we found
            return thumbPath;
        }

        /// <summary>
        /// Determines the type of file from the file name based on 
        /// file extension
        /// </summary>
        /// <param name="fileName">name of the file whose extension is to be checked</param>
        /// <returns>file type constant</returns>
        public static string GetFileType(string fileName)
        {
            // assume file type to be undefined
            string fileType = FileConstants.ContentTypes.UNDEF;

            // then choose a file type based on extension
            switch(Path.GetExtension(fileName))
            {
                case FileConstants.FileTypeImage.EXTENTION_GIF  :
                case FileConstants.FileTypeImage.EXTENTION_JPG  :
                case FileConstants.FileTypeImage.EXTENTION_JPEG :
                case FileConstants.FileTypeImage.EXTENTION_PNG  : fileType = FileConstants.ContentTypes.IMAGE; break;
                
                case FileConstants.FileTypePdf.EXTENTION_PDF    : fileType = FileConstants.ContentTypes.PDF; break;
                
                case FileConstants.FileTypeTxt.EXTENTION_TXT    : fileType = FileConstants.ContentTypes.TEXT; break;

                case FileConstants.FileTypeAudio.EXTENTION_MP3  : fileType = FileConstants.ContentTypes.AUDIO_MP3; break;
                case FileConstants.FileTypeAudio.EXTENTION_WAV  : fileType = FileConstants.ContentTypes.AUDIO_WAV; break;
                case FileConstants.FileTypeAudio.EXTENTION_OGG  : fileType = FileConstants.ContentTypes.AUDIO_OGG; break;
                case FileConstants.FileTypeExcel.EXTENTION_XLXS : fileType = FileConstants.ContentTypes.EXCEL_XLSX; break;
            }

            // return what we found out
            return fileType;
        }

        /// <summary>
        /// Deletes a file from disk
        /// </summary>
        /// <param name="path">absolute path where file is present</param>
        /// <param name="deleteEmptyFolder">whether an folder where file is present is to be deleted if empty after delete file</param>
        public static void DeleteFile(string path, bool deleteEmptyFolder = true)
        {
            // if file exists
            if(File.Exists(path))
            {
                // then delete it
                File.Delete(path);

                if (deleteEmptyFolder)
                {
                    // If the old directory is having no files left
                    if (!Directory.EnumerateFiles(Path.GetDirectoryName(path)).Any())
                    {
                        // then let us delete it
                        Directory.Delete(Path.GetDirectoryName(path));
                    }
                }
            }
        }
    }
}