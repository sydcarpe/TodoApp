using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TodoApp.Models;
using TodoApp.Services;

namespace TodoApp.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    public MainViewModel()
    {
        Items = new ObservableCollection<TodoItemViewModel>();
        Items.CollectionChanged += (_, _) => RefreshSummary();

        foreach (var item in TodoStore.Load())
        {
            if (string.IsNullOrWhiteSpace(item.Content))
                continue;

            Items.Add(CreateItem(item));
        }
    }

    public ObservableCollection<TodoItemViewModel> Items { get; }

    [ObservableProperty]
    public partial string NewItemText { get; set; } = "";

    public bool IsEmpty => Items.Count == 0;

    public string RemainingLabel
    {
        get
        {
            var remaining = Items.Count(item => !item.IsCompleted);
            return remaining switch
            {
                0 when Items.Count == 0 => "No tasks yet",
                0 => "All done",
                1 => "1 task left",
                _ => $"{remaining} tasks left"
            };
        }
    }

    [RelayCommand(CanExecute = nameof(CanAdd))]
    private void Add()
    {
        var text = NewItemText.Trim();
        if (text.Length == 0)
            return;

        Items.Add(CreateItem(new ToDoItem { Content = text }));
        NewItemText = "";
        Save();
    }

    private bool CanAdd() => !string.IsNullOrWhiteSpace(NewItemText);

    [RelayCommand(CanExecute = nameof(HasCompleted))]
    private void ClearCompleted()
    {
        for (var i = Items.Count - 1; i >= 0; i--)
        {
            if (!Items[i].IsCompleted)
                continue;

            Unwatch(Items[i]);
            Items.RemoveAt(i);
        }

        Save();
    }

    private bool HasCompleted() => Items.Any(item => item.IsCompleted);

    partial void OnNewItemTextChanged(string value) => AddCommand.NotifyCanExecuteChanged();

    private TodoItemViewModel CreateItem(ToDoItem item)
    {
        var viewModel = new TodoItemViewModel(item, RemoveItem);
        viewModel.PropertyChanged += OnItemPropertyChanged;
        return viewModel;
    }

    private void RemoveItem(TodoItemViewModel item)
    {
        Unwatch(item);
        Items.Remove(item);
        Save();
    }

    private void Unwatch(TodoItemViewModel item) =>
        item.PropertyChanged -= OnItemPropertyChanged;

    private void OnItemPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(TodoItemViewModel.IsCompleted))
            return;

        RefreshSummary();
        Save();
    }

    private void RefreshSummary()
    {
        OnPropertyChanged(nameof(RemainingLabel));
        OnPropertyChanged(nameof(IsEmpty));
        ClearCompletedCommand.NotifyCanExecuteChanged();
    }

    private void Save() => TodoStore.Save(Items.Select(item => item.ToModel()));
}
