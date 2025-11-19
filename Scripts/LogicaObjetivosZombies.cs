using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;


public class LogicaObjetivosZombies : MonoBehaviour
{
    public int zombiesTotales;
    public TextMeshProUGUI textoMision;
    public GameObject botondeMision;

    public LogicaPersonaje1 logicaPersonaje1;

    void Start()
    {
        ActualizarTexto();
    }

    public void ZombieEliminado()
    {
        zombiesTotales--;
        ActualizarTexto();

        if (zombiesTotales <= 0)
        {
            textoMision.text = "¡Misión completada!";
            botondeMision.SetActive(true);
            logicaPersonaje1.nivelPersonaje++;

            // Espera 3 segundos y luego cambia de escena
            StartCoroutine(CambiarEscena());
        }

        IEnumerator CambiarEscena()
        {
            yield return new WaitForSeconds(5f);
            SceneManager.LoadScene("Nivel2");
        }
    }

    public void ActualizarTexto()
    {
        textoMision.text = "Elimina a los zombies" + "\n Restantes: " + zombiesTotales;
    }
}
