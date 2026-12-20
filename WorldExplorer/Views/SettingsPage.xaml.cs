using WorldExplorer.Models;
using WorldExplorer.Services;
using WorldExplorer.ViewModels;

namespace WorldExplorer.Views;

public partial class SettingsPage : ContentPage
{
    public SettingsViewModel _viewModel;
	public SettingsPage()
	{
        //loading in the defaults and setting the binding context
		InitializeComponent();
        _viewModel = new();
        BindingContext = _viewModel;
        ThemePicker.SelectedIndex = ThemePicker.Items.IndexOf(_viewModel.Theme);
        RegionPicker.SelectedIndex = RegionPicker.Items.IndexOf(_viewModel.DefaultRegion);
        SortPicker.SelectedIndex = SortPicker.Items.IndexOf(_viewModel.DefaultSort);
        QuizStepper.Value = _viewModel.QuizLength;
	}

    private void ThemePicker_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ThemePicker.SelectedIndex < 0) return;
        _viewModel.Theme = ThemePicker.Items[ThemePicker.SelectedIndex];
    }

    private void RegionPicker_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (RegionPicker.SelectedIndex < 0) return;
        _viewModel.DefaultRegion = RegionPicker.Items[RegionPicker.SelectedIndex];
    }

    private void SortPicker_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (SortPicker.SelectedIndex < 0) return;
        _viewModel.DefaultSort = SortPicker.Items[SortPicker.SelectedIndex];
    }

    private void QuizStepper_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        _viewModel.QuizLength = (int)e.NewValue;
    }
}