using System;
using System.Collections.Generic;
using System.IO;
using FilesUploader.Models;
using FilesUploader.DAO;
using FilesUploader.Utilities;
using System.Web;
using System.Linq;
using FilesUploader.Constants;
using org.apache.pdfbox.pdmodel;
using org.apache.pdfbox.pdmodel.interactive.form;
using OfficeOpenXml;
using OfficeOpenXml.Table;
using System.Data;
using FilesUploader.Commands;

namespace FilesUploader.Handlers
{
    /// <summary>
    /// This class is a handler for doing operations related to 
    /// the tables which are created by users
    /// </summary>
    public class TablesHandler
    {
        // reference to DAO
        private UserTablesDAO userTablesDAO;

        // Just a contructor
        public TablesHandler(UserTablesDAO userTablesDAO)
        {
            this.userTablesDAO = userTablesDAO;
        }

        /// <summary>
        /// Creates a new table in the database
        /// </summary>
        /// <param name="tablename">name of the table</param>
        /// <param name="schemaRows">rows containing the schema information</param>
        public void CreateTable(string tablename, List<UserTableSchemaCol> schemaRows)
        {
            if (schemaRows != null && schemaRows.Count > 0)
            {
                // if Id column is not present with correct data type
                if (schemaRows[0].Name != "Id" &&
                    schemaRows[0].DataType != "bigint")
                {
                    // throw an exception
                    throw new Exception("First column must be Id with datatype as bigint");
                }

                // Go over each schema row
                foreach (UserTableSchemaCol schemaRow in schemaRows)
                {
                    // if we find invalid data type
                    if (!GeneralUtilities.IsValidDataType(schemaRow.DataType))
                    {
                        // throw an exception
                        throw new Exception("Invalid data type for column " + schemaRow.Name);
                    }
                }

                // Invoke creation via DAO
                userTablesDAO.CreateTable(tablename, schemaRows);
            }
        }

        /// <summary>
        /// Handles Uploading form file to server disk
        /// </summary>
        /// <param name="uploadDir">absolute path of upload directory</param>
        /// <param name="username">user who uploaded this file</param>
        /// <param name="table">table whose form file is to be saved</param>
        /// <param name="file">form file which is being uploaded</param>
        public void UploadFormFile(string uploadDir, string username, string table, HttpPostedFileBase file)
        {
            // movie ahead only if we have PDF file
            if (Path.GetExtension(file.FileName) != FileConstants.FileTypePdf.EXTENTION_PDF)
                throw new Exception("Only PDF Form files are allowed");

            // Save form file to disk
            var formFilePathWithName = SaveFormFile(uploadDir, username, table, file);

            // If the file uplaoded doesn't contain form
            if (!HasForm(formFilePathWithName))
            {
                // Delete it
                File.Delete(formFilePathWithName);

                // and throw to user
                throw new Exception("Form file must contain a form.");
            }
        }

        /// <summary>
        /// Handles filling form file for a given table with values from row of given id
        /// </summary>
        /// <param name="uploadDir">absolute path of upload directory</param>
        /// <param name="username">user who uploaded this file</param>
        /// <param name="table">table whose form file is to be saved</param>
        /// <param name="id">id of row whose values are to be populated in form</param>
        public string FillFormFile(string uploadDir, string username, string table, long id)
        {
            // placeholder for path to return
            string filledFormFileNameWithPath = null;

            // form tablename which is to be queried
            string tablename = $"{username}_{table}";

            // ----------------------------------------------------------
            // STEP - 1: Fetch Table Schema
            // ----------------------------------------------------------
            var columns = userTablesDAO.GetColumns(tablename);

            // ----------------------------------------------------------
            // STEP - 2: Fetch Values from Table for row with this id
            // ----------------------------------------------------------
            var values = userTablesDAO.Select(tablename, id)[0];

            // ----------------------------------------------------------
            // STEP - 3: Populate values in the form file
            // ----------------------------------------------------------

            // path where form file is saved
            string formFileNameWithPath = GetFormFileNameWithPath(uploadDir, username, table);

            // open existing PDF form file document
            PDDocument formFile = PDDocument.load(new java.io.File(formFileNameWithPath));

            try
            {
                // get the form
                PDAcroForm form = formFile.getDocumentCatalog().getAcroForm();

                // and if there is a form we could get
                // we will get form always as while uploading we checked
                // if form exists in the PDF file
                if (form != null)
                {
                    // go over each column of the table
                    for (int inx = 1; inx < columns.Length; inx++)
                    {
                        // obtain the field with current column name in the PDF file
                        var field = form.getField(columns[inx]);

                        // and if we could find it
                        if (field != null)
                            // populate it with value
                            field.setValue(values[inx]);
                    }

                    // get directory of form file
                    var formFileDirectory = Path.GetDirectoryName(formFileNameWithPath);

                    // get name of file
                    var formFileName = Path.GetFileName(formFileNameWithPath);

                    // make path where filled form file is to be saved
                    // Append FF before tablename to indicate form file is filled
                    // This is done because we are creating only single filled file 
                    // irrespective of ids i.e. for any id the name of the filled form file will
                    // be same. 
                    // This is done to avoid bloat of files on server and to avoid cleanup job.
                    filledFormFileNameWithPath = $"{formFileDirectory}\\{"FF"}{formFileName}";

                    // if file already exists from previous run
                    if (File.Exists(filledFormFileNameWithPath))
                    {
                        // Delete it
                        File.Delete(filledFormFileNameWithPath);
                    }

                    // Save the filled out form at this path
                    formFile.save(filledFormFileNameWithPath);
                }
            }
            finally
            {
                // close the file
                formFile.close();
            }

            // return path of file we created
            return filledFormFileNameWithPath;
        }

