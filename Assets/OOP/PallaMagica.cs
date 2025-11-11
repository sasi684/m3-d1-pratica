using UnityEngine;

public class PallaMagica : Proiettile
{
    public int maxRimbalzi;

    public PallaMagica(float velocita, float gittata, int maxRimbalzi) : base(velocita, gittata)
    {
        this.maxRimbalzi = maxRimbalzi;
    }

    public override void Lancia()
    {
        int rimbalzi = Random.Range(0, maxRimbalzi + 1);
        Debug.Log($"La palla e' rimbalzata {rimbalzi} volte ad una velocita' di {base.velocita} ad un'altezza di {base.gittata}");
    }
}
