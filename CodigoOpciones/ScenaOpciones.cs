using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenaOpciones : MonoBehaviour
{
    public void Volver()
    {
        string origen = PlayerPrefs.GetString("origenOpciones");

        if (origen == "MenuPrincipal")
        {
            SceneManager.LoadScene("MenuPrincipal");
        }
    }
}
