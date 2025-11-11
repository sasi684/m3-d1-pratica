
using UnityEngine;

public class Archer : Character
{
    public Archer(string nome, int hp) : base(nome, hp) {}

    public override void Attack(Character target)
    {
        for (int i = 0; i < 2; i++)
        {
            Debug.Log($"{nome} lancia la freccia numero {i + 1} per un totale di 7 danni!");
            target.TakeDamage(7);
        }
    }
}
