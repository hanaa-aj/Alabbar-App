namespace final_Project;

public partial class IntroPage2 : ContentPage
{
	public IntroPage2()
	{
		InitializeComponent();
	}


    private async void OnBackTapped(object? sender, TappedEventArgs e)
        => await Navigation.PopAsync();

    private async void OnSkipTapped(object? sender, TappedEventArgs e)
        => await Navigation.PushAsync(new SplashPage()); // أو أي صفحة تريدها

    private async void OnNextTapped(object? sender, TappedEventArgs e)
        => await Navigation.PushAsync(new IntroPage3()); // بدّلها بالصفحة الثالثة (Plan) لاحقاً
}