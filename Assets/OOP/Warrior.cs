using UnityEngine;

public class Warrior : Character
{
    public Warrior(string nome, int hp) : base(nome, hp) {}

    public override void Attack(Character target)
    {
        Debug.Log($"{nome} colpisce con la spada!");
        target.TakeDamage(10);
    }
}
