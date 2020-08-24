using FilesUploader.Constants;
using FilesUploader.Utilities;
using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Web;
using WebGrease.Activities;

namespace FilesUploader.Handlers
{
    /// <summary>
    /// This class is a handler for doing operations with the 
    /// files which are uploaded
    /// </summary>
    public class FileHandler
    {
        // Reference to Database
        private DAO dao = null;

        // Constructor
        public FileHandler(DAO dao)
        {
            this.dao = dao;
        }

        /// <summary>
        /// Saves the incoming files
        /// </summary>
        /// <param name="uploadDirAbsolutePath">Absolute path of the directory here upload of files is to be performed</param>
        /// <param name="uploadDirRelativePath">Relative path of the directory where upload is to be performed</param>
        /// <param name="description">name for the upload given by user on Input 'Name'</param>
        /// <param name="files">Files uploaded by the user against above name</param>
        public void Save(string uploadDirAbsolutePath,
                         string uploadDirRelativePath,
                         string description,
                         HttpPostedFileBase[] files)
        {
            // go over files one by one
            foreach (HttpPostedFileBase uploadedFile in files)
            {
                // and based on file type, do the saving
                switch(GeneralUtilities.GetFileType(uploadedFile.FileName))
                {
                    case FileConstants.ContentTypes.IMAGE:
                        SaveImage(uploadDirAbsolutePath, uploadDirRelativePath, description, uploadedFile);
                        break;

                    case FileConstants.ContentTypes.PDF:
                        SavePDF(uploadDirAbsolutePath, uploadDirRelativePath, description, uploadedFile);
                        break;

                    case FileConstants.ContentTypes.TEXT:
                        SaveTXT(uploadDirAbsolutePath, uploadDirRelativePath, description, uploadedFile);
                        break;
                }
            }
        }

        /// <summary>
        /// Saves the incoming file of type IMAGE
        /// </summary>
        /// <param name="uploadDirAbsolutePath">Absolute path of the directory here upload of files is to be performed</param>
        /// <param name="uploadDirRelativePath">Relative path of the directory where upload is to be performed</param>
        /// <param name="description">name for the upload given by user on Input 'Name'</param>
        /// <param name="files">Files uploaded by the user against above name</param>
        public void SaveImage(string uploadDirAbsolutePath,
                         string uploadDirRelativePath,
                         string description,
                         HttpPostedFileBase uploadedImage)
        {
            // Generate unique name to avoid collision
            string uniqueImageName = GeneralUtilities.CreateUniqueFileName(uploadedImage.FileName);
            string uniqueThumbImgName = ImageUtilities.CreateUniqueThumbnailImageFileName(uniqueImageName);

            // It is required that files for each upload must be saved
            // in a single directory which is unique for the description provided
            // Hence, create unique directories
            // First one is the absolute path i.e. without dots
            string uniqueAbsolutePathForFileSystem = GeneralUtilities.
                                                        CreateUniquePath(uploadDirAbsolutePath,
                                                        description);
            // Second one is a path relative to current directory i.e. with dots
            string uniqueRelativePathForDatabase = GeneralUtilities.
                                                        CreateUniquePath(uploadDirRelativePath,
                                                        description);

            // First save to disk
            SaveFileToDisk(uploadedImage,
                           uniqueAbsolutePathForFileSystem + uniqueImageName,
                           uniqueAbsolutePathForFileSystem + uniqueThumbImgName);

            // and then to database
            SaveFileEntryToDatabase(dao,
                                    description,
                                    uniqueRelativePathForDatabase + uniqueImageName,
                                    uniqueRelativePathForDatabase + uniqueThumbImgName);
        }

        /// <summary>
        /// Saves the incoming file of type PDF
        /// </summary>
        /// <param name="uploadDirAbsolutePath">Absolute path of the directory here upload of files is to be performed</param>
        /// <param name="uploadDirRelativePath">Relative path of the directory where upload is to be performed</param>
        /// <param name="description">name for the upload given by user on Input 'Name'</param>
        /// <param name="files">Files uploaded by the user against above name</param>
        public void SavePDF(string uploadDirAbsolutePath,
                         string uploadDirRelativePath,
                         string description,
                         HttpPostedFileBase uploadedPDF)
        {
            // Generate unique name to avoid collision
            string uniquePdfName = GeneralUtilities.CreateUniqueFileName(uploadedPDF.FileName);
            
            // It is required that files for each upload must be saved
            // in a single directory which is unique for the description provided
            // Hence, create unique directories
            // First one is the absolute path i.e. without dots
            string uniqueAbsolutePathForFileSystem = GeneralUtilities.
                                                        CreateUniquePath(uploadDirAbsolutePath,
                                                        description);
            // Second one is a path relative to current directory i.e. with dots
            string uniqueRelativePathForDatabase = GeneralUtilities.
                                                        CreateUniquePath(uploadDirRelativePath,
                                                        description);

            // First save to disk
            SaveFileToDisk(uploadedPDF,
                           uniqueAbsolutePathForFileSystem + uniquePdfName,
                           null /* no thumbnail */);

            // and then to database
            SaveFileEntryToDatabase(dao,
                                    description,
                                    uniqueRelativePathForDatabase + uniquePdfName,
                                    FileConstants.FileTypePdf.THUMBNAIL);
        }

