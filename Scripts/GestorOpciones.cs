using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GestorOpciones : MonoBehaviour
{
    public static GestorOpciones instancia;
    public GameObject prefabOpciones;  // ← aquí iría el PanelOpciones como prefab

    private GameObject opcionesInstanciado;

    void Awake()
    {
        if (instancia == null)
        {
            instancia = this;
            DontDestroyOnLoad(gameObject);

            opcionesInstanciado = Instantiate(prefabOpciones);
            opcionesInstanciado.SetActive(false);
            DontDestroyOnLoad(opcionesInstanciado);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void MostrarOpciones()
    {
        opcionesInstanciado.SetActive(true);
    }

    public void OcultarOpciones()
    {
        opcionesInstanciado.SetActive(false);
    }
}
