namespace VideoHub.Pages;

public partial class AuthPage : ContentPage
{
    private bool _registerMode;

    public AuthPage() => InitializeComponent();

    private void OnToggle(object? sender, EventArgs e)
    {
        _registerMode = !_registerMode;
        ConfirmEntry.IsVisible = _registerMode;
        ErrorLabel.IsVisible = false;
        SubtitleLabel.Text = _registerMode ? "Создайте аккаунт" : "Войдите в аккаунт";
        SubmitButton.Text = _registerMode ? "Зарегистрироваться" : "Войти";
        ToggleButton.Text = _registerMode ? "Уже есть аккаунт? Войти" : "Нет аккаунта? Зарегистрироваться";
    }

    private async void OnSubmit(object? sender, EventArgs e)
    {
        if (!SubmitButton.IsEnabled) return;
        SubmitButton.IsEnabled = false;
        ErrorLabel.IsVisible = false;

        var user = UserEntry.Text;
        var pass = PassEntry.Text;
        var confirm = ConfirmEntry.Text;
        var register = _registerMode;
        var auth = Session.Current.Auth;

        try
        {
            // Хэширование пароля — тяжёлая операция, уводим с UI-потока.
            var result = await Task.Run(() => register ? auth.Register(user, pass, confirm) : auth.Login(user, pass));

            if (!result.Ok)
            {
                ErrorLabel.Text = result.Error;
                ErrorLabel.IsVisible = true;
                return;
            }

            Session.Current.SignIn(result.User!);
            Application.Current!.Windows[0].Page = new NavigationPage(new HomePage())
            {
                BarBackgroundColor = Color.FromArgb("#12121A"),
                BarTextColor = Colors.White
            };
        }
        finally
        {
            SubmitButton.IsEnabled = true;
        }
    }
}
