using App_Tasker.Models;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace App_Tasker.ViewModels
{
    internal class MainViewModel : BindableObject
    {
        // ======================
        // Collections
        // ======================
        public ObservableCollection<TaskItems> AllTasks { get; }
        public ObservableCollection<TaskItems> FilteredTasks { get; }
        public ObservableCollection<CategoryViewModel> Categories { get; }

        // ======================
        // Selected Category
        // ======================
        private string selectedCategory;
        public string SelectedCategory
        {
            get => selectedCategory;
            set
            {
                selectedCategory = value;
                OnPropertyChanged();
                FilterTasks();
            }
        }

        // ======================
        // Add Category Modal
        // ======================
        private bool isAddCategoryVisible;
        public bool IsAddCategoryVisible
        {
            get => isAddCategoryVisible;
            set
            {
                isAddCategoryVisible = value;
                OnPropertyChanged();
            }
        }

        private string newCategoryName;
        public string NewCategoryName
        {
            get => newCategoryName;
            set
            {
                newCategoryName = value;
                OnPropertyChanged();
            }
        }

        // ======================
        // Commands
        // ======================
        public ICommand AddTaskCommand { get; }
        public ICommand DeleteTaskCommand { get; }
        public ICommand SelectCategoryCommand { get; }
        public ICommand AddCategoryCommand { get; }
        public ICommand ShowAddCategoryCommand { get; }
        public ICommand CloseAddCategoryCommand { get; }

        // ======================
        // Constructor
        // ======================
        public MainViewModel()
        {
            Categories = new ObservableCollection<CategoryViewModel>
            {
                new CategoryViewModel { Name = ".NET MAUI", Tasks = new() },
                new CategoryViewModel { Name = "Tutorials", Tasks = new() },
                new CategoryViewModel { Name = "Shopping", Tasks = new() }
            };

            AllTasks = new ObservableCollection<TaskItems>
            {
                new TaskItems { Id = 1, Title = "Upload Exercise Files", Category = ".NET MAUI" },
                new TaskItems { Id = 2, Title = "Plan next course", Category = ".NET MAUI" },
                new TaskItems { Id = 3, Title = "Buy groceries", Category = "Shopping" }
            };

            // Assign tasks to categories ONCE
            foreach (var task in AllTasks)
            {
                Categories.First(c => c.Name == task.Category).Tasks.Add(task);
            }

            FilteredTasks = new ObservableCollection<TaskItems>(AllTasks);

            AddTaskCommand = new Command(AddTask);
            DeleteTaskCommand = new Command<TaskItems>(DeleteTask);
            SelectCategoryCommand = new Command<string>(c => SelectedCategory = c);
            AddCategoryCommand = new Command(AddCategory);
            ShowAddCategoryCommand = new Command(() => IsAddCategoryVisible = true);
            CloseAddCategoryCommand = new Command(() => IsAddCategoryVisible = false);
        }

        // ======================
        // Add Category
        // ======================
        private void AddCategory()
        {
            if (string.IsNullOrWhiteSpace(NewCategoryName))
                return;

            Categories.Add(new CategoryViewModel
            {
                Name = NewCategoryName.Trim(),
                Tasks = new ObservableCollection<TaskItems>()
            });

            NewCategoryName = string.Empty;
            IsAddCategoryVisible = false;
        }

        // ======================
        // Add Task
        // ======================
        private async void AddTask()
        {
            string result = await Application.Current.MainPage.DisplayPromptAsync(
                "New Task", "Enter task name");

            if (string.IsNullOrWhiteSpace(result))
                return;

            var task = new TaskItems
            {
                Id = AllTasks.Count + 1,
                Title = result,
                Category = SelectedCategory ?? ".NET MAUI"
            };

            AllTasks.Add(task);
            Categories.First(c => c.Name == task.Category).Tasks.Add(task);

            FilterTasks();
        }

        // ======================
        // Delete Task
        // ======================
        private async void DeleteTask(TaskItems task)
        {
            if (task == null)
                return;

            bool confirm = await Application.Current.MainPage.DisplayAlert(
                "Delete Task",
                $"Delete '{task.Title}'?",
                "Yes",
                "No");

            if (!confirm)
                return;

            AllTasks.Remove(task);
            Categories.First(c => c.Name == task.Category).Tasks.Remove(task);

            FilterTasks();
        }

        // ======================
        // Filter Tasks
        // ======================
        private void FilterTasks()
        {
            FilteredTasks.Clear();

            foreach (var task in AllTasks.Where(t =>
                SelectedCategory == null || t.Category == SelectedCategory))
            {
                FilteredTasks.Add(task);
            }
        }
    }
}
