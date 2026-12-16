namespace final_Project;

public partial class OtpPage : ContentPage
{
    private const int ResendSeconds = 45;

    private readonly Entry[] _boxes;
    private IDispatcherTimer? _timer;
    private int _remaining;

    public OtpPage()
    {
        InitializeComponent();
        _boxes = new[] { Otp1, Otp2, Otp3, Otp4 };
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Otp1.Focus();
        StartCountdown();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _timer?.Stop();
    }

    // ---------- خانات الرمز ----------
    private void OnOtpTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (sender is not Entry current) return;

        // اقبل الأرقام فقط
        if (!string.IsNullOrEmpty(e.NewTextValue) && !e.NewTextValue.All(char.IsDigit))
        {
            current.Text = e.OldTextValue ?? string.Empty;
            return;
        }

        int index = Array.IndexOf(_boxes, current);

        if (!string.IsNullOrEmpty(e.NewTextValue) && index < _boxes.Length - 1)
            _boxes[index + 1].Focus();          // انتقل للخانة التالية
        else if (string.IsNullOrEmpty(e.NewTextValue) && index > 0)
            _boxes[index - 1].Focus();          // رجوع عند الحذف
    }

    private string GetCode() => string.Concat(_boxes.Select(b => b.Text ?? string.Empty));

    // ---------- العدّاد ----------
    private void StartCountdown()
    {
        _remaining = ResendSeconds;
        UpdateResendLabel();

        _timer ??= Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromSeconds(1);
        _timer.Tick -= OnTick;
        _timer.Tick += OnTick;
        _timer.Start();
    }

    private void OnTick(object? sender, EventArgs e)
    {
        _remaining--;
        if (_remaining <= 0)
            _timer?.Stop();
        UpdateResendLabel();
    }

    private void UpdateResendLabel()
    {
        if (_remaining > 0)
        {
            ResendLabel.Text = $"Resend (00:{_remaining:00})";
            ResendLabel.TextColor = Color.FromArgb("#6B6B6B");
        }
        else
        {
            ResendLabel.Text = "Resend";
            ResendLabel.TextColor = Color.FromArgb("#2E6B3F");
        }
    }

    // ---------- الأزرار ----------
    private async void OnResendTapped(object? sender, TappedEventArgs e)
    {
        if (_remaining > 0) return;

        // TODO: أعد إرسال الرمز عبر الـ API ثم ابدأ العدّاد
        foreach (var b in _boxes) b.Text = string.Empty;
        Otp1.Focus();
        StartCountdown();
        await Task.CompletedTask;
    }

    private async void OnVerifyTapped(object? sender, TappedEventArgs e)
    {
        string code = GetCode();
        if (code.Length < 4)
        {
            await DisplayAlert("Verification", "Enter the 4-digit code.", "OK");
            return;
        }

        // TODO: تحقق من الرمز (code) ثم انتقل للصفحة الرئيسية، مثال:
        // Application.Current!.Windows[0].Page = new NavigationPage(new HomePage());
    }

    private async void OnBackTapped(object? sender, TappedEventArgs e)
        => await Navigation.PopAsync();
}