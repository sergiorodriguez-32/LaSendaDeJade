using NUnit.Framework;
using UnityEngine;

// Pruebas de la dirección en la que se lanzan los shurikens.
public class LanzarShurikensTests
{
    [Test]
    public void Direccion_SigueALaCamaraEnHorizontal()
    {
        // La cámara mira hacia delante y un poco hacia abajo
        Vector3 camara = new Vector3(0f, -0.5f, 1f);
        Vector3 direccion = LanzarShurikens.CalcularDireccionLanzamiento(camara, Vector3.right);

        Assert.AreEqual(0f, direccion.x, 0.001f);
        Assert.AreEqual(0f, direccion.y, 0.001f);
        Assert.AreEqual(1f, direccion.z, 0.001f);
    }

    [Test]
    public void Direccion_SiempreMideUno()
    {
        Vector3 direccion = LanzarShurikens.CalcularDireccionLanzamiento(new Vector3(3f, 2f, 4f), Vector3.forward);
        Assert.AreEqual(1f, direccion.magnitude, 0.001f);
    }

    [Test]
    public void Direccion_CamaraMirandoRectoAbajo_UsaLaDeLaNinja()
    {
        Vector3 direccion = LanzarShurikens.CalcularDireccionLanzamiento(Vector3.down, Vector3.right);
        Assert.AreEqual(Vector3.right, direccion);
    }
}
