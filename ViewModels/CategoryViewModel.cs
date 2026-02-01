using App_Tasker.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace App_Tasker.ViewModels
{
    internal class CategoryViewModel
    {
        public string Name { get; set; }

        public ObservableCollection<TaskItems> Tasks { get; set; } = new();

        public int TaskCount => Tasks.Count;
    }
}
