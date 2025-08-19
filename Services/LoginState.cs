using JugueteriaMilaApp.Models;

namespace JugueteriaMilaApp.Services;

public class LoginState
{
    public bool IsAuthenticated => CurrentUser is not null;
    public Usuario? CurrentUser { get; private set; }
    public event Action? OnChange;

    public void SignIn(Usuario u) { CurrentUser = u; OnChange?.Invoke(); }
    public void SignOut() { CurrentUser = null; OnChange?.Invoke(); }
}
