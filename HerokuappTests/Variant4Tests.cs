using System.Globalization;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace HerokuappTests
{
    public class Variant4Tests : TestBase
    {
        /// <summary>
        /// Сторінка 1 — Add/Remove Elements.
        /// Кроки: тричі натиснути "Add Element", потім один раз натиснути "Delete".
        /// Очікування: після додавання з'являються 3 кнопки "Delete", після видалення лишається 2.
        /// </summary>
        [Fact]
        public void Test01_AddRemoveElements_AddsAndDeletesButtons()
        {
            Open("/add_remove_elements/");
            var addButton = Driver.FindElement(By.XPath("//button[text()='Add Element']"));

            for (int i = 0; i < 3; i++)
                addButton.Click();

            var deleteButtons = Driver.FindElements(By.CssSelector("#elements .added-manually"));
            Assert.Equal(3, deleteButtons.Count);
            Assert.All(deleteButtons, b => Assert.Equal("Delete", b.Text));

            deleteButtons[0].Click();

            Assert.Equal(2, Driver.FindElements(By.CssSelector("#elements .added-manually")).Count);
            TakeScreenshot("01_AddRemoveElements");
        }

        /// <summary>
        /// Сторінка 2 — Checkboxes.
        /// Кроки: перевірити початковий стан двох чекбоксів, клікнути по кожному.
        /// Очікування: спочатку 1-й не вибраний, 2-й вибраний; після кліків стани міняються на протилежні.
        /// </summary>
        [Fact]
        public void Test02_Checkboxes_ClickTogglesState()
        {
            Open("/checkboxes");
            var boxes = Driver.FindElements(By.CssSelector("#checkboxes input[type='checkbox']"));

            Assert.Equal(2, boxes.Count);
            Assert.False(boxes[0].Selected);
            Assert.True(boxes[1].Selected);

            boxes[0].Click();
            boxes[1].Click();

            Assert.True(boxes[0].Selected);
            Assert.False(boxes[1].Selected);
            TakeScreenshot("02_Checkboxes");
        }

        /// <summary>
        /// Сторінка 3 — Dropdown.
        /// Кроки: перевірити значення за замовчуванням, вибрати "Option 2".
        /// Очікування: спочатку вибрано "Please select an option"; список має 3 пункти;
        /// після вибору — "Option 2" зі значенням "2".
        /// </summary>
        [Fact]
        public void Test03_Dropdown_SelectsOption()
        {
            Open("/dropdown");
            var dropdown = new SelectElement(Driver.FindElement(By.Id("dropdown")));

            Assert.Equal("Please select an option", dropdown.SelectedOption.Text);
            Assert.Equal(3, dropdown.Options.Count);

            dropdown.SelectByText("Option 2");

            Assert.Equal("Option 2", dropdown.SelectedOption.Text);
            Assert.Equal("2", dropdown.SelectedOption.GetDomProperty("value"));
            TakeScreenshot("03_Dropdown");
        }

        /// <summary>
        /// Сторінка 4 — Inputs.
        /// Кроки: ввести в числове поле літери, потім число 42 і натиснути стрілку вгору.
        /// Очікування: літери не вводяться (поле порожнє); після 42 і стрілки вгору значення 43.
        /// </summary>
        [Fact]
        public void Test04_Inputs_AcceptsOnlyNumbersAndArrowIncrements()
        {
            Open("/inputs");
            var input = Driver.FindElement(By.CssSelector("input[type='number']"));

            input.SendKeys("abc");
            Assert.Equal("", input.GetDomProperty("value"));

            input.SendKeys("42");
            Assert.Equal("42", input.GetDomProperty("value"));

            input.SendKeys(Keys.ArrowUp);
            Assert.Equal("43", input.GetDomProperty("value"));
            TakeScreenshot("04_Inputs");
        }

        /// <summary>
        /// Сторінка 5 — Status Codes.
        /// Кроки: перевірити, що є посилання 200, 301, 404, 500; перейти за посиланням "404".
        /// Очікування: відкривається /status_codes/404 з текстом "This page returned a 404 status code."
        /// </summary>
        [Fact]
        public void Test05_StatusCodes_OpensPageFor404()
        {
            Open("/status_codes");
            var codes = Driver.FindElements(By.CssSelector(".example ul li a")).Select(a => a.Text).ToArray();
            Assert.Equal(new[] { "200", "301", "404", "500" }, codes);

            Driver.FindElement(By.LinkText("404")).Click();

            Wait.Until(d => d.Url.EndsWith("/status_codes/404"));
            Assert.Contains("This page returned a 404 status code.",
                Driver.FindElement(By.CssSelector(".example p")).Text);
            TakeScreenshot("05_StatusCodes");
        }

        /// <summary>
        /// Сторінка 6 — Drag and Drop.
        /// Кроки: перетягнути блок A на місце блоку B.
        /// Очікування: блоки міняються місцями — у лівому стовпці "B", у правому "A".
        /// Примітка: сторінка використовує HTML5 drag-and-drop, який не підтримується класом Actions
        /// у ChromeDriver, тому події перетягування генеруються через JavaScript.
        /// </summary>
        [Fact]
        public void Test06_DragAndDrop_SwapsColumns()
        {
            Open("/drag_and_drop");
            var columnA = Driver.FindElement(By.Id("column-a"));
            var columnB = Driver.FindElement(By.Id("column-b"));
            Assert.Equal("A", columnA.FindElement(By.TagName("header")).Text);
            Assert.Equal("B", columnB.FindElement(By.TagName("header")).Text);

            Js(@"
                const src = arguments[0], dst = arguments[1];
                const dt = new DataTransfer();
                const fire = (el, type) => el.dispatchEvent(
                    new DragEvent(type, { dataTransfer: dt, bubbles: true, cancelable: true }));
                fire(src, 'dragstart');
                fire(dst, 'dragenter');
                fire(dst, 'dragover');
                fire(dst, 'drop');
                fire(src, 'dragend');", columnA, columnB);

            Assert.Equal("B", Driver.FindElement(By.CssSelector("#column-a header")).Text);
            Assert.Equal("A", Driver.FindElement(By.CssSelector("#column-b header")).Text);
            TakeScreenshot("06_DragAndDrop");
        }

        /// <summary>
        /// Сторінка 7 — Shifting Content.
        /// Кроки: відкрити "Example 1: Menu Element" у режимі випадкового зсуву (?mode=random).
        /// Очікування: меню містить 5 пунктів у правильному порядку, і всі вони видимі,
        /// навіть коли пункт "Gallery" зсунутий.
        /// </summary>
        [Fact]
        public void Test07_ShiftingContent_MenuItemsStayVisible()
        {
            Open("/shifting_content");
            Driver.FindElement(By.LinkText("Example 1: Menu Element")).Click();
            Wait.Until(d => d.Url.Contains("/shifting_content/menu"));

            Open("/shifting_content/menu?mode=random");
            var items = Driver.FindElements(By.CssSelector(".example ul li a"));

            Assert.Equal(new[] { "Home", "About", "Contact Us", "Portfolio", "Gallery" },
                items.Select(i => i.Text).ToArray());
            Assert.All(items, i => Assert.True(i.Displayed));
            TakeScreenshot("07_ShiftingContent");
        }

        /// <summary>
        /// Сторінка 8 — Geolocation.
        /// Кроки: підмінити геолокацію браузера на координати Києва (50.4501, 30.5234),
        /// натиснути "Where am I?".
        /// Очікування: на сторінці з'являються саме ці широта й довгота та посилання "See it on Google".
        /// </summary>
        [Fact]
        public void Test08_Geolocation_ShowsEmulatedCoordinates()
        {
            const double lat = 50.4501, lon = 30.5234;
            Driver.ExecuteCdpCommand("Browser.grantPermissions", new Dictionary<string, object>
            {
                ["origin"] = BaseUrl,
                ["permissions"] = new[] { "geolocation" }
            });
            Driver.ExecuteCdpCommand("Emulation.setGeolocationOverride", new Dictionary<string, object>
            {
                ["latitude"] = lat,
                ["longitude"] = lon,
                ["accuracy"] = 1
            });

            Open("/geolocation");
            Driver.FindElement(By.XPath("//button[text()='Where am I?']")).Click();

            var latValue = Wait.Until(d => d.FindElement(By.Id("lat-value")));
            var lonValue = Driver.FindElement(By.Id("long-value"));
            Assert.Equal(lat, double.Parse(latValue.Text, CultureInfo.InvariantCulture), 4);
            Assert.Equal(lon, double.Parse(lonValue.Text, CultureInfo.InvariantCulture), 4);
            Assert.Equal("See it on Google", Driver.FindElement(By.CssSelector("#map-link a")).Text);
            TakeScreenshot("08_Geolocation");
        }

        /// <summary>
        /// Сторінка 9 — JavaScript Errors.
        /// Кроки: відкрити сторінку, перевірити текст, повторно викликати функцію loadError(),
        /// яку сторінка запускає в onload, і перехопити помилку.
        /// Очікування: сторінка повідомляє про помилку в onload, а виклик loadError()
        /// кидає TypeError із згадкою про властивість "xyz".
        /// </summary>
        [Fact]
        public void Test09_JavaScriptError_OnloadFunctionThrows()
        {
            Open("/javascript_error");
            Assert.Contains("This page has a JavaScript error in the onload event",
                Driver.FindElement(By.TagName("body")).Text);

            var error = Js(@"
                try { loadError(); return null; }
                catch (e) { return e.name + ': ' + e.message; }") as string;

            Assert.NotNull(error);
            Assert.StartsWith("TypeError", error);
            Assert.Contains("xyz", error);
            TakeScreenshot("09_JavaScriptError");
        }

        /// <summary>
        /// Сторінка 10 — Exit Intent.
        /// Кроки: імітувати вихід курсора за верхню межу сторінки (подія mouseleave),
        /// потім натиснути "Close" у модальному вікні.
        /// Очікування: з'являється модальне вікно "This is a modal window",
        /// після натискання "Close" воно зникає.
        /// Примітка: Selenium не може вивести курсор за межі вікна браузера,
        /// тому подію mouseleave генерує JavaScript — саме її слухає бібліотека ouibounce на сторінці.
        /// </summary>
        [Fact]
        public void Test10_ExitIntent_ShowsAndClosesModal()
        {
            Open("/exit_intent");
            var modal = Driver.FindElement(By.Id("ouibounce-modal"));
            Assert.False(modal.Displayed);

            Js("document.documentElement.dispatchEvent(new MouseEvent('mouseleave', { clientY: 0, bubbles: true }));");

            Wait.Until(_ => modal.Displayed);
            // Вікно з'являється з анімацією (popin: масштаб від 0), і поки вона триває,
            // Selenium повертає порожній текст. Тому чекаємо, доки заголовок стане видимим.
            var title = Driver.FindElement(By.CssSelector("#ouibounce-modal .modal-title h3"));
            Wait.Until(_ => title.Displayed && title.Text.Length > 0);
            Assert.Equal("THIS IS A MODAL WINDOW", title.Text.ToUpperInvariant());
            TakeScreenshot("10_ExitIntent");

            Driver.FindElement(By.CssSelector("#ouibounce-modal .modal-footer p")).Click();

            Wait.Until(_ => !modal.Displayed);
            Assert.False(modal.Displayed);
        }
    }
}

//Selenium.sln
//└── HerokuappTests /
//    ├── HerokuappTests.csproj  — xunit, Selenium.WebDriver, Selenium.Support
//    ├── TestBase.cs            — запуск і закриття Chrome, допоміжні методи
//    └── Variant4Tests.cs       — 10 тестів, по одному на кожну сторінку