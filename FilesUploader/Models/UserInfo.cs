using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace FilesUploader.Models
{
    /// <summary>
    /// Model for a single user row shown on screen
    /// </summary>
    public class UserInfo
    {
        [Display(Name = "Id")]
        [Required(ErrorMessage = "User Id is mandatory")]
        public long Id;

        [Display(Name = "Username")]
        [Required(ErrorMessage = "Please provide username")]
        public string Username;

        [Display(Name = "Roles")]
        [Required(ErrorMessage = "Atleast one role should be assigned")]
        public List<string> Roles;

        [Display(Name = "Oversees Users")]
        public List<string> OverseesUsers;

        [Display(Name = "Oversees Topics")]
        public List<string> OverseesTopics;
    }
}