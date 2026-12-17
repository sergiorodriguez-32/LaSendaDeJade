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
}
