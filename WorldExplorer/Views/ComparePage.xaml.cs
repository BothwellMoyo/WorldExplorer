using WorldExplorer.ViewModels;

namespace WorldExplorer.Views;

public partial class ComparePage : ContentPage
{
    CompareViewModel _viewModel;
    private bool _isInitialized;
	public ComparePage()
	{
		InitializeComponent();
        _viewModel = new CompareViewModel();
        BindingContext = _viewModel;
	}

    //loading the countries when page appears
    protected async override void OnAppearing()
    {
        base.OnAppearing();
        await EnsureComparePageLoads();
    }

    private void PickerA_SelectedIndexChanged(object sender, EventArgs e)
    {
        _viewModel.ChooseA(PickerA.SelectedIndex);
    }

    private void PickerB_SelectedIndexChanged(object sender, EventArgs e)
    {
        _viewModel.ChooseB(PickerB.SelectedIndex);
    }
    public async Task EnsureComparePageLoads()
    {
        if (_isInitialized) return;
        _isInitialized = true;
        await _viewModel.LoadAsync();
    }
}