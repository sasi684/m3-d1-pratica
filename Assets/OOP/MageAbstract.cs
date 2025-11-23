using UnityEngine;

public class MageAbstract : CharacterAbstract
{
    public MageAbstract(string nome, int hp) : base(nome, hp) { }

    public override void Attack(CharacterAbstract target)
    {
        Debug.Log($"{nome} lancia una magia!");
        target.TakeDamage(12);
    }

    public override void TakeDamage(int damage)
    {
        hp -= damage;
    }
}
