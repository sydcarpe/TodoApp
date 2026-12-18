using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TodoApp.Models;

namespace TodoApp.ViewModels;

public partial class TodoItemViewModel : ViewModelBase
{
    private readonly Action<TodoItemViewModel> _remove;

    public TodoItemViewModel(ToDoItem item, Action<TodoItemViewModel> remove)
    {
        _remove = remove;
        Content = item.Content;
        IsCompleted = item.IsCompleted;
    }

    [ObservableProperty]
    public partial string Content { get; set; }

    [ObservableProperty]
    public partial bool IsCompleted { get; set; }

    [RelayCommand]
    private void Remove() => _remove(this);

    public ToDoItem ToModel() => new()
    {
        Content = Content,
        IsCompleted = IsCompleted
    };
}
