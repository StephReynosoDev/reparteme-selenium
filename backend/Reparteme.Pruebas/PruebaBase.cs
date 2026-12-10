using System;
using System.IO;
using System.Text;
using System.Text.Json;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;

namespace Reparteme.Pruebas;

public class PruebaBase
{
    protected IWebDriver driver;
    protected WebDriverWait wait;
    protected const string UrlBase = "http://localhost:5119";

    private static ExtentReports extent;
    private static string carpetaReporte;
    private static string carpetaCapturas;
    protected ExtentTest test;

    private List<JsonElement>? productosAntes;

    [OneTimeSetUp]
    public void IniciarReporte()
    {
        if (extent != null) return;

        var raiz = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
        carpetaReporte = Path.Combine(raiz, "Reporte");
        carpetaCapturas = Path.Combine(carpetaReporte, "capturas");
        Directory.CreateDirectory(carpetaCapturas);

        var spark = new ExtentSparkReporter(Path.Combine(carpetaReporte, "reporte.html"));
        extent = new ExtentReports();
        extent.AttachReporter(spark);
    }

    [SetUp]
    public void IniciarPrueba()
    {
        var opciones = new ChromeOptions();
        opciones.AddArgument("--start-maximized");
        driver = new ChromeDriver(opciones);
        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        test = extent.CreateTest(TestContext.CurrentContext.Test.Name);

        try
        {
            productosAntes = ObtenerProductos();
        }
        catch
        {
            productosAntes = null;
        }
    }

    [TearDown]
    public void FinalizarPrueba()
    {
        var estado = TestContext.CurrentContext.Result.Outcome.Status;
        var archivo = TestContext.CurrentContext.Test.Name + "_" + DateTime.Now.ToString("HHmmss") + ".png";

        try
        {
            var captura = ((ITakesScreenshot)driver).GetScreenshot();
            captura.SaveAsFile(Path.Combine(carpetaCapturas, archivo));
        }
        catch { }

        var rutaRelativa = "capturas/" + archivo;
        if (estado == NUnit.Framework.Interfaces.TestStatus.Failed)
            test.Fail(TestContext.CurrentContext.Result.Message).AddScreenCaptureFromPath(rutaRelativa);
        else
            test.Pass("Prueba exitosa").AddScreenCaptureFromPath(rutaRelativa);

        driver.Quit();
        driver.Dispose();

        try
        {
            RestaurarProductos();
        }
        catch (Exception ex)
        {
            test.Warning("No se pudieron restaurar los productos: " + ex.Message);
        }
    }

    [OneTimeTearDown]
    public void CerrarReporte()
    {
        extent.Flush();
    }

    protected void IniciarSesion()
    {
        driver.Navigate().GoToUrl($"{UrlBase}/login.html");
        driver.FindElement(By.Id("usuario")).SendKeys("admin");
        driver.FindElement(By.Id("contrasena")).SendKeys("Admin123");
        driver.FindElement(By.Id("btnEntrar")).Click();
        wait.Until(d => d.Url.Contains("index.html"));
    }

    protected void IrAProductos()
    {
        driver.Navigate().GoToUrl($"{UrlBase}/productos.html");
        wait.Until(d => new SelectElement(d.FindElement(By.Id("categoriaId"))).Options.Count > 0);
    }

    protected void CrearProducto(string nombre, string cantidad)
    {
        var select = new SelectElement(driver.FindElement(By.Id("categoriaId")));
        driver.FindElement(By.Id("nombre")).SendKeys(nombre);
        driver.FindElement(By.Id("cantidad")).SendKeys(cantidad);
        select.SelectByIndex(0);
        driver.FindElement(By.CssSelector("#formProducto button[type='submit']")).Click();
        wait.Until(d => d.FindElements(By.ClassName("notificacion")).Count > 0);
    }

    private List<JsonElement> ObtenerProductos()
    {
        using var clienteApi = new HttpClient { BaseAddress = new Uri(UrlBase) };
        var texto = clienteApi.GetStringAsync("/api/productos").Result;
        return JsonDocument.Parse(texto).RootElement.EnumerateArray().Select(p => p.Clone()).ToList();
    }

    private void RestaurarProductos()
    {
        if (productosAntes == null) return;

        using var clienteApi = new HttpClient { BaseAddress = new Uri(UrlBase) };
        foreach (var producto in ObtenerProductos())
        {
            var id = producto.GetProperty("id").GetString();
            var original = productosAntes.FirstOrDefault(p => p.GetProperty("id").GetString() == id);

            if (original.ValueKind == JsonValueKind.Undefined)
            {
                clienteApi.DeleteAsync($"/api/productos/{id}").Result.EnsureSuccessStatusCode();
            }
            else if (original.GetRawText() != producto.GetRawText())
            {
                var contenido = new StringContent(original.GetRawText(), Encoding.UTF8, "application/json");
                clienteApi.PutAsync($"/api/productos/{id}", contenido).Result.EnsureSuccessStatusCode();
            }
        }
    }

    protected string NombreUnico(string prefijo)
    {
        return prefijo + "-" + Guid.NewGuid().ToString("N").Substring(0, 6);
    }
}