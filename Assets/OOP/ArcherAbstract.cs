
using UnityEngine;

public class ArcherAbstract : CharacterAbstract
{
    public ArcherAbstract(string nome, int hp) : base(nome, hp) { }

    public override void Attack(CharacterAbstract target)
    {
        for (int i = 0; i < 2; i++)
        {
            Debug.Log($"{nome} lancia la freccia numero {i + 1} per un totale di 7 danni!");
            target.TakeDamage(7);
        }
    }

    public override void TakeDamage(int damage)
    {
        hp -= damage;
    }
}
