using UnityEngine;

public abstract class CharacterAbstract
{
    public string nome;
    public int hp;

    public CharacterAbstract(string nome, int hp)
    {
        this.nome = nome;
        this.hp = hp;
    }

    public abstract void Attack(CharacterAbstract target);

    public abstract void TakeDamage(int damage);
}
