using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Script : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        List<Proiettile> lista = new List<Proiettile>();
        lista.Add(new Proiettile(15f, 287f));
        lista.Add(new Freccia(2.5f, 25f, 3));
        lista.Add(new PallaMagica(5f, 10f, 15));

        for (int i = 0; i < lista.Count; i++)
        {
            lista[i].Lancia();
        }
    }
}
