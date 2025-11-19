using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class PausaMenu : MonoBehaviour
{
    public GameObject panelPausa;
    private bool juegoPausado = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (juegoPausado)
            {
                Reanudar();
            }
            else
            {
                Pausar();
            }
        }
    }

    public void Reanudar()
    {
        panelPausa.SetActive(false);
        Time.timeScale = 1f;
        juegoPausado = false;
    }

    public void Pausar()
    {
        panelPausa.SetActive(true);
        Time.timeScale = 0f;
        juegoPausado = true;
    }

    public void IrAOpciones()
    {
        // 👉 Desactiva el panel de pausa antes de ir a Opciones
        if (panelPausa != null)
            panelPausa.SetActive(false);

        Time.timeScale = 0f; // Pausa el juego si quieres
        GameManager.escenaAnterior = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene("Opciones", LoadSceneMode.Additive); // 🔥 Carga sin reiniciar
    }

    public void IrAMenuPrincipal()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenuPrincipal"); // también el nombre exacto
    }
}
