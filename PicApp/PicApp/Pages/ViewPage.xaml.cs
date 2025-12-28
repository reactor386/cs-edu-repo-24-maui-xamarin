//-
using PicApp.Models;


namespace PicApp.Pages;

public partial class ViewPage : ContentPage
{
    public PicItem? PictureItem { get; set; }


	public ViewPage()
	{
		InitializeComponent();

        PictureDate.IsVisible = PictureItem is not null;
        PictureDescription.IsVisible = PictureItem is not null;
	}


	public ViewPage(PicItem? picItem)
	{
        if (picItem is not null)
        {
            PictureItem = picItem;

            BindingContext = this;
        }

		InitializeComponent();

        PictureDate.IsVisible = PictureItem is not null;
        PictureDescription.IsVisible = PictureItem is not null;
	}
}
