using System.Collections.Generic;
using UnityEngine;

public class RPGManager : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        List<Character> lista = new List<Character>();
        lista.Add(new Archer("Legolas", 100));
        lista.Add(new Mage("Gandalf", 100));
        lista.Add(new Warrior("Aragorn", 100));

        for (int i = 0; i < lista.Count; i++)
        {
            int indiceTarget = (i + 1) % lista.Count;
            Debug.Log($"{lista[indiceTarget].nome} ha {lista[indiceTarget].hp}hp prima dell'attacco");
            lista[i].Attack(lista[indiceTarget]);
            Debug.Log($"{lista[indiceTarget].nome} ha adesso {lista[indiceTarget].hp}hp dopo l'attacco");

            int danni = Random.Range(1, 21);
            Debug.Log($"{lista[i].nome} ha {lista[i].hp}hp prima di prendere danni");
            lista[i].TakeDamage(danni);
            Debug.Log($"{lista[i].nome} ha adesso {lista[i].hp}hp dopo aver preso danni");
        }
    }
} 
