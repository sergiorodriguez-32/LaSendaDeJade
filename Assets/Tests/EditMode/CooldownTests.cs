using NUnit.Framework;

// Pruebas del tiempo de recarga (Cooldown) que usan la katana y los shurikens.
public class CooldownTests
{
    [Test]
    public void Cooldown_AlEmpezar_EstaListo()
    {
        Cooldown cooldown = new Cooldown(0.5f);
        Assert.IsTrue(cooldown.EstaListo(0f));
    }

    [Test]
    public void Cooldown_JustoDespuesDeUsarlo_NoEstaListo()
    {
        Cooldown cooldown = new Cooldown(0.5f);
        cooldown.IntentarUsar(10f);
        Assert.IsFalse(cooldown.EstaListo(10.2f));
    }

    [Test]
    public void Cooldown_PasadoElTiempo_VuelveAEstarListo()
    {
        Cooldown cooldown = new Cooldown(0.5f);
        cooldown.IntentarUsar(10f);
        Assert.IsTrue(cooldown.EstaListo(10.5f));
    }

    [Test]
    public void IntentarUsar_DuranteLaRecarga_DevuelveFalse()
    {
        Cooldown cooldown = new Cooldown(0.5f);
        Assert.IsTrue(cooldown.IntentarUsar(10f));
        Assert.IsFalse(cooldown.IntentarUsar(10.1f));
    }
}
