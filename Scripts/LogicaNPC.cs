using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;


public class LogicaNPC : MonoBehaviour
{
    public GameObject simboloMision;
    public LogicaPersonaje1 jugador;
    public GameObject panelNPC;
    public GameObject panelNPC2;
    public GameObject panelNPCMision;
    public TextMeshProUGUI textoMision; 
    public bool jugadorCerca;
    public bool aceptarMision;
    public GameObject[] objetivos;
    public int numDeObjetivos;
    public GameObject botondeMision;

    public GameObject controladorZombies; // ← Arrástralo desde el Inspector


    // Start is called before the first frame update
    void Start()
    {
        numDeObjetivos = objetivos.Length;
        textoMision.text = "";
        jugador = GameObject.FindGameObjectWithTag("Player").GetComponent<LogicaPersonaje1>();
        simboloMision.SetActive(true);
        panelNPC.SetActive(false);

    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.L) && aceptarMision== false && jugador.puedoSaltar == true)
        {
            Vector3 posicionJugador = new Vector3(transform.position.x, jugador.gameObject.transform.position.y, transform.position.z);
            jugador.gameObject.transform.LookAt(posicionJugador);   

            jugador.anim.SetFloat("VelX", 0);
            jugador.anim.SetFloat("VelY", 0);
            jugador.enabled = false;
            panelNPC.SetActive(false);
            panelNPC2.SetActive(true);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            jugadorCerca = true;
            if(aceptarMision == false)
            {
                panelNPC.SetActive(true);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if(other.tag == "Player")
        {
            jugadorCerca = false;

            panelNPC.SetActive(false);
            panelNPC2.SetActive(false);
        }
    }

    public void No()
    {
        jugador.enabled = true;
        panelNPC2.SetActive(false);
        panelNPC.SetActive(true);
    }

    public void Si()
    {
        jugador.enabled = true;
        aceptarMision = true;

        for (int i = 0; i < objetivos.Length; i++)
        {
            objetivos[i].SetActive(true);
        }

        jugadorCerca = false;
        simboloMision.SetActive(false);
        panelNPC.SetActive(false);
        panelNPC2.SetActive(false);
        panelNPCMision.SetActive(true);

        string nombreEscena = SceneManager.GetActiveScene().name;

        if (nombreEscena == "SampleScene") // Primer nivel: eliminar zombies
        {
            if (controladorZombies != null && controladorZombies.activeInHierarchy)
            {
                LogicaObjetivosZombies logicaZ = controladorZombies.GetComponent<LogicaObjetivosZombies>();
                if (logicaZ != null)
                {
                    logicaZ.ActualizarTexto();
                }
            }
        }
        else if (nombreEscena == "Nivel2") // Segundo nivel: recolectar esferas
        {
            ActualizarTextoEsferas();
        }
        else if (nombreEscena == "NivelFinal") // Tercer nivel: jefe zombi
        {
            textoMision.text = "Mata al jefe zombi\nRestantes: 1";
        }
        else
        {
            textoMision.text = "Misión activa...";
        }
    }

    public void ActualizarTextoEsferas()
    {
        textoMision.text = "Obtén las esferas rojas" + "\n Restantes: " + numDeObjetivos;
        Debug.Log("✅ Texto de esferas actualizado: " + textoMision.text);    
    }
}
