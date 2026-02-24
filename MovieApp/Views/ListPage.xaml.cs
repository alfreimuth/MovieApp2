using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieApp.Views;

public partial class ListPage : ContentPage
{
    public ListPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        var dt = new DataTemplate(typeof(TextCell));
        dt.SetBinding(TextCell.TextProperty, "MovieName");
        
        dt.SetBinding(TextCell.DetailProperty, "MovieRating");

        lstMovies.ItemTemplate = dt;
        lstMovies.ItemsSource = App.MovieList;
    }
}