        /// <summary>
        /// Handles filling form file for a given table with values from row of given id
        /// </summary>
        /// <param name="uploadDir">absolute path of upload directory</param>
        /// <param name="username">user who uploaded this file</param>
        /// <param name="table">table whose form file is to be saved</param>
        /// <param name="id">id of row whose values are to be populated in form</param>
        public void DeleteFormFile(string uploadDir, string username, string table)
        {
            // path where form file is present
            string formFileNameWithPath = GetFormFileNameWithPath(uploadDir, username, table);

            // delete if the file exists
            if (File.Exists(formFileNameWithPath))
                File.Delete(formFileNameWithPath);
        }

        /// <summary>
        /// Handles Uploading data in excel file to given table
        /// </summary>
        /// <param name="username">user who uploaded this file</param>
        /// <param name="table">table where excel file data is to be saved</param>
        /// <param name="file">excel file from which data is to be uplaoded</param>
        /// <returns>number of rows uploaded</returns>
        public int UploadDataFromExcel(string username, string tablename, HttpPostedFileBase file)
        {
            // get tablename where data is to be uploaded
            string tableName = GeneralUtilities.GetTableName(username, tablename);

            // Get columns for this table
            var columns = userTablesDAO.GetColumns(tableName);

            // Placeholder for data to be read from excel 
            List<string[]> excelData = new List<string[]>();

            // Open excel file for reading
            using (var excelFile = new ExcelPackage(file.InputStream))
            {
                // Get the first worksheet in the excel workbook
                ExcelWorksheet worksheet = excelFile.Workbook.Worksheets[1];

                // we will start reading from this row
                // it is first row as per EPPlus
                int rowInx = 1;

                // placeholder to indicate that row is a header tow
                bool isHeader;

                // go over rows in excel file
                while (true)
                {
                    // assume a row is not a header row
                    isHeader = false;

                    // placeholder for current row data
                    // one less then length as first column is 'Id'
                    string[] rowData = new string[columns.Length - 1];

                    // placeholder to indicate that cell had a value in any column
                    bool anyCellHasValue = false;

                    // go over the columns in the excel
                    for (int colInx = 1; colInx < columns.Length; colInx++)
                    {
                        // Store value in current cell in row data
                        rowData[colInx - 1] = worksheet.Cells[rowInx, colInx].Value != null ? worksheet.Cells[rowInx, colInx].Value.ToString() : null;

                        // store if this column had any value
                        anyCellHasValue |= rowData[colInx - 1] != null;
                    }

                    // If this is a first row
                    if (rowInx == 1)
                    {
                        isHeader = true; // assume so

                        // go over the row data
                        for (var inx  = 0; inx < rowData.Length; inx++)
                        {
                            // and the data in this row of excel matches with column names
                            isHeader &= string.Equals(rowData[inx], columns[inx + 1], StringComparison.OrdinalIgnoreCase);
                        }
                    }

                    // if the last read row had any data
                    if (anyCellHasValue)
                    {
                        // add this row to our data list
                        if(!isHeader)
                            excelData.Add(rowData);

                        // move to next row
                        rowInx++;
                    }
                    else
                    {
                        // we are done reading excel file
                        break;
                    }
                }
            }

            // If we have any rows to upload
            if (excelData.Count > 0)
            {
                // then go over the data rows
                foreach (var rowValues in excelData)
                {
                    // insert this row via SMS command utility, so we can use the same code
                    var insertRowCommand = new InsertRowCommand(tablename, rowValues);
                    insertRowCommand.SetUser(username);
                    insertRowCommand.Execute(userTablesDAO);
                }
            }

            // return the count of rows we uploaded
            return excelData.Count;
        }

