using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CogerArma : MonoBehaviour
{
    public GameObject[] armas; 
    public LogicaPersonaje1 logicaPersonaje1;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Q))
        {
            DesactivarArma();
        }
    }

    public void ActivarArma(int numero)
    {
        for(int i = 0; i < armas.Length; i++)
        {
            armas[i].SetActive(false);
        }

        armas[numero].SetActive(true);

        // ✅ Asignar el collider de la espada activa al personaje
        Collider colEspada = armas[numero].GetComponent<Collider>();
        if (colEspada != null)
        {
            logicaPersonaje1.colliderEspadaActual = colEspada;
        }

        logicaPersonaje1.conArma = true;
    }

    public void DesactivarArma()
    {
        for(int i = 0; i < armas.Length; i++)
        {
            armas[i].SetActive(false);
        }

        logicaPersonaje1.conArma = false;
    }
}
