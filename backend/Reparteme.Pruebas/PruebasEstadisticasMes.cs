using NUnit.Framework;
using OpenQA.Selenium;

namespace Reparteme.Pruebas;

public class PruebasEstadisticasMes : PruebaBase
{
    private void IrAEstadisticas()
    {
        driver.Navigate().GoToUrl($"{UrlBase}/estadisticas.html");
        wait.Until(d => d.FindElements(By.CssSelector("#graficoBarras .barra")).Count > 0);
        wait.Until(d => int.TryParse(d.FindElement(By.Id("totalEntradas")).Text, out _));
        wait.Until(d => d.FindElements(By.CssSelector("#graficoBarras .barra-valor")).All(e => e.Text != ""));
    }

    [Test]
    public void EstadisticasMes_ConMovimientos_MuestraTotalesYGraficos()
    {
        IniciarSesion();
        IrAEstadisticas();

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
        driver.Navigate().GoToUrl($"{UrlBase}/estadisticas.html");

        wait.Until(d => d.Url.Contains("login.html"));
        Assert.That(driver.Url, Does.Contain("login.html"));
    }

    [Test]
    public void EstadisticasMes_ProductosMasSolicitados_MaximoCincoOrdenados()
    {
        IniciarSesion();
        IrAEstadisticas();

        var barras = driver.FindElements(By.CssSelector("#graficoBarras .barra")).Count;
        var cantidades = driver.FindElements(By.CssSelector("#graficoBarras .barra-valor"))
            .Select(e => int.Parse(e.Text))
            .ToList();

        Assert.That(barras, Is.LessThanOrEqualTo(5));
        Assert.That(cantidades, Is.Ordered.Descending);
    }

    [Test]
    public void EstadisticasMes_ClicEnBarra_LlevaAlReporteConProductoResaltado()
    {
        IniciarSesion();
        IrAEstadisticas();

        var barra = driver.FindElement(By.CssSelector("#graficoBarras .barra"));
        wait.Until(d => barra.Size.Height > 200);
        var nombre = barra.GetAttribute("data-nombre");
        barra.Click();

        wait.Until(d => d.Url.Contains("reporte.html"));
        wait.Until(d => d.FindElements(By.CssSelector("tr.fila-resaltada")).Count > 0);
        wait.Until(d => d.FindElement(By.CssSelector("tr.fila-resaltada")).Text.Contains(nombre));
        wait.Until(d => d.FindElement(By.Id("detalleProducto")).Text.Contains(nombre));

        Assert.That(driver.FindElement(By.CssSelector("tr.fila-resaltada")).Text, Does.Contain(nombre));
        Assert.That(driver.FindElement(By.Id("detalleProducto")).Text, Does.Contain(nombre));
    }

    [Test]
    public void EstadisticasMes_Pastel_CadaRebanadaApuntaAlReporte()
    {
        IniciarSesion();
        IrAEstadisticas();

        var enlaces = driver.FindElements(By.CssSelector("#graficoPastel a.rebanada"));

        Assert.That(enlaces.Count, Is.GreaterThan(0));
        foreach (var enlace in enlaces)
        {
            Assert.That(enlace.GetDomAttribute("href"), Does.StartWith("reporte.html?producto="));
        }
    }
}
