public class WebDriverFactory
{
    public static IWebDriver CreateDriver(string browser)
    {
        return browser.ToLower() switch
        {
            "chrome" => new ChromeDriver(),
            "edge" => new EdgeDriver(),
            _ => throw new ArgumentException("Browser not supported")
        };
    }
}