        /// <summary>
        /// Saves the incoming file of type TXT
        /// </summary>
        /// <param name="uploadDirAbsolutePath">Absolute path of the directory here upload of files is to be performed</param>
        /// <param name="uploadDirRelativePath">Relative path of the directory where upload is to be performed</param>
        /// <param name="description">name for the upload given by user on Input 'Name'</param>
        /// <param name="files">Files uploaded by the user against above name</param>
        public void SaveTXT(string uploadDirAbsolutePath,
                         string uploadDirRelativePath,
                         string description,
                         HttpPostedFileBase uploadedTXT)
        {
            // Generate unique name to avoid collision
            string uniqueTxtName = GeneralUtilities.CreateUniqueFileName(uploadedTXT.FileName);
            
            // It is required that files for each upload must be saved
            // in a single directory which is unique for the description provided
            // Hence, create unique directories
            // First one is the absolute path i.e. without dots
            string uniqueAbsolutePathForFileSystem = GeneralUtilities.
                                                        CreateUniquePath(uploadDirAbsolutePath,
                                                        description);
            // Second one is a path relative to current directory i.e. with dots
            string uniqueRelativePathForDatabase = GeneralUtilities.
                                                        CreateUniquePath(uploadDirRelativePath,
                                                        description);

            // First save to disk
            SaveFileToDisk(uploadedTXT,
                           uniqueAbsolutePathForFileSystem + uniqueTxtName,
                           null /* no thumbnail */);

            // and then to database
            SaveFileEntryToDatabase(dao,
                                    description,
                                    uniqueRelativePathForDatabase + uniqueTxtName,
                                    FileConstants.FileTypeTxt.THUMBNAIL);
        }

        /// <summary>
        /// Creates zip file
        /// </summary>
        /// <param name="uploadDirAbsolutePath">server absolute path where uploads are placed</param>
        /// <param name="id">Recent id of the upload</param>
        /// <param name="uniqueFolderName">folder name associated with upload</param>
        /// <returns>path where zip file is created</returns>
        public string Zip(string uploadDirAbsolutePath,
                        long id,
                        string uniqueFolderName)
        {
            // Create absolute path for folder whose zip is to be created
            string absolutePathOfUniqueFolder = uploadDirAbsolutePath + uniqueFolderName;
            string zipFileNameWithPath = absolutePathOfUniqueFolder + "\\" + id + FileConstants.ZIP_FILE_EXTENTION;

            // Check if any (previous) zip file exists in this folder
            // If yes, delete it
            if (File.Exists(zipFileNameWithPath))
                File.Delete(zipFileNameWithPath);

            // Select those files in the directory which are not thumbnails
            List<string> filesToZip = Directory.GetFiles(absolutePathOfUniqueFolder).Where(fileName => !fileName.Contains(".thumb.")).ToList();

            // Create a zip file
            using (ZipArchive zipArchive = ZipFile.Open(zipFileNameWithPath, ZipArchiveMode.Create))
            {
                // and for each files to be zipped
                foreach (string fileName in filesToZip)
                {
                    // add to archive
                    zipArchive.CreateEntryFromFile(fileName, GeneralUtilities.GetOriginalFileName(Path.GetFileName(fileName)));
                }
            }

            // Create Zip file in this directory
            //ZipFile.CreateFromDirectory(absolutePathOfUniqueFolder, zipFileNameWithPath);

            // finally return the path where zip file is created
            return zipFileNameWithPath;
        }

        /// <summary>
        /// Saves file on the server disk
        /// </summary>
        /// <param name="uploadedImage">Reference to uploaded image</param>
        /// <returns>orignal name of the file</returns>
        private string SaveFileToDisk(HttpPostedFileBase uploadedImage,
                                      string pathOfFile, string pathOfThumbnailFile)
        {
            // Create directory if it does not exists
            System.IO.Directory.CreateDirectory(Path.GetDirectoryName(pathOfFile));

            // Store original image
            uploadedImage.SaveAs(pathOfFile);

            // If we have a thumbnail path
            if (pathOfThumbnailFile != null)
            {
                // then create thumbnail image
                System.Drawing.Image image = System.Drawing.Image.FromFile(pathOfFile);
                System.Drawing.Image thumb = image.GetThumbnailImage(FileConstants.FileTypeImage.THUMBNAIL_SIZE,
                                                                     FileConstants.FileTypeImage.THUMBNAIL_SIZE, () => false, IntPtr.Zero);
                thumb.Save(pathOfThumbnailFile);
            }

            return uploadedImage.FileName;
        }

        /// <summary>
        /// Saves file entries in database
        /// </summary>
        /// <param name="pictureName">name to be associated with image</param>
        /// <param name="imgLocation">path for original image</param>
        /// <param name="imgThumbLocation">path for thumbnail image</param>
        private void SaveFileEntryToDatabase(DAO dao,
                                             string pictureName,
                                             string imgLocation,
                                             string imgThumbLocation)
        {
            // Insert new row in database
            dao.InsertRow(pictureName,
                          imgLocation,
                          imgThumbLocation);
        }
    }
}