using FilesUploader.Constants;
using FilesUploader.DAO;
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
        private TableFilesDAO tableFilesDAO = null;

        // Constructor
        public FileHandler(TableFilesDAO dao)
        {
            this.tableFilesDAO = dao;
        }

        /// <summary>
        /// Saves the incoming files
        /// </summary>
        /// <param name="userId">Id of the user against whom operation is to be performed</param>
        /// <param name="uploadDirAbsolutePath">Absolute path of the directory here upload of files is to be performed</param>
        /// <param name="uploadDirRelativePath">Relative path of the directory where upload is to be performed</param>
        /// <param name="description">name for the upload given by user on Input 'Name'</param>
        /// <param name="topic">Just a name which is associated with this files table</param>
        /// <param name="files">Files uploaded by the user against above name</param>
        public void Save(long userId,
                         string uploadDirAbsolutePath,
                         string uploadDirRelativePath,
                         string description,
                         string topic,
                         HttpPostedFileBase[] files)
        {
            // go over files one by one
            foreach (HttpPostedFileBase uploadedFile in files)
            {
                // and based on file type, do the saving
                switch(FileUtilities.GetFileType(uploadedFile.FileName))
                {
                    case FileConstants.ContentTypes.IMAGE:
                        SaveImage(userId, uploadDirAbsolutePath, uploadDirRelativePath, description, topic, uploadedFile);
                        break;

                    case FileConstants.ContentTypes.PDF:
                        SavePDF(userId, uploadDirAbsolutePath, uploadDirRelativePath, description, topic, uploadedFile);
                        break;

                    case FileConstants.ContentTypes.TEXT:
                        SaveTXT(userId, uploadDirAbsolutePath, uploadDirRelativePath, description, topic, uploadedFile);
                        break;

                    case FileConstants.ContentTypes.AUDIO_MP3:
                    case FileConstants.ContentTypes.AUDIO_OGG:
                    case FileConstants.ContentTypes.AUDIO_WAV:
                        SaveAudio(userId, uploadDirAbsolutePath, uploadDirRelativePath, description, topic, uploadedFile);
                        break;
                }

                // Dispose the stream
                if (uploadedFile.InputStream != null)
                    uploadedFile.InputStream.Dispose(); 
            }
        }

        /// <summary>
        /// Saves the incoming file of type IMAGE
        /// </summary>
        /// <param name="userId">Id of the user against whom operation is to be performed</param>
        /// <param name="uploadDirAbsolutePath">Absolute path of the directory here upload of files is to be performed</param>
        /// <param name="uploadDirRelativePath">Relative path of the directory where upload is to be performed</param>
        /// <param name="description">name for the upload given by user on Input 'Name'</param>
        /// <param name="topic">Just a name which is associated with this files table</param>
        /// <param name="files">Files uploaded by the user against above name</param>
        public void SaveImage(long userId,
                         string uploadDirAbsolutePath,
                         string uploadDirRelativePath,
                         string description,
                         string topic,
                         HttpPostedFileBase uploadedImage)
        {
            // Generate unique name to avoid collision
            string uniqueImageName = FileUtilities.CreateUniqueFileName(uploadedImage.FileName);
            string uniqueThumbImgName = ImageUtilities.CreateUniqueThumbnailImageFileName(uniqueImageName);

            // It is required that files for each upload must be saved
            // in a single directory which is unique for the description provided
            // Hence, create unique directories
            // First one is the absolute path i.e. without dots
            string uniqueAbsolutePathForFileSystem = FileUtilities.
                                                        CreateUniquePath(uploadDirAbsolutePath,
                                                        description);
            // Second one is a path relative to current directory i.e. with dots
            string uniqueRelativePathForDatabase = FileUtilities.
                                                        CreateUniquePath(uploadDirRelativePath,
                                                        description);

            // First save to disk
            SaveFileToDisk(uploadedImage,
                           uniqueAbsolutePathForFileSystem + uniqueImageName,
                           uniqueAbsolutePathForFileSystem + uniqueThumbImgName);

            // and then to database
            SaveFileEntryToDatabase(tableFilesDAO,
                                    userId,
                                    description,
                                    uniqueRelativePathForDatabase + uniqueImageName,
                                    uniqueRelativePathForDatabase + uniqueThumbImgName,
                                    topic);
        }

        /// <summary>
        /// Saves the incoming file of type PDF
        /// </summary>
        /// <param name="userId">Id of the user against whom operation is to be performed</param>
        /// <param name="uploadDirAbsolutePath">Absolute path of the directory here upload of files is to be performed</param>
        /// <param name="uploadDirRelativePath">Relative path of the directory where upload is to be performed</param>
        /// <param name="description">name for the upload given by user on Input 'Name'</param>
        /// <param name="topic">Just a name which is associated with this files table</param>
        /// <param name="uploadedPDF">Files uploaded by the user against above name</param>
        public void SavePDF(long userId,
                         string uploadDirAbsolutePath,
                         string uploadDirRelativePath,
                         string description,
                         string topic,
                         HttpPostedFileBase uploadedPDF)
        {
            // Invoke underlying function to do the job
            SaveWithThumbnail(userId,
                              uploadDirAbsolutePath,
                              uploadDirRelativePath,
                              description,
                              topic,
                              uploadedPDF,
                              FileConstants.FileTypePdf.THUMBNAIL);
        }

        /// <summary>
        /// Saves the incoming file of type TXT
        /// </summary>
        /// <param name="userId">Id of the user against whom operation is to be performed</param>
        /// <param name="uploadDirAbsolutePath">Absolute path of the directory here upload of files is to be performed</param>
        /// <param name="uploadDirRelativePath">Relative path of the directory where upload is to be performed</param>
        /// <param name="description">name for the upload given by user on Input 'Name'</param>
        /// <param name="topic">Just a name which is associated with this files table</param>
        /// <param name="uploadedTXT">Files uploaded by the user against above name</param>
        public void SaveTXT(long userId,
                         string uploadDirAbsolutePath,
                         string uploadDirRelativePath,
                         string description,
                         string topic,
                         HttpPostedFileBase uploadedTXT)
        {
            // Invoke underlying function to do the job
            SaveWithThumbnail(userId,
                              uploadDirAbsolutePath,
                              uploadDirRelativePath,
                              description,
                              topic,
                              uploadedTXT,
                              FileConstants.FileTypeTxt.THUMBNAIL);
        }


        /// <summary>
        /// Saves the incoming file of type PDF
        /// </summary>
        /// <param name="userId">Id of the user against whom operation is to be performed</param>
        /// <param name="uploadDirAbsolutePath">Absolute path of the directory here upload of files is to be performed</param>
        /// <param name="uploadDirRelativePath">Relative path of the directory where upload is to be performed</param>
        /// <param name="description">name for the upload given by user on Input 'Name'</param>
        /// <param name="topic">Just a name which is associated with this files table</param>
        /// <param name="uploadedAudio">Audio File uploaded by the user against above name</param>
        public void SaveAudio(long userId,
                              string uploadDirAbsolutePath,
                              string uploadDirRelativePath,
                              string description,
                              string topic,
                              HttpPostedFileBase uploadedAudio)
        {
            // Invoke underlying function to do the job
            SaveWithThumbnail(userId, 
                              uploadDirAbsolutePath,
                              uploadDirRelativePath,
                              description,
                              topic,
                              uploadedAudio,
                              FileConstants.FileTypeAudio.THUMBNAIL);
        }

        /// <summary>
        /// Saves the incoming file for which thumbnail is provided by user
        /// Used for file types like PDF, TXT, AUDIO
        /// </summary>
        /// <param name="userId">Id of the user against whom operation is to be performed</param>
        /// <param name="uploadDirAbsolutePath">Absolute path of the directory here upload of files is to be performed</param>
        /// <param name="uploadDirRelativePath">Relative path of the directory where upload is to be performed</param>
        /// <param name="description">name for the upload given by user on Input 'Name'</param>
        /// <param name="topic">Just a name which is associated with this files table</param>
        /// <param name="uploadedFile">Files uploaded by the user against above name</param>
        /// <param name="relativeThumbnailPath">Relative path of the thumbnail for this file</param>
        private void SaveWithThumbnail(long userId, 
                                      string uploadDirAbsolutePath,
                                      string uploadDirRelativePath,
                                      string description,
                                      string topic,
                                      HttpPostedFileBase uploadedFile,
                                      string relativeThumbnailPath)
        {
            // Generate unique name to avoid collision
            string uniqueFileName = FileUtilities.CreateUniqueFileName(uploadedFile.FileName);

            // It is required that files for each upload must be saved
            // in a single directory which is unique for the description provided
            // Hence, create unique directories
            // First one is the absolute path i.e. without dots
            string uniqueAbsolutePathForFileSystem = FileUtilities.
                                                        CreateUniquePath(uploadDirAbsolutePath,
                                                        description);
            // Second one is a path relative to current directory i.e. with dots
            string uniqueRelativePathForDatabase = FileUtilities.
                                                        CreateUniquePath(uploadDirRelativePath,
                                                        description);

            // First save to disk
            SaveFileToDisk(uploadedFile,
                           uniqueAbsolutePathForFileSystem + uniqueFileName,
                           null /* no physical file for thumbnail to save */);

            // and then to database
            SaveFileEntryToDatabase(tableFilesDAO,
                                    userId,
                                    description,
                                    uniqueRelativePathForDatabase + uniqueFileName,
                                    relativeThumbnailPath,
                                    topic);
        }

        /// <summary>
        /// Creates zip file
        /// </summary>
        /// <param name="userId">Id of the user against whom operation is to be performed</param>
        /// <param name="uploadDirAbsolutePath">server absolute path where uploads are placed</param>
        /// <param name="id">Recent id of the upload</param>
        /// <param name="uniqueFolderName">folder name associated with upload</param>
        /// <returns>path where zip file is created</returns>
        public string Zip(long userId,
                        string uploadDirAbsolutePath,
                        long id,
                        string uniqueFolderName)
        {
            // If there is not a valid user Id
            if (userId <= 0)
                return null;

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
                    zipArchive.CreateEntryFromFile(fileName, FileUtilities.GetOriginalFileName(Path.GetFileName(fileName)));
                }
            }

            // finally return the path where zip file is created
            return zipFileNameWithPath;
        }

        /// <summary>
        /// Moves the file entry in disk and in database
        /// </summary>
        /// <param name="userId">Id of the user against whom operation is to be performed</param>
        /// <param name="uploadDirAbsolutePath">absolute path of the Upload directory</param>
        /// <param name="relativeFilePath">relative path of the file</param>
        /// <param name="newName">name against which file is to be moved</param>
        /// <param name="existingName">out parameter - gives existing name against which file is in database</param>
        /// <param name="newRelativePath">out parameter - gives the new relative path where file is moved</param>
        public void Move(long userId,
                         string uploadDirAbsolutePath, 
                         string relativeFilePath, 
                         string newName,
                     out string newRelativePath,
                     out string existingName) 
        {
            // --------------------------------------------------------------------
            // PART -1 : Physically Move the file in different folder (newDirName)
            // --------------------------------------------------------------------

            // Get the current folder name after upload where this file is stored
            string oldDirName = FileUtilities.GetUniqueFolderName(relativeFilePath);

            // Get the new directory name after upload whiere the file is to be stored
            string newDirName = FileUtilities.GetUniqueFolderName(FileUtilities.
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
            switch (FileUtilities.GetFileType(relativeFilePath))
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
            MoveFileEntryInDatabase(tableFilesDAO, userId, relativeFilePath, newName, newRelativePath, 
                                    FileUtilities.GetThumbnailImagePath(newRelativePath),
                                    out existingName);

        }


        /// <summary>
        /// Deletes the file entry in disk and in database
        /// </summary>
        /// <param name="userId">Id of the user against whom operation is to be performed</param>
        /// <param name="uploadDirAbsolutePath">absolute path of the Upload directory</param>
        /// <param name="relativeFilePath">relative path of the file</param>
        public void Delete(long userId, string uploadDirAbsolutePath,
                         string relativeFilePath)
        {
            // -----------------------------------------
            // STEP - 1 : Delete Physical file
            // -----------------------------------------

            // Get the folder name where this file is stored
            string dirName = FileUtilities.GetUniqueFolderName(relativeFilePath);

            // Get the name of this file
            string fileName = Path.GetFileName(relativeFilePath);

            // Form the path where file is currently stored on server
            string fileAbsolutePath = Path.Combine(uploadDirAbsolutePath, dirName, fileName);

            // Delete the file
            FileUtilities.DeleteFile(fileAbsolutePath);

            // On the basis of file type, we have to delete the thumbnail for the file as well
            // Thumbnail isn't generated for all files like PDF, TXT don't have it generated
            // as thumbnails are static files (present in web app) in those cases
            switch (FileUtilities.GetFileType(relativeFilePath))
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
                            FileUtilities.DeleteFile(thumbFileAbsolutePath);
                        }
                        break;
                    }
            }


            // -----------------------------------------
            // STEP - 2: Delete entry in database
            // -----------------------------------------

            DeleteFileEntryInDatabase(tableFilesDAO, userId, relativeFilePath);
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
        /// <param name="userId">Id of the user against whom operation is to be performed</param>
        /// <param name="pictureName">name to be associated with image</param>
        /// <param name="imgLocation">path for original image</param>
        /// <param name="imgThumbLocation">path for thumbnail image</param>
        /// <param name="topic">a name which associates this file table</param>
        private void SaveFileEntryToDatabase(TableFilesDAO dao,
                                             long userId,
                                             string pictureName,
                                             string imgLocation,
                                             string imgThumbLocation, 
                                             string topic)
        {
            // Insert new row in database
            dao.InsertRow(userId,
                          pictureName,
                          imgLocation,
                          imgThumbLocation,
                          topic);
        }


        /// <summary>
        /// Moves file entry in database
        /// </summary>
        /// <param name="userId">Id of the user against whom operation is to be performed</param>
        /// <param name="oldFileLocation">old location of the file</param>
        /// <param name="newName">name to be associated with image</param>
        /// <param name="newFileLocation">new path for file</param>
        /// <param name="newThumbLocation">new path for thumbnail image</param>
        private void MoveFileEntryInDatabase(TableFilesDAO dao,
                                             long userId,
                                             string oldFileLocation,
                                             string newName, // name as enterered on Name field
                                             string newFileLocation,
                                             string newThumbLocation,
                                         out string existingName)
        {
            // Updates row in database
            dao.UpdateRow(userId, 
                          oldFileLocation,
                          newName,
                          newFileLocation,
                          newThumbLocation,
                      out existingName);
        }

        /// <summary>
        /// Deletes file entry in database
        /// </summary>
        /// <param name="fileLocation">old location of the file</param>
        /// <param name="userId">Id of the user against whom operation is to be performed</param>
        private void DeleteFileEntryInDatabase(TableFilesDAO dao, long userId,
                                               string fileLocation)
        {
            // Updates row in database
            dao.DeleteRow(userId, fileLocation);
        }

        /// <summary>
        /// Checks if the given file belongs to the given userId
        /// </summary>
        /// <param name="userId">Id of the user</param>
        /// <param name="filePath">relative path of file</param>
        /// <returns>true, if it belongs to user</returns>
        public bool IsUsersFile(long userId, string filePath)
        {
            // Try to fetch this row by quering with userId. If we succeed, then this 
            // file belongs to current user
            return tableFilesDAO.GetCurrentRow(userId, filePath) != null ? true : false ;
        }

        /// <summary>
        /// Checks if the given file id belongs to the given userId
        /// </summary>
        /// <param name="userId">Id of the user</param>
        /// <param name="id">ID of the file</param>
        /// <returns>true, if it belongs to user</returns>
        public bool IsUsersFile(long userId, long id)
        {
            // Try to fetch this row by quering with userId. If we succeed, then this 
            // file belongs to current user
            return tableFilesDAO.GetCurrentRow(userId, id) != null ? true : false;
        }
    }
}