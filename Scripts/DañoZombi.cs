using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DañoZombi : MonoBehaviour
{
    public int daño = 10;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) // El personaje debe tener ese tag
        {
            Debug.Log("🧟 Zombie golpeó al jugador!");

            LogicaBarraDeVida barraJugador = other.GetComponentInChildren<LogicaBarraDeVida>();
            if (barraJugador != null)
            {
                barraJugador.vidaActual -= daño;
            }
        }
    }
}
