using WorldExplorer.Models;
using WorldExplorer.Services;

namespace WorldExplorer.Views;

public partial class SideBarPage : ContentPage
{
    private bool _isSideBarOpen = true;
    private bool _hasLoadedMain;
    private readonly StorageService _storage = new();
    private readonly MainPage _mainPage = new();
    private readonly QuizPage _quizPage = new();
    private readonly ComparePage _comparePage = new();
    private readonly SettingsPage _settingsPage = new();
    public SideBarPage()
	{
        InitializeComponent();
        //loads in avatar
        LoadSidebarAvatar();
        ShowPage(_mainPage, "Main Page");
	}
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (!_hasLoadedMain)
        {
            _hasLoadedMain = true;
            try
            {
                await _mainPage.EnsureLoadedAsync();
            }
            catch(Exception e)
            {
                await DisplayAlertAsync("Error","ok","ok");
            }
            LoadSidebarAvatar();
        }
    }

    private void LoadSidebarAvatar()
    {
        AppSettings settings = _storage.LoadSettings();
        if (!string.IsNullOrEmpty(settings.CustomImagePath))
        {
            string path = Path.Combine(FileSystem.AppDataDirectory, settings.CustomImagePath);
            if (File.Exists(path))
            {
                SidebarAvatar.Source = ImageSource.FromFile(path);
            }
            else
            {
                SidebarAvatar.Source = null;
            }
        }
        else
        {
            SidebarAvatar.Source = null;
        }
    }

    private void ToggleSideBar_Clicked(object sender, EventArgs e)
    {
        _isSideBarOpen = !_isSideBarOpen;
        BaseGrid.ColumnDefinitions[0].Width = _isSideBarOpen ? new GridLength(220) : new GridLength(0);
        SidebarPanel.IsVisible = _isSideBarOpen;
        OpenSideBarBtn.IsVisible = !_isSideBarOpen;
    }

    private void ShowPage(ContentPage page, string title)
    {
        //shows the page currently on inside the side bar
        PageTitleLbl.Text = title;
        PageHost.Content = page.Content;
        PageHost.BindingContext = page.BindingContext;
        LoadSidebarAvatar();
    }

    private void MainPage_Clicked(object sender, EventArgs e)
    {
        ShowPage(_mainPage, "Main Page");
    }

    private void QuizPage_Clicked(object sender, EventArgs e)
    {
        ShowPage(_quizPage, "Quiz");
    }

    private void ComparePage_Clicked(object sender, EventArgs e)
    {
        ShowPage(_comparePage, "Compare");
    }

    private void SettingsPage_Clicked(object sender, EventArgs e)
    {
        ShowPage(_settingsPage, "Settings");
    }
}