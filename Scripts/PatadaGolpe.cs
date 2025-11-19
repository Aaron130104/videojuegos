using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PatadaGolpe : MonoBehaviour
{
    public int daño = 10;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Zombie"))
        {
            Debug.Log("🦵 Patada al zombie!");

            LogicaBarraDeVida barraVida = other.GetComponentInChildren<LogicaBarraDeVida>();
            if (barraVida != null)
            {
                barraVida.vidaActual -= daño;
            }
        }
    }
}
