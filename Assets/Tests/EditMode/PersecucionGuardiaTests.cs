using NUnit.Framework;
using UnityEngine;

// Pruebas de la lógica de persecución del guardia.
public class PersecucionGuardiaTests
{
    [Test]
    public void DebePerseguir_JugadoraDentroDelRadio_DevuelveTrue()
    {
        bool resultado = PersecucionGuardia.DebePerseguir(Vector3.zero, new Vector3(5f, 0f, 0f), 10f);
        Assert.IsTrue(resultado);
    }

    [Test]
    public void DebePerseguir_JugadoraFueraDelRadio_DevuelveFalse()
    {
        bool resultado = PersecucionGuardia.DebePerseguir(Vector3.zero, new Vector3(15f, 0f, 0f), 10f);
        Assert.IsFalse(resultado);
    }

    [Test]
    public void DebePerseguir_JugadoraJustoEnElBorde_DevuelveTrue()
    {
        bool resultado = PersecucionGuardia.DebePerseguir(Vector3.zero, new Vector3(0f, 0f, 10f), 10f);
        Assert.IsTrue(resultado);
    }

    [Test]
    public void EstaEnAlerta_SinHaberRecibidoGolpes_DevuelveFalse()
    {
        // finAlerta = -1 es el valor inicial (nunca le han golpeado)
        Assert.IsFalse(PersecucionGuardia.EstaEnAlerta(0f, -1f));
    }

    [Test]
    public void EstaEnAlerta_PocoDespuesDelGolpe_DevuelveTrue()
    {
        // Golpe en el segundo 10 con 6 segundos de alerta: la alerta acaba en el 16
        Assert.IsTrue(PersecucionGuardia.EstaEnAlerta(12f, 16f));
    }

    [Test]
    public void EstaEnAlerta_PasadoElTiempo_DevuelveFalse()
    {
        Assert.IsFalse(PersecucionGuardia.EstaEnAlerta(16f, 16f));
    }
}
