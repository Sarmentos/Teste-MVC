using TwTodoList.Models;

namespace TwTodoList.ViewModels;

public class DetailsTodoListViewModel
{
    public Todo Todo { get; set; } = null!;

    public string PageTitle { get; set; } = string.Empty;
    
}