using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScriptAbstract : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        List<ProiettileAbstract> lista = new List<ProiettileAbstract>();
        lista.Add(new FrecciaAbstract(2.5f, 25f, 3));
        lista.Add(new PallaMagicaAbstract(5f, 10f, 15));

        for (int i = 0; i < lista.Count; i++)
        {
            lista[i].Lancia();
        }
    }
}
