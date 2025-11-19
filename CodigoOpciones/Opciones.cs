using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Opciones : MonoBehaviour
{
    public void Volver()
    {
        string escenaAnterior = GameManager.escenaAnterior;

        if (!string.IsNullOrEmpty(escenaAnterior))
        {
            // Si la escena anterior aún está cargada, solo cierra la escena de Opciones
            SceneManager.UnloadSceneAsync("Opciones");
            Time.timeScale = 1f;

             // 👇 Intenta encontrar y desactivar el menú de pausa si existe
            GameObject pausa = GameObject.Find("Pausa");
            if (pausa != null)
            {
                pausa.SetActive(false);
            }
        }
        else
        {
            // Si venías desde el menú principal, vuelve a cargarlo
            SceneManager.LoadScene("MenuPrincipal");
        }
    }
}
