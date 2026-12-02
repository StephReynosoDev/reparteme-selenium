using NUnit.Framework;
using OpenQA.Selenium;

namespace Reparteme.Pruebas;

public class PruebasLogin : PruebaBase
{
    [Test]
    public void Login_CredencialesCorrectas_EntraAlSistema()
    {
        driver.Navigate().GoToUrl($"{UrlBase}/login.html");
        driver.FindElement(By.Id("usuario")).SendKeys("admin");
        driver.FindElement(By.Id("contrasena")).SendKeys("Admin123");
        driver.FindElement(By.Id("btnEntrar")).Click();

        wait.Until(d => d.Url.Contains("index.html"));
        Assert.That(driver.Url, Does.Contain("index.html"));
    }

    [Test]
    public void Login_ContrasenaIncorrecta_MuestraError()
    {
        driver.Navigate().GoToUrl($"{UrlBase}/login.html");
        driver.FindElement(By.Id("usuario")).SendKeys("admin");
        driver.FindElement(By.Id("contrasena")).SendKeys("claveincorrecta");
        driver.FindElement(By.Id("btnEntrar")).Click();

        var mensaje = wait.Until(d =>
        {
            var p = d.FindElement(By.Id("mensajeError"));
            return p.Text.Length > 0 ? p : null;
        });
        Assert.That(mensaje.Text, Does.Contain("incorrectos"));
    }

    [Test]
    public void Login_CamposVacios_MuestraError()
    {
        driver.Navigate().GoToUrl($"{UrlBase}/login.html");
        driver.FindElement(By.Id("btnEntrar")).Click();

        var mensaje = wait.Until(d =>
        {
            var p = d.FindElement(By.Id("mensajeError"));
            return p.Text.Length > 0 ? p : null;
        });
        Assert.That(mensaje.Text, Does.Contain("obligatorios"));
    }
}