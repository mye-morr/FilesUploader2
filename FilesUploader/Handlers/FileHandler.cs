using FilesUploader.Constants;
using FilesUploader.Utilities;
using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Drawing;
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

                    case FileConstants.ContentTypes.AUDIO_MP3:
                    case FileConstants.ContentTypes.AUDIO_OGG:
                    case FileConstants.ContentTypes.AUDIO_WAV:
                        SaveAudio(uploadDirAbsolutePath, uploadDirRelativePath, description, uploadedFile);
                        break;
                }

                // Dispose the stream
                uploadedFile.InputStream.Dispose(); 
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
        /// <param name="uploadedPDF">Files uploaded by the user against above name</param>
        public void SavePDF(string uploadDirAbsolutePath,
                         string uploadDirRelativePath,
                         string description,
                         HttpPostedFileBase uploadedPDF)
        {
            // Invoke underlying function to do the job
            SaveWithThumbnail(uploadDirAbsolutePath,
                              uploadDirRelativePath,
                              description,
                              uploadedPDF,
                              FileConstants.FileTypePdf.THUMBNAIL);
        }

        /// <summary>
        /// Saves the incoming file of type TXT
        /// </summary>
        /// <param name="uploadDirAbsolutePath">Absolute path of the directory here upload of files is to be performed</param>
        /// <param name="uploadDirRelativePath">Relative path of the directory where upload is to be performed</param>
        /// <param name="description">name for the upload given by user on Input 'Name'</param>
        /// <param name="uploadedTXT">Files uploaded by the user against above name</param>
        public void SaveTXT(string uploadDirAbsolutePath,
                         string uploadDirRelativePath,
                         string description,
                         HttpPostedFileBase uploadedTXT)
        {
            // Invoke underlying function to do the job
            SaveWithThumbnail(uploadDirAbsolutePath,
                              uploadDirRelativePath,
                              description,
                              uploadedTXT,
                              FileConstants.FileTypeTxt.THUMBNAIL);
        }


        /// <summary>
        /// Saves the incoming file of type PDF
        /// </summary>
        /// <param name="uploadDirAbsolutePath">Absolute path of the directory here upload of files is to be performed</param>
        /// <param name="uploadDirRelativePath">Relative path of the directory where upload is to be performed</param>
        /// <param name="description">name for the upload given by user on Input 'Name'</param>
        /// <param name="uploadedAudio">Audio File uploaded by the user against above name</param>
        public void SaveAudio(string uploadDirAbsolutePath,
                              string uploadDirRelativePath,
                              string description,
                              HttpPostedFileBase uploadedAudio)
        {
            // Invoke underlying function to do the job
            SaveWithThumbnail(uploadDirAbsolutePath,
                              uploadDirRelativePath,
                              description,
                              uploadedAudio,
                              FileConstants.FileTypeAudio.THUMBNAIL);
        }

        /// <summary>
        /// Saves the incoming file for which thumbnail is provided by user
        /// Used for file types like PDF, TXT, AUDIO
        /// </summary>
        /// <param name="uploadDirAbsolutePath">Absolute path of the directory here upload of files is to be performed</param>
        /// <param name="uploadDirRelativePath">Relative path of the directory where upload is to be performed</param>
        /// <param name="description">name for the upload given by user on Input 'Name'</param>
        /// <param name="uploadedFile">Files uploaded by the user against above name</param>
        /// <param name="relativeThumbnailPath">Relative path of the thumbnail for this file</param>
        private void SaveWithThumbnail(string uploadDirAbsolutePath,
                                      string uploadDirRelativePath,
                                      string description,
                                      HttpPostedFileBase uploadedFile,
                                      string relativeThumbnailPath)
        {
            // Generate unique name to avoid collision
            string uniqueFileName = GeneralUtilities.CreateUniqueFileName(uploadedFile.FileName);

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
            SaveFileToDisk(uploadedFile,
                           uniqueAbsolutePathForFileSystem + uniqueFileName,
                           null /* no physical file for thumbnail to save */);

            // and then to database
            SaveFileEntryToDatabase(dao,
                                    description,
                                    uniqueRelativePathForDatabase + uniqueFileName,
                                    relativeThumbnailPath);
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
        /// Moves the file entry in disk and in database
        /// </summary>
        /// <param name="uploadDirAbsolutePath">absolute path of the Upload directory</param>
        /// <param name="relativeFilePath">relative path of the file</param>
        /// <param name="newName">name against which file is to be moved</param>
        /// <param name="existingName">out parameter - gives existing name against which file is in database</param>
        /// <param name="newRelativePath">out parameter - gives the new relative path where file is moved</param>
        public void Move(string uploadDirAbsolutePath, 
                         string relativeFilePath, 
                         string newName,
                     out string newRelativePath,
                     out string existingName) 
        {
            // --------------------------------------------------------------------
            // PART -1 : Physically Move the file in different folder (newDirName)
            // --------------------------------------------------------------------

            // Get the current folder name after upload where this file is stored
            string oldDirName = GeneralUtilities.GetUniqueFolderName(relativeFilePath);

            // Get the new directory name after upload whiere the file is to be stored
            string newDirName = GeneralUtilities.GetUniqueFolderName(GeneralUtilities.
                                                            CreateUniquePath(uploadDirAbsolutePath,
                                                                newName), '\\');

            // Get the name of this file
            string fileName = Path.GetFileName(relativeFilePath);

            // Form the path where file is currently stored on server
            string fileOldAbsolutePath = Path.Combine(uploadDirAbsolutePath, oldDirName, fileName);

            // Form a new path where file is to be stored
            string fileNewAbsolutePath = Path.Combine(uploadDirAbsolutePath, newDirName, fileName);

            // and move the file to the new path
            File.Move(fileOldAbsolutePath, fileNewAbsolutePath);

            // On the basis of file type, we have to move the thumbnail for the file as well
            // Thumbnail isn't generated for all files like PDF, TXT don't have it generated
            // as thumbnails are static files (present in web app) in those cases
            switch (GeneralUtilities.GetFileType(relativeFilePath))
            {
                // Only images have thumbnails to move
                case FileConstants.ContentTypes.IMAGE: {
                        // Get the name of corresponding thumbnail image generated for this file
                        string thumbnailImageName = ImageUtilities.CreateUniqueThumbnailImageFileName(Path.GetFileName(relativeFilePath));

                        // If we get the thumbnail image name, then we will 
                        // move that as well
                        if (thumbnailImageName != null)
                        {
                            // Form the path where thumbnail file is currently stored on server
                            string thumbFileOldAbsolutePath = Path.Combine(uploadDirAbsolutePath, oldDirName, thumbnailImageName);

                            // Form a new path where thumbnail file is to be stored
                            string thumbFileNewAbsolutePath = Path.Combine(uploadDirAbsolutePath, newDirName, thumbnailImageName);

                            // and move the thumbnail file to the new path
                            File.Move(thumbFileOldAbsolutePath, thumbFileNewAbsolutePath);
                        }
                        break; 
                    }
            }

            // If the old directory is having no files left
            if (!Directory.EnumerateFiles(Path.GetDirectoryName(fileOldAbsolutePath)).Any())
            {
                // then let us delete it
                Directory.Delete(Path.GetDirectoryName(fileOldAbsolutePath));
            }

            // -------------------------------------------------------------
            // PART - 2: Update Database with new path mapped to a new name
            // -------------------------------------------------------------

            // Form a new relative path to be updated in database
            newRelativePath = GeneralConstants.UPLOAD_DIR_RELATIVE_WEB + newDirName + "/" + fileName;

            // Update the database
            MoveFileEntryInDatabase(dao, relativeFilePath, newName, newRelativePath, 
                                    GeneralUtilities.GetThumbnailImagePath(newRelativePath),
                                    out existingName);

        }


        /// <summary>
        /// Deletes the file entry in disk and in database
        /// </summary>
        /// <param name="uploadDirAbsolutePath">absolute path of the Upload directory</param>
        /// <param name="relativeFilePath">relative path of the file</param>
        public void Delete(string uploadDirAbsolutePath,
                         string relativeFilePath)
        {
            // -----------------------------------------
            // STEP - 1 : Delete Physical file
            // -----------------------------------------

            // Get the folder name where this file is stored
            string dirName = GeneralUtilities.GetUniqueFolderName(relativeFilePath);

            // Get the name of this file
            string fileName = Path.GetFileName(relativeFilePath);

            // Form the path where file is currently stored on server
            string fileAbsolutePath = Path.Combine(uploadDirAbsolutePath, dirName, fileName);

            // Delete the file
            GeneralUtilities.DeleteFile(fileAbsolutePath);

            // On the basis of file type, we have to delete the thumbnail for the file as well
            // Thumbnail isn't generated for all files like PDF, TXT don't have it generated
            // as thumbnails are static files (present in web app) in those cases
            switch (GeneralUtilities.GetFileType(relativeFilePath))
            {
                // Only images have thumbnails to delete
                case FileConstants.ContentTypes.IMAGE:
                    {
                        // Get the name of corresponding thumbnail image generated for this file
                        string thumbnailImageName = ImageUtilities.CreateUniqueThumbnailImageFileName(Path.GetFileName(relativeFilePath));

                        // If we get the thumbnail image name, then we will 
                        // delete that as well
                        if (thumbnailImageName != null)
                        {
                            // Form the path where thumbnail file is stored on server
                            string thumbFileAbsolutePath = Path.Combine(uploadDirAbsolutePath, dirName, thumbnailImageName);

                            // and delete the thumbnail file
                            GeneralUtilities.DeleteFile(thumbFileAbsolutePath);
                        }
                        break;
                    }
            }


            // -----------------------------------------
            // STEP - 2: Delete entry in database
            // -----------------------------------------

            DeleteFileEntryInDatabase(dao, relativeFilePath);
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
            if (!string.IsNullOrEmpty(pathOfThumbnailFile))
            {
                // then create thumbnail image
                using (Image image = System.Drawing.Image.FromFile(pathOfFile))
                {
                    Image thumb = image.GetThumbnailImage(FileConstants.FileTypeImage.THUMBNAIL_SIZE,
                                                          FileConstants.FileTypeImage.THUMBNAIL_SIZE, () => false, IntPtr.Zero);
                    thumb.Save(pathOfThumbnailFile);
                }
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


        /// <summary>
        /// Moves file entry in database
        /// </summary>
        /// <param name="oldFileLocation">old location of the file</param>
        /// <param name="newName">name to be associated with image</param>
        /// <param name="newFileLocation">new path for file</param>
        /// <param name="newThumbLocation">new path for thumbnail image</param>
        private void MoveFileEntryInDatabase(DAO dao,
                                             string oldFileLocation,
                                             string newName, // name as enterered on Name field
                                             string newFileLocation,
                                             string newThumbLocation,
                                         out string existingName)
        {
            // Updates row in database
            dao.UpdateRow(oldFileLocation,
                          newName,
                          newFileLocation,
                          newThumbLocation,
                      out existingName);
        }

        /// <summary>
        /// Deletes file entry in database
        /// </summary>
        /// <param name="fileLocation">old location of the file</param>
        private void DeleteFileEntryInDatabase(DAO dao,
                                             string fileLocation)
        {
            // Updates row in database
            dao.DeleteRow(fileLocation);
        }
    }
}