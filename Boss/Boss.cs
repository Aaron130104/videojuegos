using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss : MonoBehaviour
{
    private LogicaPersonaje1 logicaJugador;
    
    public int rutina;
    public float cronometro;
    public Animator anim;
    public Quaternion angulo; 
    public float grado;

    public GameObject target;
    public bool atacando;

    public Collider manoCollider;
    
    // Sonidos de ataque
    public AudioClip[] sonidosAtaque;
    private AudioSource audioZombie;

    public AudioSource audioAmbiente;
    public float distanciaActivarAudio = 10f;

    // 👇 NUEVO: Vida y estado de muerte
    public int vida = 100;
    public bool estaMuerto = false;

    public LogicaObjetivoFinal controladorZombies;

    public GameObject zombiePrefab1;
    public GameObject zombiePrefab2; // Por ejemplo: zombie rápido
    public Transform[] puntosInvocacion; // Puedes asignar varios puntos desde el inspector
    public float tiempoEntreInvocaciones = 10f;
    private float contadorInvocacion;


    void Start()
    {
        logicaJugador = GameObject.Find("Personaje 1").GetComponent<LogicaPersonaje1>();


        manoCollider.enabled = false;
        anim = GetComponent<Animator>();
        target = GameObject.Find("Personaje 1");

        audioZombie = GetComponent<AudioSource>();

    }

    void Update()
    {
        if (estaMuerto)
        {
            anim.SetBool("walk", false);
            anim.SetBool("run", false);
            anim.SetBool("attack", false);
            atacando = false;
            return;
        }

        if (logicaJugador == null || logicaJugador.estaMuerto)
        {
            // Volver al modo patrulla
            anim.SetBool("attack", false);
            anim.SetBool("run", false);

            cronometro += 1 * Time.deltaTime;

            if (cronometro >= 4)
            {
                rutina = Random.Range(0, 2);
                cronometro = 0;
            }
            switch (rutina)
            {
                case 0:
                    anim.SetBool("walk", false);
                    break;
                case 1:
                    grado = Random.Range(0, 360);
                    angulo = Quaternion.Euler(0, grado, 0);
                    rutina++;
                    break;
                case 2:
                    transform.rotation = Quaternion.RotateTowards(transform.rotation, angulo, 0.5f);
                    transform.Translate(Vector3.forward * 1 * Time.deltaTime);
                    anim.SetBool("walk", true);
                    break;
            }
            return;
        }


        Comportamiento_Enemigo();

        float distancia = Vector3.Distance(transform.position, target.transform.position);

        if (distancia <= distanciaActivarAudio)
        {
            if (!audioAmbiente.isPlaying)
            {
                audioAmbiente.Play();
            }
        }
        else
        {
            if (audioAmbiente.isPlaying)
            {
                audioAmbiente.Stop();
            }
        }

        contadorInvocacion += Time.deltaTime;
        if (!estaMuerto && contadorInvocacion >= tiempoEntreInvocaciones)
        {
            InvocarZombie();
            contadorInvocacion = 0;
        }

    }

    public void Comportamiento_Enemigo()
    {
        if (estaMuerto) return; // 👈 Evita que siga moviéndose o atacando si está muerto


        if(Vector3.Distance(transform.position, target.transform.position) > 15) //DETECTA AL JUGADOR EN UN RANGO DE 15
        {
            anim.SetBool("run", false);
            cronometro += 1* Time.deltaTime;

            if (cronometro >= 4)
            {
                rutina = Random.Range(0, 2);
                cronometro = 0;
            }
            switch (rutina)
            {
                case 0:
                    anim.SetBool("walk", false);
                    break;
                case 1:
                    grado = Random.Range(0, 360);
                    angulo = Quaternion.Euler(0, grado, 0);
                    rutina ++;
                    break;
                case 2:
                    transform.rotation = Quaternion.RotateTowards(transform.rotation, angulo, 0.5f);
                    transform.Translate(Vector3.forward * 1 * Time.deltaTime);
                    anim.SetBool("walk", true);
                    break;
            }
        }
        else
        {
            RaycastHit hit;
            Vector3 direccion = (target.transform.position - transform.position).normalized;
            float distanciaJugador = Vector3.Distance(transform.position, target.transform.position);

            if (distanciaJugador > 2.5f && !atacando && Physics.Raycast(transform.position + Vector3.up, direccion, out hit, 15f))
            {
                if (hit.collider.gameObject == target)
                {
                    var lookPos = target.transform.position - transform.position;
                    lookPos.y = 0;
                    var rotation = Quaternion.LookRotation(lookPos);
                    transform.rotation = Quaternion.RotateTowards(transform.rotation, rotation, 2);
                    anim.SetBool("walk", false);

                    anim.SetBool("run", true);
                    transform.Translate(Vector3.forward * 8 * Time.deltaTime); //CAMBIAR LA VELOCIDAD DEL ZOMBI AL CORRER

                    anim.SetBool("attack", false);
                } 
            }
            else
            {
                // Hacer que mire hacia el jugador incluso si ya está cerca
                var lookPos = target.transform.position - transform.position;
                lookPos.y = 0;
                var rotation = Quaternion.LookRotation(lookPos);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, rotation, 2);

                
                anim.SetBool("walk", false);
                anim.SetBool("run", false); 

                anim.SetBool("attack", true);
                atacando = true;
                if (!audioZombie.isPlaying && sonidosAtaque.Length > 0)
                {
                    int i = Random.Range(0, sonidosAtaque.Length);
                    audioZombie.PlayOneShot(sonidosAtaque[i]);
                }
            }
            
        }  

    }
    public void Final_Ani()
    {
        anim.SetBool("attack", false);
        atacando = false;
    }

    public void ActivarDaño()
    {
        manoCollider.enabled = true;
    }

    public void DesactivarDaño()
    {
        manoCollider.enabled = false;
    }

    // 👇 NUEVO: Método para recibir daño
    public void RecibirDaño(int daño)
    {
        if (estaMuerto) return;

        vida -= daño;

        if (vida <= 0)
        {
            Morir();
        }
    }

    // 👇 NUEVO: Método para morir
    public void Morir()
    {
        estaMuerto = true;
        anim.SetTrigger("Morir");

        // Desactiva cosas pero NO destruyas aún
        manoCollider.enabled = false;
        GetComponent<Collider>().enabled = false;

         // 👇 Avisar al controlador que murió un zombie
        if (controladorZombies != null)
        {
            controladorZombies.JefeEliminado();
        }

        // Esperar 3 segundos antes de destruir
        StartCoroutine(DestruirZombieDespues());
    }

    IEnumerator DestruirZombieDespues()
    {
        yield return new WaitForSeconds(3f); // duración de la animación de muerte
        Destroy(gameObject);
    }

    public void InvocarZombie()
    {
        if (puntosInvocacion.Length == 0) return;

        int indice = Random.Range(0, puntosInvocacion.Length);
        Transform punto = puntosInvocacion[indice];

        int tipoZombie = Random.Range(0, 2); // 0 o 1

        GameObject prefabElegido = (tipoZombie == 0) ? zombiePrefab1 : zombiePrefab2;

        if (prefabElegido != null)
        {
            Instantiate(prefabElegido, punto.position, Quaternion.identity);
        }
    }
}
