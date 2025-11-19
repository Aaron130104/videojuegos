using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; // 👈 Añade esta línea


public class LogicaEsferasRojas : MonoBehaviour
{
    public LogicaNPC logicaNPC;

    void OnTriggerEnter(Collider col)
    {
        if(col.tag == "Player")
        {
            logicaNPC.numDeObjetivos--;
            logicaNPC.textoMision.text = "Obten las esferas rojas" + 
                                        "\n Restantes: " +  logicaNPC.numDeObjetivos;
            if(logicaNPC.numDeObjetivos <= 0)
            {
                logicaNPC.textoMision.text = "Mision Completada";
                logicaNPC.botondeMision.SetActive(true);

                // 👇 CAMBIAR DE ESCENA DESPUÉS DE 5 SEGUNDOS (opcional)
                logicaNPC.StartCoroutine(CambiarEscenaFinal());
            }
            transform.parent.gameObject.SetActive(false);
        }

        // 👇 NUEVO: Corrutina para cambiar de escena
        IEnumerator CambiarEscenaFinal()
        {
            yield return new WaitForSeconds(5f); // Espera 2 segundos antes de cambiar
            SceneManager.LoadScene("NivelFinal"); // Usa el nombre exacto de tu escena
        }
    }
}
