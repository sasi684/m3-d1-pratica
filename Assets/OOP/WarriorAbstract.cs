using UnityEngine;

public class WarriorAbstract : CharacterAbstract
{
    public WarriorAbstract(string nome, int hp) : base(nome, hp) { }

    public override void Attack(CharacterAbstract target)
    {
        Debug.Log($"{nome} colpisce con la spada!");
        target.TakeDamage(10);
    }

    public override void TakeDamage(int damage)
    {
        hp -= damage;
    }
}
