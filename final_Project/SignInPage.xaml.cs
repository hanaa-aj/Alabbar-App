namespace final_Project;

public partial class SignInPage : ContentPage
{
	public SignInPage()
	{
		InitializeComponent();
	}
    private async void OnSignInTapped(object? sender, TappedEventArgs e)
    {
        string email = EmailEntry.Text?.Trim() ?? "";
        string password = PasswordEntry.Text ?? "";

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            await DisplayAlert("Sign In", "Enter your email and password.", "OK");
            return;
        }

        // TODO: تحقق من البيانات (قاعدة بيانات أو API) ثم انتقل لصفحة OTP أو الرئيسية:
        // await Navigation.PushAsync(new OtpPage());
    }

    private async void OnForgotTapped(object? sender, TappedEventArgs e)
    {
        // TODO: await Navigation.PushAsync(new ForgotPasswordPage());
        await Task.CompletedTask;
    }

    private async void OnGoogleTapped(object? sender, TappedEventArgs e)
        => await DisplayAlert("Google", "Google sign-in is not connected yet.", "OK");

    private async void OnFacebookTapped(object? sender, TappedEventArgs e)
        => await DisplayAlert("Facebook", "Facebook sign-in is not connected yet.", "OK");
    private async void OnBackTapped(object? sender, TappedEventArgs e)
        => await Navigation.PopAsync();

}
