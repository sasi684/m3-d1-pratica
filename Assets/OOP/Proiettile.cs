public class Proiettile
{
    public float velocita;
    public float gittata;

    public virtual void Lancia() {}

    public Proiettile(float velocita, float gittata)
    {
        this.velocita = velocita;
        this.gittata = gittata;
    }
}
