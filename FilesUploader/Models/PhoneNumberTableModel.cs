using FilesUploader.DAO;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace FilesUploader.Models
{
    /// <summary>
    /// Model for mapping phone number to the custom table
    /// </summary>
    public class PhoneNumberCustomTableModel
    {
        [Display(Name = "Phone Number")]
        public string PhoneNumber { set; get; }

        [Display(Name = "Table Name")]
        public string TableName { set; get; } = TableEventsDAO.TBL_FRIENDLY_NAME;
    }
}