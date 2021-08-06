using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Models.Habits
{
    public class Habit
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Acronym { get; set; }
        public int PlusPoints { get; set; }
        public int MinusPoints { get; set; }
        public string Category { get; set; }
    }
}