using WorldExplorer.ViewModels;

namespace WorldExplorer.Views;

public partial class QuizPage : ContentPage
{
	QuizViewModel _viewModel;
	public QuizPage()
	{
		InitializeComponent();
		_viewModel = new();
		BindingContext = _viewModel;
	}

	//start the quiz when the page loads
    protected async override void OnAppearing()
    {
        base.OnAppearing();
		await _viewModel.StartQuiz();
    }
}