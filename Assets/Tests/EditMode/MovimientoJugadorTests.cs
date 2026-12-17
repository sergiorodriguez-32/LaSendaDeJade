using NUnit.Framework;
using UnityEngine;

// Pruebas de la lógica de movimiento y salto de la jugadora.
public class MovimientoJugadorTests
{
    private const float Margen = 0.001f;

    [Test]
    public void CalcularDireccion_PulsarAdelante_VaHaciaDondeMiraLaCamara()
    {
        Vector3 direccion = MovimientoJugador.CalcularDireccion(new Vector2(0f, 1f), Vector3.forward, Vector3.right);
        Assert.AreEqual(0f, direccion.x, Margen);
        Assert.AreEqual(0f, direccion.y, Margen);
        Assert.AreEqual(1f, direccion.z, Margen);
    }

    [Test]
    public void CalcularDireccion_PulsarDerecha_VaHaciaLaDerechaDeLaCamara()
    {
        Vector3 direccion = MovimientoJugador.CalcularDireccion(new Vector2(1f, 0f), Vector3.forward, Vector3.right);
        Assert.AreEqual(1f, direccion.x, Margen);
        Assert.AreEqual(0f, direccion.z, Margen);
    }

    [Test]
    public void CalcularDireccion_CamaraInclinadaHaciaAbajo_NoSeMueveEnVertical()
    {
        Vector3 camaraInclinada = new Vector3(0f, -1f, 1f).normalized;
        Vector3 direccion = MovimientoJugador.CalcularDireccion(new Vector2(0f, 1f), camaraInclinada, Vector3.right);
        Assert.AreEqual(0f, direccion.y, Margen);
        Assert.AreEqual(1f, direccion.magnitude, Margen);
    }

    [Test]
    public void CalcularDireccion_EnDiagonal_NoVaMasRapido()
    {
        Vector3 direccion = MovimientoJugador.CalcularDireccion(new Vector2(1f, 1f), Vector3.forward, Vector3.right);
        Assert.LessOrEqual(direccion.magnitude, 1f + Margen);
    }

    [Test]
    public void CalcularDireccion_SinPulsarNada_NoSeMueve()
    {
        Vector3 direccion = MovimientoJugador.CalcularDireccion(Vector2.zero, Vector3.forward, Vector3.right);
        Assert.AreEqual(Vector3.zero, direccion);
    }

    [Test]
    public void CalcularVelocidadSalto_AlturaYGravedadNormales_DevuelveValorCorrecto()
    {
        // v = raíz(2 * g * h) = raíz(2 * 20 * 1.5) = raíz(60)
        float velocidad = MovimientoJugador.CalcularVelocidadSalto(1.5f, -20f);
        Assert.AreEqual(Mathf.Sqrt(60f), velocidad, Margen);
    }

    [Test]
    public void CalcularVelocidadSalto_MasAltura_SaltaConMasVelocidad()
    {
        float salto1 = MovimientoJugador.CalcularVelocidadSalto(1f, -20f);
        float salto2 = MovimientoJugador.CalcularVelocidadSalto(2f, -20f);
        Assert.Greater(salto2, salto1);
    }
}
