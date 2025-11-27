// inside your SetUp/OneTimeSetUp method in BaseTest
var remoteUrl = Environment.GetEnvironmentVariable("SELENIUM_REMOTE_URL");
if (!string.IsNullOrEmpty(remoteUrl))
{
    var options = new OpenQA.Selenium.Chrome.ChromeOptions();
    options.AddArgument("--no-sandbox");
    options.AcceptInsecureCertificates = true;
    driver = new OpenQA.Selenium.Remote.RemoteWebDriver(new Uri(remoteUrl), options.ToCapabilities(), TimeSpan.FromSeconds(60));
}
else
{
    var options = new OpenQA.Selenium.Chrome.ChromeOptions();
    options.AddArgument("--headless=new");
    options.AddArgument("--disable-gpu");
    options.AddArgument("--no-sandbox");
    driver = new OpenQA.Selenium.Chrome.ChromeDriver(options);
}