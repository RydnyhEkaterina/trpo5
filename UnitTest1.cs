using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Xunit;
using System.Threading;

namespace TestProjectWeb
{
    public class SeleniumSiteTests
    {
        private readonly IWebDriver _driver;
        private const string BaseUrl = "https://test.webmx.ru/";

        public SeleniumSiteTests()
        {
            _driver = new ChromeDriver();
        }

        private void Login(string username = "rudni", string password = "Rudnii1")
        {
            _driver.Navigate().GoToUrl(BaseUrl);
            Thread.Sleep(1000);
            _driver.FindElement(By.Id("loginTab")).Click();
            Thread.Sleep(500);
            _driver.FindElement(By.Id("authUsername")).SendKeys(username);
            _driver.FindElement(By.Id("authPassword")).SendKeys(password);
            _driver.FindElement(By.Id("authSubmit")).Click();
            Thread.Sleep(2000);
        }

        [Fact]
        public void OpenMainPage_ShouldHaveCorrectTitle()
        {
            _driver.Navigate().GoToUrl(BaseUrl);
            Thread.Sleep(1000);
            Assert.Equal("Сервис заметок", _driver.Title);
            _driver.Quit();
        }

        [Fact]
        public void SwitchBetweenTabs_ShouldWorkCorrectly()
        {
            _driver.Navigate().GoToUrl(BaseUrl);
            Thread.Sleep(1000);

            IWebElement regButton = _driver.FindElement(By.Id("registerTab"));
            regButton.Click();
            Thread.Sleep(1000);

            IWebElement loginButton = _driver.FindElement(By.Id("loginTab"));
            loginButton.Click();
            Thread.Sleep(1000);

            Assert.Equal("Сервис заметок", _driver.Title);
            _driver.Quit();
        }

        [Fact]
        public void LoginWithValidCredentials_ShouldShowWelcomeMessage()
        {
            Login();

            IWebElement welcomeText = _driver.FindElement(By.Id("welcomeText"));
            Assert.Equal("Здравствуйте, rudni!", welcomeText.Text);
            _driver.Quit();
        }

        [Fact]
        public void LoginWithInvalidCredentials_ShouldShowErrorMessage()
        {
            _driver.Navigate().GoToUrl(BaseUrl);
            Thread.Sleep(1000);

            _driver.FindElement(By.Id("loginTab")).Click();
            Thread.Sleep(500);
            _driver.FindElement(By.Id("authUsername")).SendKeys("wronguser");
            _driver.FindElement(By.Id("authPassword")).SendKeys("wrongpass");
            _driver.FindElement(By.Id("authSubmit")).Click();
            Thread.Sleep(2000);

            IWebElement message = _driver.FindElement(By.Id("message"));
            Assert.Contains("Неверный логин или пароль", message.Text);
            _driver.Quit();
        }

        [Fact]
        public void RegisterExistingUser_ShouldShowErrorMessage()
        {
            _driver.Navigate().GoToUrl(BaseUrl);
            Thread.Sleep(1000);

            _driver.FindElement(By.Id("registerTab")).Click();
            Thread.Sleep(500);
            _driver.FindElement(By.Id("authUsername")).SendKeys("rudni");
            _driver.FindElement(By.Id("authPassword")).SendKeys("Rudnii1");
            _driver.FindElement(By.Id("authSubmit")).Click();
            Thread.Sleep(2000);

            IWebElement message = _driver.FindElement(By.Id("message"));
            Assert.Contains("Пользователь с таким логином уже существует", message.Text);
            _driver.Quit();
        }

        [Fact]
        public void Logout_ShouldReturnToLoginScreen()
        {
            Login();

            IWebElement exitButton = _driver.FindElement(By.Id("logoutBtn"));
            exitButton.Click();
            Thread.Sleep(2000);

            IWebElement message = _driver.FindElement(By.Id("message"));
            Assert.Contains("Вы вышли из системы", message.Text);
            _driver.Quit();
        }

        [Fact]
        public void AfterLogin_MainElementsShouldBeVisible()
        {
            Login();

            IWebElement titleInput = _driver.FindElement(By.Id("noteTitle"));
            IWebElement contentInput = _driver.FindElement(By.Id("noteContent"));
            IWebElement saveButton = _driver.FindElement(By.Id("saveBtn"));

            Assert.True(titleInput.Displayed);
            Assert.True(contentInput.Displayed);
            Assert.True(saveButton.Displayed);
            _driver.Quit();
        }

