using System;
using System.Collections.Generic;
using System.Text;

namespace App_Tasker.Models
{
    internal class TaskItems
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Category { get; set; }
        public bool IsCompleted { get; set; }
    }
}
