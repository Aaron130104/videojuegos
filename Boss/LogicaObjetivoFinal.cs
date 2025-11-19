using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class LogicaObjetivoFinal : MonoBehaviour
{
     public int jefesTotales = 1;
    public TextMeshProUGUI textoMision;
    public GameObject botondeMision;

    public LogicaPersonaje1 logicaPersonaje1;

    void Start()
    {
        textoMision.text = "Mata al jefe zombi" + 
                         "\n Restantes: " + jefesTotales;
    }

    public void JefeEliminado()
    {
        jefesTotales--;

        textoMision.text = "Mata al jefe zombi" + 
                        "\n Restantes: " + jefesTotales;

        if (jefesTotales <= 0)
        {
            logicaPersonaje1.nivelPersonaje++;
            textoMision.text = "¡Misión Completada!";
            botondeMision.SetActive(true);
            StartCoroutine(CambiarEscena());

        }

        IEnumerator CambiarEscena()
        {
            yield return new WaitForSeconds(5f);
            SceneManager.LoadScene("PantallaFinal"); // 👈 asegúrate de que esta escena esté agregada en el Build Settings
        }
    }
}
