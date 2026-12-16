namespace final_Project;

public partial class SignUpPage : ContentPage
{
    public SignUpPage()
    {
        InitializeComponent();
    }

    // ---------- إظهار/إخفاء كلمة المرور ----------
    private void OnTogglePassword(object? sender, TappedEventArgs e)
    {
        PasswordEntry.IsPassword = !PasswordEntry.IsPassword;
        PasswordEye.Source = PasswordEntry.IsPassword ? "eyeoff_icon.png" : "eye_icon.png";
    }

    private void OnToggleConfirm(object? sender, TappedEventArgs e)
    {
        ConfirmEntry.IsPassword = !ConfirmEntry.IsPassword;
        ConfirmEye.Source = ConfirmEntry.IsPassword ? "eyeoff_icon.png" : "eye_icon.png";
    }

    // ---------- إنشاء الحساب ----------
    private async void OnSignUpTapped(object? sender, TappedEventArgs e)
    {
        string name = NameEntry.Text?.Trim() ?? "";
        string email = EmailEntry.Text?.Trim() ?? "";
        string password = PasswordEntry.Text ?? "";
        string confirm = ConfirmEntry.Text ?? "";

        if (string.IsNullOrWhiteSpace(name))
        {
            await DisplayAlert("Sign Up", "Enter your name.", "OK");
            return;
        }
        if (!email.Contains('@') || !email.Contains('.'))
        {
            await DisplayAlert("Sign Up", "Enter a valid email.", "OK");
            return;
        }
        if (password.Length < 6)
        {
            await DisplayAlert("Sign Up", "Your password must be at least 6 characters.", "OK");
            return;
        }
        if (password != confirm)
        {
            await DisplayAlert("Sign Up", "Passwords don't match.", "OK");
            return;
        }

        // TODO: احفظ المستخدم (قاعدة بيانات أو API) ثم افتح صفحة التحقق
        await Navigation.PushAsync(new OtpPage());
    }

    private async void OnLoginTapped(object? sender, TappedEventArgs e)
        => await Navigation.PushAsync(new SignInPage());

    private async void OnBackTapped(object? sender, TappedEventArgs e)
        => await Navigation.PopAsync();

    private async void OnGoogleTapped(object? sender, TappedEventArgs e)
        => await DisplayAlert("Google", "Google sign-up is not connected yet.", "OK");

    private async void OnFacebookTapped(object? sender, TappedEventArgs e)
        => await DisplayAlert("Facebook", "Facebook sign-up is not connected yet.", "OK");
}