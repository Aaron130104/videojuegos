using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LogicaBarraDeVida : MonoBehaviour
{
    
    public int VidaMax;
    public float vidaActual;
    public Image imagenBarraDeVida;
    // Start is called before the first frame update
    void Start()
    {
        vidaActual = VidaMax;
    }

    // Update is called once per frame
    void Update()
    {
        RevisarVida();

        // Cuando llegue a 0 su vida, desaparece o muere
        //if(vidaActual <= 0)
        //{
         //   gameObject.SetActive(false);
        //}

        if (vidaActual <= 0)
        {
            Zombie zombie = GetComponentInParent<Zombie>();
            if (zombie != null && !zombie.estaMuerto)
            {
                zombie.Morir();
            }

            Boss jefe = GetComponentInParent<Boss>();
            if (jefe != null && !jefe.estaMuerto)
            {
                jefe.Morir();
            }

            LogicaPersonaje1 personaje = GetComponentInParent<LogicaPersonaje1>();
            if (personaje != null && !personaje.estaMuerto)
            {
                personaje.Morir();
            }
        }
        
    }

    public void RevisarVida()
    {
        imagenBarraDeVida.fillAmount = vidaActual / VidaMax;
    }
}
