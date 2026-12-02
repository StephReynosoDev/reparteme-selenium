using NUnit.Framework;
using OpenQA.Selenium;

namespace Reparteme.Pruebas;

public class PruebasBuscarProducto : PruebaBase
{
    private void EsperarFilas()
    {
        wait.Until(d => d.FindElements(By.CssSelector("#tablaProductos tr")).Count > 0);
    }

    [Test]
    public void BuscarProducto_NombreExistente_MuestraResultado()
    {
        IniciarSesion();
        IrAProductos();
        EsperarFilas();

        driver.FindElement(By.Id("buscar")).SendKeys("Arroz");
        driver.FindElement(By.XPath("//button[normalize-space()='Buscar']")).Click();

        var tabla = driver.FindElement(By.Id("tablaProductos"));
        Assert.That(tabla.Text, Does.Contain("Arroz"));
    }

    [Test]
    public void BuscarProducto_NombreInexistente_TablaVacia()
    {
        IniciarSesion();
        IrAProductos();
        EsperarFilas();

        driver.FindElement(By.Id("buscar")).SendKeys("zzznoexistezzz");
        driver.FindElement(By.XPath("//button[normalize-space()='Buscar']")).Click();

        wait.Until(d => d.FindElements(By.CssSelector("#tablaProductos tr")).Count == 0);
        Assert.That(driver.FindElements(By.CssSelector("#tablaProductos tr")).Count, Is.EqualTo(0));
    }

    [Test]
    public void BuscarProducto_BusquedaVacia_MuestraTodos()
    {
        IniciarSesion();
        IrAProductos();
        EsperarFilas();

        var buscar = driver.FindElement(By.Id("buscar"));
        buscar.SendKeys("Arroz");
        driver.FindElement(By.XPath("//button[normalize-space()='Buscar']")).Click();
        buscar.Clear();
        driver.FindElement(By.XPath("//button[normalize-space()='Buscar']")).Click();

        var filas = driver.FindElements(By.CssSelector("#tablaProductos tr")).Count;
        Assert.That(filas, Is.GreaterThan(1));
    }
}