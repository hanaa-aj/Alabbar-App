namespace final_Project;

public partial class IntroPage1 : ContentPage
{
	public IntroPage1()
	{
        InitializeComponent();
	}

    private async void OnBackTapped(object? sender, TappedEventArgs e)
        => await Navigation.PopAsync();

    private async void OnSkipTapped(object? sender, TappedEventArgs e)
        => await Navigation.PushAsync(new SplashPage()); 

    private async void OnNextTapped(object? sender, TappedEventArgs e)
        => await Navigation.PushAsync(new IntroPage2()); 
}