        /// <summary>
        /// Downloads data in given table into an excel file
        /// </summary>
        /// <param name="username">user who uploaded this file</param>
        /// <param name="tablename">table whose data is to be downlaoded in excel file</param>
        /// <returns>number of rows uploaded</returns>
        public byte[] DownloadDataInExcel(string username, string tablename)
        {
            // Create a new excel file
            using (var package = new ExcelPackage())
            {
                // with worksheet name as tablename
                var worksheet = package.Workbook.Worksheets.Add(tablename);

                // Placeholder for data from db table
                DataTable dataTable = null;
                
                // Select data from the table into the above datatable
                userTablesDAO.SelectAll(GeneralUtilities.GetTableName(username, tablename), out dataTable);

                // Populate the data in excel starting from cell "A1"
                worksheet.Cells["A1"].LoadFromDataTable(dataTable, true, TableStyles.Light20);

                // return excel as bytes array
                return package.GetAsByteArray();
            }
        }

        /// <summary>
        /// Checks if the PDF form file contains a form
        /// </summary>
        /// <param name="formFileNameWithPath">path with name of form file</param>
        /// <returns></returns>
        public bool HasForm(string formFileNameWithPath)
        {
            // open existing PDF form file document
            PDDocument formFile = PDDocument.load(new java.io.File(formFileNameWithPath));

            // return true if we have form
            var form = formFile.getDocumentCatalog().getAcroForm();

            // close the form file
            formFile.close();

            // return true if we have form
            return form == null ? false : true;
        }

        /// <summary>
        /// Saves Form file in filesystem
        /// </summary>
        /// <param name="uploadDir">absolute path of upload directory</param>
        /// <param name="username">user who uploaded this file</param>
        /// <param name="table">table whose form file is to be saved</param>
        /// <param name="file">form file which is being uploaded</param>
        public string SaveFormFile(string uploadDir, string username, string table, HttpPostedFileBase file)
        {
            // directory where file is to be saved
            string fileDirectory = GetFormFileDirectory(uploadDir, username);
            // path where file is to be saved
            string filePath = $"{fileDirectory}\\{table}_{file.FileName}";
            
            // If the user directory does not exists
            if (!Directory.Exists(fileDirectory))
                // create one
                Directory.CreateDirectory(fileDirectory);
            else
            {
                // if file already exists
                if (File.Exists(filePath))
                    // delete it
                    File.Delete(filePath);
            }

            // save file to disk
            file.SaveAs(filePath);

            // return path (w/ name) where file is saved
            return filePath;
        }

        /// <summary>
        /// Gets the name of the form file (with path) for the current topic and username
        /// </summary>
        /// <param name="uploadDir">absolute path of upload directory</param>
        /// <param name="username">name of the user</param>
        /// <param name="table">name of the table</param>
        /// <returns></returns>
        public string GetFormFileNameWithPath(string uploadDir, string username, string table)
        {
            // directory where file is to be saved
            string fileDirectory = GetFormFileDirectory(uploadDir, username);

            // palcedholer for name
            string formFileNameWithPath = null;

            // If the user directory exists
            if (Directory.Exists(fileDirectory))
            {
                var results = SearchFormFile(fileDirectory, table, FileConstants.FileTypePdf.EXTENTION_PDF);
                formFileNameWithPath = results.Count() > 0 ? results.Single() : null;
            }

            // return what we found
            return formFileNameWithPath;
        }

        /// <summary>
        /// Checks if the form file exists on server disk
        /// </summary>
        /// <param name="table">topic whose form file is to be checked</param>
        /// <returns></returns>
        public bool FormFileExists(string uploadDir, string username, string table)
        {
            // directory where file is to be saved
            string fileDirectory = GetFormFileDirectory(uploadDir, username);

            // placeholder for form file path
            string formFileNameWithPath = null;

            // search directory for a form file
            // if the user directory exists
            if (Directory.Exists(fileDirectory))
            {
                var results = SearchFormFile(fileDirectory, table, FileConstants.FileTypePdf.EXTENTION_PDF);
                formFileNameWithPath = results.Count() > 0 ? results.Single() : null;
            }

            // if we got file, return true
            return formFileNameWithPath == null ? false : true;
        }

        /// <summary>
        /// Gets the path of the directory for form file 
        /// </summary>
        /// <param name="uploadDir">absolute path of upload directory</param>
        /// <param name="username">name of the user</param>
        /// <returns></returns>
        private string GetFormFileDirectory(string uploadDir, string username)
        {
            return $"{uploadDir}{username}";
        }

        /// <summary>
        /// Searches a given directory for file naem containing given prefix
        /// </summary>
        /// <param name="fileDirectory">directory to be searched</param>
        /// <param name="prefix">file name which contains prefix</param>
        /// <returns></returns>
        private IEnumerable<string> SearchFormFile(string fileDirectory, string prefix, string suffix)
        {
            return from file in Directory.GetFiles(fileDirectory)
                   where Path.GetFileName(file).StartsWith(prefix + "_")
                   && Path.GetFileName(file).EndsWith(suffix)
                   select file;
        }



    }
}