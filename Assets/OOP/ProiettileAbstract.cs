public abstract class ProiettileAbstract
{
    public float velocita;
    public float gittata;

    public abstract void Lancia();

    public ProiettileAbstract(float velocita, float gittata)
    {
        this.velocita = velocita;
        this.gittata = gittata;
    }
}
