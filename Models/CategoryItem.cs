using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace App_Tasker.Models
{
    internal class CategoryItem
    {
        public string Name { get; set; }

        public ObservableCollection<TaskItems> Tasks { get; set; }

        public int TaskCount => Tasks?.Count ?? 0;
    }
}
