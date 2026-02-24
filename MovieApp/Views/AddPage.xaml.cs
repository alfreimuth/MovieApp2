using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MovieApp.Models;

namespace MovieApp.Views;

public partial class AddPage : ContentPage
{
    public AddPage()
    {
        InitializeComponent();
    }

    private void AddMovie_OnClicked(object sender, EventArgs e)
    {
        var movie = new Movie();
        movie.MovieName = txtTitle.Text;
        movie.MovieRating = txtRating.Text;
        
        App.MovieList.Add(movie);
    }
}