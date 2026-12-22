using WorldExplorer.Models;
using WorldExplorer.Services;

namespace WorldExplorer.Views;

public partial class SideBarPage : ContentPage
{
    //tracks whether the left side bar column is open or closed
    private bool _isSideBarOpen = true;
    //makes sure initial async load of onAppearing does not reload repeatedly
    private bool _hasLoadedMain;
    //reading app settings with the custome image
    private readonly StorageService _storage = new();
    //page instances to navigate to these pages
    private readonly MainPage _mainPage = new();
    private readonly QuizPage _quizPage = new();
    private readonly ComparePage _comparePage = new();
    private readonly SettingsPage _settingsPage = new();
    public SideBarPage()
	{
        InitializeComponent();
        //listening for country taps from main page since pages are swapped inside pagehost
        _mainPage.CountrySelected += OnCountrySelected;
        //loads in avatar and show in main page before it loads
        LoadSidebarAvatar();
        ShowPage(_mainPage, "Main Page");

        //start collapsed on phone screens so the page gets the full width
        if (DeviceInfo.Idiom == DeviceIdiom.Phone)
        {
            _isSideBarOpen = false;
            //make the grid 0
            BaseGrid.ColumnDefinitions[0].Width = new GridLength(0);
            SidebarPanel.IsVisible = false;
            OpenSideBarBtn.IsVisible = true;
        }
	}
    //swaps detailpage into host area for the chosen country
    private void OnCountrySelected(Country country)
    {
        DetailPage detailPage = new DetailPage(country);
        ShowPage(detailPage, country.DisplayName ?? "Details");
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        //only triggers main page startup data on the first appearance
        if (!_hasLoadedMain)
        {
            _hasLoadedMain = true;
            try
            {
                await _mainPage.EnsureLoadedAsync();
            }
            catch(Exception e)
            {
                await DisplayAlertAsync("Error",e.Message,"ok");
            }
            
        }
        //refresh the avatar in case settings changed
        LoadSidebarAvatar();
    }

    //loads the users custom avatar from the app storage or clears it if missing
    private void LoadSidebarAvatar()
    {
        AppSettings settings = _storage.LoadSettings();
        if (!string.IsNullOrEmpty(settings.CustomImagePath))
        {
            //combine the custome image file name with the app data folder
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

    //collapses or opens the side bar column and swaps visibility with the side bar and menu button
    private void ToggleSideBar_Clicked(object sender, EventArgs e)
    {
        _isSideBarOpen = !_isSideBarOpen;
        //if _isSideBarOpen then Make grind length 220 otherwise make it 0
        BaseGrid.ColumnDefinitions[0].Width = _isSideBarOpen ? new GridLength(180) : new GridLength(0);
        SidebarPanel.IsVisible = _isSideBarOpen;
        OpenSideBarBtn.IsVisible = !_isSideBarOpen;
    }

    //swaps the target page's UI content and binding context into the page host and update the header
    //also changes the background color of the current page
    private void ShowPage(ContentPage page, string title, Button? activeBtn = null)
    {
        //shows the page currently on inside the side bar
        PageTitleLbl.Text = title;
        PageHost.Content = page.Content;
        PageHost.BindingContext = page.BindingContext;
        //recheck settings on navigation so avatar edits from settings page show up right away
        LoadSidebarAvatar();

        if (activeBtn != null)
        {
            UpdateNavSelection(activeBtn);
            //auto close the side bar when a page is opened
            if (DeviceInfo.Idiom == DeviceIdiom.Phone && _isSideBarOpen)
            {
                _isSideBarOpen = false;
                BaseGrid.ColumnDefinitions[0].Width = new GridLength(0);
                SidebarPanel.IsVisible = false;
                OpenSideBarBtn.IsVisible = true;
            }
        }
    }

    private void MainPage_Clicked(object sender, EventArgs e)
    {
        ShowPage(_mainPage, "Main Page",MainPageBtn);
    }

    private async void QuizPage_Clicked(object sender, EventArgs e)
    {
        ShowPage(_quizPage, "Quiz",QuizPageBtn);
        //hosted content pages dont always fire OnAppearing so we start the quiz jere
        try
        {
            await _quizPage.EnsureQuizStartedAsync();
        }
        catch(Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Quiz start failed: {ex.Message}");
        }
    }

    private async void ComparePage_Clicked(object sender, EventArgs e)
    {
        ShowPage(_comparePage, "Compare",ComparePageBtn);
        try
        {
            await _comparePage.EnsureComparePageLoads();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Compare load failed: {ex.Message}");
        }
    }

    //exposed so side bar can trigger initial loading when OnAppearing is skipped
    private void SettingsPage_Clicked(object sender, EventArgs e)
    {
        ShowPage(_settingsPage, "Settings",SettingsPageBtn);
    }

    //highlighting the active page
    private void UpdateNavSelection(Button activeButton)
    {
        Button[] navButtons = [MainPageBtn, QuizPageBtn, ComparePageBtn];
        foreach (Button btn in navButtons)
        {
            if (btn == activeButton)
            {
                btn.Style = (Style)Resources["ActiveNavButton"];
            }
            else btn.Style = (Style)Resources["NavButtonStyle"];
        }
    }
}