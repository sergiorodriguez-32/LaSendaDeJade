using System;
using NUnit.Framework;

// Pruebas de la lógica de la vida: recibir daño, morir y curarse.
public class SistemaVidaTests
{
    [Test]
    public void AlCrearse_TieneLaVidaMaxima()
    {
        SistemaVida vida = new SistemaVida(3);
        Assert.AreEqual(3, vida.VidaActual);
        Assert.IsFalse(vida.EstaMuerto);
    }

    [Test]
    public void RecibirDano_RestaVida()
    {
        SistemaVida vida = new SistemaVida(3);
        vida.RecibirDano(1);
        Assert.AreEqual(2, vida.VidaActual);
    }

    [Test]
    public void RecibirDano_TodaLaVida_EstaMuerto()
    {
        SistemaVida vida = new SistemaVida(3);
        vida.RecibirDano(3);
        Assert.IsTrue(vida.EstaMuerto);
    }

    [Test]
    public void RecibirDano_MasQueLaVida_NoBajaDeCero()
    {
        SistemaVida vida = new SistemaVida(3);
        vida.RecibirDano(10);
        Assert.AreEqual(0, vida.VidaActual);
    }

    [Test]
    public void RecibirDano_Negativo_NoCambiaLaVida()
    {
        SistemaVida vida = new SistemaVida(3);
        vida.RecibirDano(-2);
        Assert.AreEqual(3, vida.VidaActual);
    }

    [Test]
    public void Curar_NoSuperaLaVidaMaxima()
    {
        SistemaVida vida = new SistemaVida(3);
        vida.RecibirDano(1);
        vida.Curar(5);
        Assert.AreEqual(3, vida.VidaActual);
    }

    [Test]
    public void Curar_EstandoMuerto_NoRevive()
    {
        SistemaVida vida = new SistemaVida(3);
        vida.RecibirDano(3);
        vida.Curar(2);
        Assert.IsTrue(vida.EstaMuerto);
    }

    [Test]
    public void VidaMaximaCero_LanzaExcepcion()
    {
        Assert.Throws<ArgumentException>(() => new SistemaVida(0));
    }
}
