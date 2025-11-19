using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; 

public class MainMenu : MonoBehaviour
{

    public void EscenaJuego()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void CargarNivel(string nombreNivel)
    {
        SceneManager.LoadScene(nombreNivel);
    }

    public void Salir()
    {
        Application.Quit();
    }

    public void IrAOpciones()
    {
        Time.timeScale = 1f; // Por si estás en pausa
        GameManager.escenaAnterior = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene("Opciones", LoadSceneMode.Additive); // Carga aditiva
    }
}
