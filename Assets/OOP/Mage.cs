using UnityEngine;

public class Mage : Character
{
    public Mage(string nome, int hp) : base(nome, hp) {}

    public override void Attack(Character target)
    {
        Debug.Log($"{nome} lancia una magia!");
        target.TakeDamage(12);
    }
}
