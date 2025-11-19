using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GolpeJugador : MonoBehaviour
{
    public int daño = 8;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Zombie"))
        {
            Debug.Log("💥 Golpeó al zombie!");

            LogicaBarraDeVida barraVida = other.GetComponentInChildren<LogicaBarraDeVida>();
            if (barraVida != null)
            {
                barraVida.vidaActual -= daño;
            }
        }
    }
    

}
