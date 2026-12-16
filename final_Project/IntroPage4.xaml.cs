namespace final_Project;

public partial class IntroPage4 : ContentPage
{
	public IntroPage4()
	{
		InitializeComponent();
	}
    private async void OnGetStartedTapped(object? sender, TappedEventArgs e)
    {
        await Navigation.PushAsync(new WelcomePage());
        await Task.CompletedTask;
    }
}