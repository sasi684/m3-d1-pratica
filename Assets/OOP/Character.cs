using UnityEngine;

public class Character
{
    public string nome;
    public int hp;

    public Character(string nome, int hp)
    {
        this.nome = nome;
        this.hp = hp;
    }

    public virtual void Attack(Character target)
    {
        target.TakeDamage(1);
    }

    public void TakeDamage(int damage)
    {
        hp -= damage;
        hp = hp < 0 ? 0 : hp;
    }
}
