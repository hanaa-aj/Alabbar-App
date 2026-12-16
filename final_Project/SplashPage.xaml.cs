

namespace final_Project;

public partial class SplashPage : ContentPage
{
	public SplashPage()
	{
		InitializeComponent();
	}


    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // ظهور الشعار تدريجياً مع تكبير بسيط
        await Task.WhenAll(
            Logo.FadeTo(1, 800, Easing.CubicOut),
            Logo.ScaleTo(1, 800, Easing.CubicOut));

        // مدة البقاء على الشاشة
        await Task.Delay(1700);

        // اختفاء ناعم قبل الانتقال
        await Logo.FadeTo(0, 300);

        // الانتقال تلقائياً للصفحة التالية (بدون إمكانية الرجوع للسبلاش)
        if (Application.Current?.Windows.Count > 0)
        {
            Application.Current.Windows[0].Page =
                new NavigationPage(new IntroPage1());
        }
    }
}