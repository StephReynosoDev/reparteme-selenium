using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Reparteme.Pruebas;

public class PruebasCrearProducto : PruebaBase
{
    [Test]
    public void CrearProducto_DatosValidos_MuestraExito()
    {
        IniciarSesion();
        IrAProductos();

        var select = new SelectElement(driver.FindElement(By.Id("categoriaId")));
        driver.FindElement(By.Id("nombre")).SendKeys(NombreUnico("Producto"));
        driver.FindElement(By.Id("cantidad")).SendKeys("10");
        select.SelectByIndex(0);
        driver.FindElement(By.CssSelector("#formProducto button[type='submit']")).Click();

        var noti = wait.Until(d => d.FindElement(By.ClassName("notificacion")));
        Assert.That(noti.Text, Does.Contain("creado"));
    }

    [Test]
    public void CrearProducto_NombreDuplicado_MuestraError()
    {
        IniciarSesion();
        IrAProductos();

        var select = new SelectElement(driver.FindElement(By.Id("categoriaId")));
        driver.FindElement(By.Id("nombre")).SendKeys("Arroz");
        driver.FindElement(By.Id("cantidad")).SendKeys("5");
        select.SelectByIndex(0);
        driver.FindElement(By.CssSelector("#formProducto button[type='submit']")).Click();

        var noti = wait.Until(d => d.FindElement(By.ClassName("notificacion-error")));
        Assert.That(noti.Text, Does.Contain("Ya existe"));
    }

    [Test]
    public void CrearProducto_CantidadMaxima_MuestraExito()
    {
        IniciarSesion();
        IrAProductos();

        var select = new SelectElement(driver.FindElement(By.Id("categoriaId")));
        driver.FindElement(By.Id("nombre")).SendKeys(NombreUnico("Maximo"));
        driver.FindElement(By.Id("cantidad")).SendKeys("999999");
        select.SelectByIndex(0);
        driver.FindElement(By.CssSelector("#formProducto button[type='submit']")).Click();

        var noti = wait.Until(d => d.FindElement(By.ClassName("notificacion")));
        Assert.That(noti.Text, Does.Contain("creado"));
    }
}