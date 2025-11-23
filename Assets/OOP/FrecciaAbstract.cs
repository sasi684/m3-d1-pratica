using UnityEngine;

public class FrecciaAbstract : ProiettileAbstract
{
    public int numeroFrecceSimultanee;

    public FrecciaAbstract(float velocita, float gittata, int numeroFrecceSimultanee) : base(velocita, gittata)
    {
        this.numeroFrecceSimultanee = numeroFrecceSimultanee;
    }

    public override void Lancia()
    {
        Debug.Log($"Sono state lanciate {numeroFrecceSimultanee} frecce simultanee alla velocità di {base.velocita} con gittata di {base.gittata}, abstract");
    }
}
