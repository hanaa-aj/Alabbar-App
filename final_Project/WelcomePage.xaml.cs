namespace final_Project;

public partial class WelcomePage : ContentPage
{
    public WelcomePage()
    {
        InitializeComponent();
    }
    private async void OnSignInTapped(object? sender, TappedEventArgs e)
    {
        await Navigation.PushAsync(new SignInPage()); // أو اسم صفحة تسجيل الدخول لديكِ
    }

    private async void OnSignUpTapped(object? sender, TappedEventArgs e)
    {
        await Navigation.PushAsync(new SignUpPage()); // أو اسم صفحة إنشاء الحساب لديكِ
    }
}