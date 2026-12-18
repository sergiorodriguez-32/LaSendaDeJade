using NUnit.Framework;

// Pruebas de la munición limitada: gastar, recoger y no pasar del máximo.
public class MunicionTests
{
    [Test]
    public void AlEmpezar_TieneLaMunicionInicial()
    {
        Municion municion = new Municion(10, 5);
        Assert.AreEqual(5, municion.Actual);
    }

    [Test]
    public void MunicionInicialMayorQueElMaximo_SeQuedaEnElMaximo()
    {
        Municion municion = new Municion(10, 50);
        Assert.AreEqual(10, municion.Actual);
    }

    [Test]
    public void IntentarGastar_ConMunicion_RestaUnaYDevuelveTrue()
    {
        Municion municion = new Municion(10, 5);
        Assert.IsTrue(municion.IntentarGastar());
        Assert.AreEqual(4, municion.Actual);
    }

    [Test]
    public void IntentarGastar_SinMunicion_DevuelveFalse()
    {
        Municion municion = new Municion(10, 0);
        Assert.IsFalse(municion.IntentarGastar());
        Assert.AreEqual(0, municion.Actual);
    }

    [Test]
    public void Recoger_SumaLaMunicion()
    {
        Municion municion = new Municion(10, 5);
        Assert.AreEqual(3, municion.Recoger(3));
        Assert.AreEqual(8, municion.Actual);
    }

    [Test]
    public void Recoger_NoPasaDelMaximo()
    {
        Municion municion = new Municion(10, 9);
        Assert.AreEqual(1, municion.Recoger(3));   // Solo cabe uno
        Assert.IsTrue(municion.EstaLlena);
    }

    [Test]
    public void Recoger_ConLaMunicionLlena_NoRecogeNada()
    {
        Municion municion = new Municion(10, 10);
        Assert.AreEqual(0, municion.Recoger(3));
    }
}
