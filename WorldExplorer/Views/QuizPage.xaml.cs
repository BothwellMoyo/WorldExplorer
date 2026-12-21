using WorldExplorer.ViewModels;

namespace WorldExplorer.Views;

public partial class QuizPage : ContentPage
{
	private QuizViewModel _viewModel;
	private bool _hasStarted;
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
		await EnsureQuizStartedAsync();
    }
	
	//making sure quiz started when page loads
	public async Task EnsureQuizStartedAsync()
	{
		if (_hasStarted)
			return;
		_hasStarted = true;
		//start the quiz
		await _viewModel.StartQuiz();
	}
    
}