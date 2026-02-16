public class LoginPage : BasePage
{
    private By username = By.Id("username");
    private By password = By.Id("password");
    private By loginBtn = By.Id("login");

    public LoginPage(IWebDriver driver) : base(driver) {}

    public void Login(string user, string pass)
    {
        Type(username, user);
        Type(password, pass);
        Click(loginBtn);
    }
}