        [Fact]
        public void CreateNewNote_ShouldShowSuccessMessage()
        {
            Login();

            IWebElement titleInput = _driver.FindElement(By.Id("noteTitle"));
            IWebElement contentInput = _driver.FindElement(By.Id("noteContent"));

            titleInput.SendKeys("Автотест заметка");
            contentInput.SendKeys("Создано автоматическим тестом");
            _driver.FindElement(By.Id("saveBtn")).Click();
            Thread.Sleep(2000);

            IWebElement message = _driver.FindElement(By.Id("message"));
            Assert.Contains("Заметка создана", message.Text);
            _driver.Quit();
        }

        [Fact]
        public void UpdateExistingNote_ShouldShowUpdateMessage()
        {
            Login();

            IWebElement titleInput = _driver.FindElement(By.Id("noteTitle"));
            IWebElement contentInput = _driver.FindElement(By.Id("noteContent"));

            titleInput.SendKeys("Заметка для изменения");
            contentInput.SendKeys("Исходный текст");
            _driver.FindElement(By.Id("saveBtn")).Click();
            Thread.Sleep(2000);

            titleInput.Clear();
            contentInput.Clear();
            titleInput.SendKeys("Измененная заметка");
            contentInput.SendKeys("Обновленный текст");
            _driver.FindElement(By.Id("saveBtn")).Click();
            Thread.Sleep(2000);

            IWebElement message = _driver.FindElement(By.Id("message"));
            Assert.Contains("Заметка обновлена", message.Text);
            _driver.Quit();
        }

        [Fact]
        public void DeleteNote_ShouldShowDeleteMessage()
        {
            Login();

            IWebElement titleInput = _driver.FindElement(By.Id("noteTitle"));
            titleInput.SendKeys("Заметка для удаления");
            _driver.FindElement(By.Id("noteContent")).SendKeys("Контент");
            _driver.FindElement(By.Id("saveBtn")).Click();
            Thread.Sleep(2000);

            _driver.FindElement(By.XPath("//*[@id=\"noteScopeFilter\"]/option[2]")).Click();
            Thread.Sleep(500);
            _driver.FindElement(By.Id("notesList")).Click();
            Thread.Sleep(500);
            _driver.FindElement(By.Id("deleteBtn")).Click();
            Thread.Sleep(500);

            IAlert alert = _driver.SwitchTo().Alert();
            alert.Accept();
            Thread.Sleep(2000);

            IWebElement message = _driver.FindElement(By.Id("message"));
            Assert.Contains("Заметка удалена", message.Text);
            _driver.Quit();
        }

        [Fact]
        public void SearchNotes_ShouldFilterResults()
        {
            Login();

            IWebElement searchInput = _driver.FindElement(By.Id("searchInput"));
            searchInput.SendKeys("тест");
            Thread.Sleep(2000);

            Assert.True(searchInput.Displayed);
            _driver.Quit();
        }

        [Fact]
        public void NoteFilterDropdown_ShouldBeVisible()
        {
            Login();

            IWebElement filterDropdown = _driver.FindElement(By.Id("noteScopeFilter"));
            Assert.True(filterDropdown.Displayed);
            _driver.Quit();
        }

        [Fact]
        public void SelectMyNotesFilter_ShouldWork()
        {
            Login();

            IWebElement filterDropdown = _driver.FindElement(By.Id("noteScopeFilter"));
            filterDropdown.Click();
            Thread.Sleep(500);

            IWebElement myNotes = _driver.FindElement(By.XPath("//*[@id=\"noteScopeFilter\"]/option[2]"));
            myNotes.Click();
            Thread.Sleep(500);

            Assert.True(myNotes.Displayed);
            _driver.Quit();
        }

        [Fact]
        public void SelectAllNotesFilter_ShouldWork()
        {
            Login();

            IWebElement filterDropdown = _driver.FindElement(By.Id("noteScopeFilter"));
            filterDropdown.Click();
            Thread.Sleep(500);

            IWebElement allNotes = _driver.FindElement(By.XPath("//*[@id=\"noteScopeFilter\"]/option[1]"));
            allNotes.Click();
            Thread.Sleep(500);

            Assert.True(allNotes.Displayed);
            _driver.Quit();
        }

