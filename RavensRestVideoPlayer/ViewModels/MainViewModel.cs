using CommunityToolkit.Mvvm.ComponentModel;

namespace RavensRestVideoPlayer.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private const string DATE_START = "Release Date: ";

    [ObservableProperty]
    public partial string Greeting { get; set; } = "Welcome to Avalonia!";
    [ObservableProperty]
    public partial string Title { get; set; } = "Untitled";
    [ObservableProperty]
    public partial string Date { get; set; } = "00/00/0000";
    [ObservableProperty]
    public partial string Description { get; set; } = "Untitled";

    public void setTitle(string title)
    {
        this.Title = title;
    }

    public void setDate(string date)
    {
        this.Date = $"{DATE_START}{date}";
    }

    public void setDescription(string description)
    {
        this.Description = description;
    }

}
