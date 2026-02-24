using MovieApp.Models;
using MovieApp.Views;
using MovieApp.Models;

namespace MovieApp;

public partial class App : Application
{
	public static List<Movie> MovieList;
	
	public App()
	{
		InitializeComponent();
		
		MovieList = new List<Movie>();

		var tb = new TabbedPage();
		tb.Children.Add(new AddPage(){Title = "Add", IconImageSource = "add_tab"});
		tb.Children.Add(new ListPage(){Title = "List", IconImageSource = "list_tab"});

		MainPage = tb;
	}
}
