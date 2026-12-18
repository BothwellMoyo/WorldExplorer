using WorldExplorer.Models;

namespace WorldExplorer.Views;

public partial class DetailPage : ContentPage
{
	public DetailPage(Country country)//country data coming from mainpage.cs
	{
		InitializeComponent();
		BindingContext = country;
	}

}