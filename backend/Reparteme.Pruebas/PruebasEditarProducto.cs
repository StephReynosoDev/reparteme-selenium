using NUnit.Framework;
using OpenQA.Selenium;

namespace Reparteme.Pruebas;

public class PruebasEditarProducto : PruebaBase
{
    private void AbrirPrimerEditar()
    {
        wait.Until(d => d.FindElements(By.XPath("//button[text()='Editar']")).Count > 0);
        driver.FindElement(By.XPath("(//button[text()='Editar'])[1]")).Click();
        wait.Until(d => d.FindElement(By.Id("formTitulo")).Text == "Editar Producto");
    }

    [Test]
    public void EditarProducto_CambiarCantidad_MuestraExito()
    {
        IniciarSesion();
        IrAProductos();
        AbrirPrimerEditar();

        var cantidad = driver.FindElement(By.Id("cantidad"));
        cantidad.Clear();
        cantidad.SendKeys("77");
        driver.FindElement(By.CssSelector("#formProducto button[type='submit']")).Click();

        var noti = wait.Until(d => d.FindElement(By.ClassName("notificacion")));
        Assert.That(noti.Text, Does.Contain("actualizado"));
    }

    [Test]
    public void EditarProducto_NombreVacio_NoGuarda()
    {
        IniciarSesion();
        IrAProductos();
        AbrirPrimerEditar();

        driver.FindElement(By.Id("nombre")).Clear();
        driver.FindElement(By.CssSelector("#formProducto button[type='submit']")).Click();

        System.Threading.Thread.Sleep(1500);
        Assert.That(driver.FindElement(By.Id("formTitulo")).Text, Is.EqualTo("Editar Producto"));
        Assert.That(driver.FindElements(By.ClassName("notificacion")).Count, Is.EqualTo(0));
    }

    [Test]
    public void EditarProducto_CantidadMinima_MuestraExito()
    {
        IniciarSesion();
        IrAProductos();
        AbrirPrimerEditar();

        var cantidad = driver.FindElement(By.Id("cantidad"));
        cantidad.Clear();
        cantidad.SendKeys("0");
        driver.FindElement(By.CssSelector("#formProducto button[type='submit']")).Click();

        var noti = wait.Until(d => d.FindElement(By.ClassName("notificacion")));
        Assert.That(noti.Text, Does.Contain("actualizado"));
    }
}