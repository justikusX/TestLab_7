
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;


namespace TestLab_7
{
    [TestFixture]
    public class Tests
    {

        [TestCase]
        public void Registration()
        {
            IWebDriver webDriver = new ChromeDriver();
            webDriver.Url = "https://mail.ru/";
            IWebElement button = webDriver.FindElement(By.XPath("/html/body/main/div[1]/div[2]/div/div/div[3]/div[1]/a"));
            button.Click();
            webDriver.Close();

        }

        [TestCase]
        public void Ssilka1()
        {
            IWebDriver webDriver = new ChromeDriver();
            webDriver.Url = "https://mail.ru/";
            IWebElement button = webDriver.FindElement(By.XPath("/html/body/main/div[2]/div[3]/div/div[5]/div[1]/ul/li[2]/div/a"));
            button.Click();
            webDriver.Close();
        }

        [TestCase]
        public void Colorbackgraund()
        {
            IWebDriver webDriver = new ChromeDriver();
            webDriver.Url = "https://mail.ru/";
            IWebElement button = webDriver.FindElement(By.XPath("/html/body/main/div[1]/div[2]/div/div/div[3]/div[3]"));
            button.Click();
            IWebElement button1 = webDriver.FindElement(By.XPath("/html/body/main/div[1]/div[2]/div/div/div[3]/div[4]/div/div[2]/div/div/ul/li[2]/label/div/div/div"));
            button1.Click();
            IWebElement button2 = webDriver.FindElement(By.XPath("/html/body/main/div[1]/div[2]/div/div/div[3]/div[3]"));
            button2.Click();
            IWebElement button3 = webDriver.FindElement(By.XPath("/html/body/main/div[1]/div[2]/div/div/div[3]/div[4]/div/div[2]/div/div/ul/li[1]/label/div/div/div"));
            button3.Click();
            webDriver.Close();

        }


       



    }
}