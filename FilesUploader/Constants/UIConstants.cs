using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Constants
{
    public class UIConstants
    {
        // All errors shown to user
        public static readonly string[] SMS_ERRORS = new string[] {
                                                                "Unauthorized: This number is not registered",
                                                                "Error: Table not found",
                                                                "Error: Invalid Command",
                                                                "Error: Failed to insert row",
                                                                "Error: Plan with specified name does not exist",
                                                                "Error: Status can be updated for 'In Progress' plans only",
                                                                "Error: Unknown error has occured, please try again.",
                                                                "Error: Overseer {0} does not exists",
                                                                "Error: Only flagged plan can be appealed"
                                                               };

        public static readonly string ADD_NEW_TOPIC = "Add New Topic";
        public static readonly string ADD_NEW_TABLE = "Add New Table";
        public static readonly string ACTION_NEW_TOPIC = "NewTopic";
    }
}