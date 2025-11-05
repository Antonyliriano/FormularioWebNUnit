using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;

namespace Tests
{
    public class FormTests
    {
        IWebDriver driver;

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Navigate().GoToUrl("file:///C:/Ruta/Al/Proyecto/index.html"); // Cambia la ruta local
            driver.Manage().Window.Maximize();
        }

        [Test]
        public void Test1_LlenarFormularioCorrectamente()
        {
            driver.FindElement(By.Id("nombre")).SendKeys("Antony");
            driver.FindElement(By.Id("correo")).SendKeys("antony@mail.com");
            driver.FindElement(By.Id("clave")).SendKeys("123456");
            new SelectElement(driver.FindElement(By.Id("genero"))).SelectByValue("masculino");
            driver.FindElement(By.Id("terminos")).Click();
            driver.FindElement(By.Id("btnEnviar")).Click();

            Assert.That(driver.FindElement(By.Id("mensaje")).Text, Does.Contain("correctamente"));
        }

        [Test]
        public void Test2_EsperaImplicita()
        {
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
            driver.FindElement(By.Id("btnEnviar")).Click();
            Assert.That(driver.FindElement(By.Id("mensaje")).Displayed);
        }

        [Test]
        public void Test3_EsperaExplicita()
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            driver.FindElement(By.Id("btnEnviar")).Click();
            wait.Until(d => d.FindElement(By.Id("mensaje")).Displayed);
            Assert.IsTrue(driver.FindElement(By.Id("mensaje")).Text.Length > 0);
        }

        [Test]
        public void Test4_EsperaFluida()
        {
            DefaultWait<IWebDriver> fluentWait = new DefaultWait<IWebDriver>(driver)
            {
                Timeout = TimeSpan.FromSeconds(10),
                PollingInterval = TimeSpan.FromSeconds(1)
            };
            fluentWait.IgnoreExceptionTypes(typeof(NoSuchElementException));
            fluentWait.Until(d => d.FindElement(By.Id("btnEnviar")));
            Assert.IsTrue(true);
        }

        [Test]
        public void Test5_CampoNombreVacio()
        {
            driver.FindElement(By.Id("btnEnviar")).Click();
            Assert.That(driver.FindElement(By.Id("mensaje")).Text, Does.Contain("complete"));
        }

        [Test]
        public void Test6_VerificarBotonExistente()
        {
            Assert.IsTrue(driver.FindElement(By.Id("btnEnviar")).Displayed);
        }

        [Test]
        public void Test7_SeleccionGenero()
        {
            new SelectElement(driver.FindElement(By.Id("genero"))).SelectByValue("femenino");
            Assert.AreEqual("femenino", driver.FindElement(By.Id("genero")).GetAttribute("value"));
        }

        [Test]
        public void Test8_ValidarCheckbox()
        {
            var check = driver.FindElement(By.Id("terminos"));
            check.Click();
            Assert.IsTrue(check.Selected);
        }

        [Test]
        public void Test9_EsperaSleep()
        {
            driver.FindElement(By.Id("btnEnviar")).Click();
            System.Threading.Thread.Sleep(3000);
            Assert.IsTrue(driver.FindElement(By.Id("mensaje")).Displayed);
        }

        [Test]
        public void Test10_VerificarTitulo()
        {
            Assert.AreEqual("Registro de Usuario", driver.FindElement(By.TagName("h1")).Text);
        }

        [TearDown]
        public void Close()
        {
            driver.Quit();
        }
    }
}
