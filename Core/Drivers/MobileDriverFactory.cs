public class MobileDriverFactory
{
    public static AppiumDriver CreateAndroidDriver()
    {
        var options = new AppiumOptions();
        options.AddAdditionalCapability("platformName", "Android");
        options.AddAdditionalCapability("deviceName", "emulator-5554");

        return new AndroidDriver(new Uri("http://localhost:4723"), options);
    }
}
