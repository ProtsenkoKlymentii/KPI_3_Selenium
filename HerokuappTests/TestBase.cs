using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

// Тести запускаються по черзі, щоб одночасно було відкрито лише одне вікно браузера.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace HerokuappTests
{
    /// <summary>
    /// Базовий клас для всіх тестів: перед кожним тестом відкриває новий Chrome,
    /// після тесту закриває його. Містить спільні допоміжні методи.
    /// </summary>
    public abstract class TestBase : IDisposable
    {
        protected const string BaseUrl = "https://the-internet.herokuapp.com";

        protected readonly ChromeDriver Driver;
        protected readonly WebDriverWait Wait;

        /// <summary>
        /// Налаштовує та запускає Chrome. Драйвер браузера Selenium Manager
        /// завантажує автоматично. Щоб запустити без вікна, задайте змінну середовища HEADLESS=1.
        /// </summary>
        protected TestBase()
        {
            var options = new ChromeOptions();
            if (Environment.GetEnvironmentVariable("HEADLESS") == "1")
                options.AddArgument("--headless=new");
            options.AddArgument("--window-size=1280,900");
            options.AddUserProfilePreference("profile.default_content_setting_values.geolocation", 1);

            Driver = new ChromeDriver(options);
            Wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
        }

        /// <summary>
        /// Відкриває сторінку сайту за відносною адресою, наприклад "/checkboxes".
        /// </summary>
        protected void Open(string path) => Driver.Navigate().GoToUrl(BaseUrl + path);

        /// <summary>
        /// Виконує JavaScript на сторінці та повертає результат.
        /// </summary>
        protected object? Js(string script, params object[] args) =>
            ((IJavaScriptExecutor)Driver).ExecuteScript(script, args);

        /// <summary>
        /// Зберігає скріншот поточного стану сторінки у папку Screenshots
        /// (поруч із зібраними тестами: bin/Debug/net9.0/Screenshots).
        /// </summary>
        protected void TakeScreenshot(string name)
        {
            var dir = Path.Combine(AppContext.BaseDirectory, "Screenshots");
            Directory.CreateDirectory(dir);
            Driver.GetScreenshot().SaveAsFile(Path.Combine(dir, name + ".png"));
        }

        /// <summary>
        /// Закриває браузер після кожного тесту.
        /// </summary>
        public void Dispose()
        {
            Driver.Quit();
            GC.SuppressFinalize(this);
        }
    }
}
