using NUnit.Framework;
using OpenQA.Selenium;

namespace Reparteme.Pruebas;

public class PruebasEstadisticasMes : PruebaBase
{
    private void IrAReporte()
    {
        driver.Navigate().GoToUrl($"{UrlBase}/reporte.html");
        wait.Until(d => d.FindElements(By.CssSelector("#graficoBarras .barra")).Count > 0);
    }

    [Test]
    public void EstadisticasMes_ConMovimientos_MuestraTotalesYGraficos()
    {
        IniciarSesion();
        IrAReporte();

        var entradas = int.Parse(driver.FindElement(By.Id("totalEntradas")).Text);
        var salidas = int.Parse(driver.FindElement(By.Id("totalSalidas")).Text);
        var barras = driver.FindElements(By.CssSelector("#graficoBarras .barra")).Count;
        var rebanadas = driver.FindElements(By.CssSelector("#graficoPastel path, #graficoPastel circle")).Count;

        Assert.That(entradas, Is.GreaterThan(0));
        Assert.That(salidas, Is.GreaterThan(0));
        Assert.That(barras, Is.GreaterThan(0));
        Assert.That(rebanadas, Is.GreaterThan(0));
    }

    [Test]
    public void EstadisticasMes_SinSesion_RedirigeAlLogin()
    {
        driver.Navigate().GoToUrl($"{UrlBase}/reporte.html");

        wait.Until(d => d.Url.Contains("login.html"));
        Assert.That(driver.Url, Does.Contain("login.html"));
    }

    [Test]
    public void EstadisticasMes_ProductosMasSolicitados_MaximoCincoOrdenados()
    {
        IniciarSesion();
        IrAReporte();

        var barras = driver.FindElements(By.CssSelector("#graficoBarras .barra")).Count;
        var cantidades = driver.FindElements(By.CssSelector("#graficoBarras .barra-valor"))
            .Select(e => int.Parse(e.Text))
            .ToList();

        Assert.That(barras, Is.LessThanOrEqualTo(5));
        Assert.That(cantidades, Is.Ordered.Descending);
    }
}