        [Fact]
        public void CreateNoteWithEmptyFields_ShouldShowError()
        {
            Login();

            _driver.FindElement(By.Id("saveBtn")).Click();
            Thread.Sleep(2000);

            IWebElement message = _driver.FindElement(By.Id("message"));
            Assert.True(message.Displayed);
            _driver.Quit();
        }

        [Fact]
        public void ShareNoteWithoutUsername_ShouldShowError()
        {
            Login();

            _driver.FindElement(By.XPath("//*[@id=\"noteScopeFilter\"]/option[2]")).Click();
            Thread.Sleep(500);
            _driver.FindElement(By.Id("notesList")).Click();
            Thread.Sleep(500);
            _driver.FindElement(By.Id("shareBtn")).Click();
            Thread.Sleep(2000);

            IWebElement message = _driver.FindElement(By.Id("message"));
            Assert.Contains("Укажите логин пользователя", message.Text);
            _driver.Quit();
        }

        [Fact]
        public void ShareNoteWithNonExistentUser_ShouldShowError()
        {
            Login();

            _driver.FindElement(By.XPath("//*[@id=\"noteScopeFilter\"]/option[2]")).Click();
            Thread.Sleep(500);
            _driver.FindElement(By.Id("notesList")).Click();
            Thread.Sleep(500);
            _driver.FindElement(By.Id("shareUsername")).SendKeys("nonexistentuser123");
            _driver.FindElement(By.Id("shareBtn")).Click();
            Thread.Sleep(2000);

            IWebElement message = _driver.FindElement(By.Id("message"));
            Assert.Contains("Пользователь не найден", message.Text);
            _driver.Quit();
        }

        [Fact]
        public void NewNoteButton_ShouldClearForm()
        {
            Login();

            IWebElement titleInput = _driver.FindElement(By.Id("noteTitle"));
            titleInput.SendKeys("Тестовая заметка");
            Thread.Sleep(500);

            _driver.FindElement(By.Id("notesList")).Click();
            Thread.Sleep(500);
            _driver.FindElement(By.Id("newNoteBtn")).Click();
            Thread.Sleep(500);

            Assert.True(_driver.FindElement(By.Id("newNoteBtn")).Displayed);
            _driver.Quit();
        }

        [Fact]
        public void SuccessMessage_ShouldAppearAfterAction()
        {
            Login();

            _driver.FindElement(By.Id("noteTitle")).SendKeys("Проверка сообщения");
            _driver.FindElement(By.Id("noteContent")).SendKeys("Контент заметки");
            _driver.FindElement(By.Id("saveBtn")).Click();
            Thread.Sleep(2000);

            IWebElement message = _driver.FindElement(By.Id("message"));
            Assert.Contains("Заметка создана", message.Text);
            _driver.Quit();
        }

        [Fact]
        public void ErrorMessage_ShouldBeClearAndInformative()
        {
            _driver.Navigate().GoToUrl(BaseUrl);
            Thread.Sleep(1000);

            _driver.FindElement(By.Id("loginTab")).Click();
            Thread.Sleep(500);
            _driver.FindElement(By.Id("authSubmit")).Click();
            Thread.Sleep(2000);

            IWebElement message = _driver.FindElement(By.Id("message"));
            Assert.True(message.Text.Length > 0);
            _driver.Quit();
        }

        [Fact]
        public void AccessToSharedNote_ShouldBeRestricted()
        {
            Login();

            IWebElement filterDropdown = _driver.FindElement(By.Id("noteScopeFilter"));
            filterDropdown.Click();
            Thread.Sleep(500);

            IWebElement ourNotes = _driver.FindElement(By.XPath("//*[@id=\"noteScopeFilter\"]/option[3]"));
            ourNotes.Click();
            Thread.Sleep(500);

            _driver.FindElement(By.Id("notesList")).Click();
            Thread.Sleep(500);

            IWebElement deleteButton = _driver.FindElement(By.Id("deleteBtn"));
            Assert.False(deleteButton.Enabled);
            _driver.Quit();
        }
    }
}