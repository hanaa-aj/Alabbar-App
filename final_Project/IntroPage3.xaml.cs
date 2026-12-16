namespace final_Project;

public partial class IntroPage3 : ContentPage
{
	public IntroPage3()
	{
		InitializeComponent();
	}
    private async void OnBackTapped(object? sender, TappedEventArgs e)
           => await Navigation.PopAsync();

    private async void OnSkipTapped(object? sender, TappedEventArgs e)
        => await Navigation.PushAsync(new SplashPage()); // أو أي صفحة تريدها

    private async void OnNextTapped(object? sender, TappedEventArgs e)
        => await Navigation.PushAsync(new IntroPage4()); // بدّلها بالصفحة الثالثة (Plan) لاحقاً
}