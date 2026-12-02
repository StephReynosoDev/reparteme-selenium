using System.Linq;
using NUnit.Framework;
using OpenQA.Selenium;

namespace Reparteme.Pruebas;

public class PruebasEliminarProducto : PruebaBase
{
    private string BotonEliminarDe(string nombre)
    {
        return $"//tr[td[normalize-space()='{nombre}']]//button[text()='Eliminar']";
    }

    private string FilaDe(string nombre)
    {
        return $"//tr[td[normalize-space()='{nombre}']]";
    }

    [Test]
    public void EliminarProducto_Confirmar_MuestraExito()
    {
        IniciarSesion();
        IrAProductos();

        var nombre = NombreUnico("Borrar");
        CrearProducto(nombre, "3");
        wait.Until(d => d.FindElements(By.XPath(FilaDe(nombre))).Count > 0);

        driver.FindElement(By.XPath(BotonEliminarDe(nombre))).Click();
        wait.Until(d => d.FindElement(By.Id("modal")).Displayed);
        driver.FindElement(By.Id("modalConfirmar")).Click();

        wait.Until(d => d.FindElements(By.ClassName("notificacion")).Any(e => e.Text.Contains("eliminado")));
        Assert.Pass();
    }

    [Test]
    public void EliminarProducto_Cancelar_NoElimina()
    {
        IniciarSesion();
        IrAProductos();

        var nombre = NombreUnico("NoBorrar");
        CrearProducto(nombre, "3");
        wait.Until(d => d.FindElements(By.XPath(FilaDe(nombre))).Count > 0);

        driver.FindElement(By.XPath(BotonEliminarDe(nombre))).Click();
        wait.Until(d => d.FindElement(By.Id("modal")).Displayed);
        driver.FindElement(By.Id("modalCancelar")).Click();
        wait.Until(d => !d.FindElement(By.Id("modal")).Displayed);

        Assert.That(driver.FindElements(By.XPath(FilaDe(nombre))).Count, Is.GreaterThan(0));
    }

    [Test]
    public void EliminarProducto_Confirmar_DisminuyeListaEnUno()
    {
        IniciarSesion();
        IrAProductos();

        var nombre = NombreUnico("Conteo");
        CrearProducto(nombre, "3");
        wait.Until(d => d.FindElements(By.XPath(FilaDe(nombre))).Count > 0);

        var antes = driver.FindElements(By.CssSelector("#tablaProductos tr")).Count;

        driver.FindElement(By.XPath(BotonEliminarDe(nombre))).Click();
        wait.Until(d => d.FindElement(By.Id("modal")).Displayed);
        driver.FindElement(By.Id("modalConfirmar")).Click();

        wait.Until(d => d.FindElements(By.CssSelector("#tablaProductos tr")).Count == antes - 1);
        Assert.That(driver.FindElements(By.CssSelector("#tablaProductos tr")).Count, Is.EqualTo(antes - 1));
    }
}