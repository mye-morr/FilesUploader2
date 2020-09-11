using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Models
{
    /// <summary>
    /// This is the model for Create Account Form / View
    /// </summary>
    public class UserManagementModel
    {
        // Collection of User Information
        public List<UserInfo> UserInfo { get; set; }
    }
}