using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LogicaPersonaje1 : MonoBehaviour
{
    public int velCorrer;

    public GameObject panelGameOver;

    public int vida = 100;
    public bool estaMuerto = false;

    public Collider colliderEspadaActual; // arrástrala en el inspector
    public bool conArma;

    public int fuerzaExtra = 0;

    public float velocidadMovimiento = 5.0f;
    public float velocidadRotacion = 200.0f;

    //cambio de collider
    public CapsuleCollider colParado;
    public CapsuleCollider colAgachado;
    public GameObject cabeza;
    public LogicaCabeza logicaCabeza;
    public bool estoyAgachado;

    public Animator anim;
    public float x, y;

    public Rigidbody rb;
    public float fuerzaDeSalto = 8f;
    public bool puedoSaltar;

    public float velocidadInicial;
    public float velocidadAgachado;

    public bool estoyAtacando;
    public bool avanzoSolo;
    public float impulsoDeGolpe = 10f;

    public int nivelPersonaje;

    public Collider colliderPuño;
    public Collider colliderPiernaDerecha;
    public Collider colliderPiernaIzquierda;



    // Start is called before the first frame update
    void Start()
    {
        colliderPuño.enabled = false;

        puedoSaltar = false;
        anim = GetComponent<Animator>();

        velocidadInicial = velocidadMovimiento;
        velocidadAgachado = velocidadMovimiento * 0.5f;
    }

    void FixedUpdate()
    {
        if(!estoyAtacando)
        {
            transform.Rotate(0, x*Time.deltaTime * velocidadRotacion, 0);
            transform.Translate(0, 0, y * Time.deltaTime * velocidadMovimiento);
        }

        if(avanzoSolo)
        {
            rb.velocity = transform.forward * impulsoDeGolpe;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKey(KeyCode.LeftShift)&& !estoyAgachado && puedoSaltar &&!estoyAtacando)
        {
            velocidadMovimiento = velCorrer;
            if(y > 0)
            {
                anim.SetBool("correr", true);
            }
            else
            {
                anim.SetBool("correr", false);
            }
        }
        else
        {
            anim.SetBool("correr", false);
            
            if(estoyAgachado)
            {
                velocidadMovimiento = velocidadAgachado;
            }
            else if (puedoSaltar)
            {
                velocidadMovimiento = velocidadInicial;
            }
        }

        x = Input.GetAxis("Horizontal");
        y = Input.GetAxis("Vertical");
        
        if(Input.GetKeyDown(KeyCode.Return) && puedoSaltar && !estoyAtacando)
        {
            if (conArma)
            {
                anim.SetTrigger("attacksword"); // Animación con espada
            }
            else
            {
                anim.SetTrigger("golpeo"); // Animación puño
            }
            estoyAtacando = true;      
        }

        if (Input.GetKeyDown(KeyCode.Z) && puedoSaltar && !estoyAtacando)
        {
            if (conArma)
            {
                anim.SetTrigger("attacksword2"); // Segunda animación con espada
            }
            else
            {
                anim.SetTrigger("golpe2"); // Animación puño 2
            }
            estoyAtacando = true;
        }

        if (Input.GetKeyDown(KeyCode.X) && puedoSaltar && !estoyAtacando)
        {
            anim.SetTrigger("patada1");
            estoyAtacando = true;
        }

        if (Input.GetKeyDown(KeyCode.C) && puedoSaltar && !estoyAtacando)
        {
            anim.SetTrigger("patada2");
            estoyAtacando = true;
        }


        anim.SetFloat("VelX", x);
        anim.SetFloat("VelY", y);   

        if(puedoSaltar)
        {
            if(!estoyAtacando)
            {
                if(Input.GetKeyDown(KeyCode.Space))
                {
                    anim.SetBool("salte", true);
                    rb.AddForce(new Vector3(0, fuerzaDeSalto, 0), ForceMode.Impulse);
                }

                if(Input.GetKey(KeyCode.LeftControl))
                {
                    anim.SetBool("agachado", true);
                    //velocidadMovimiento = velocidadAgachado; 

                    //cambio de collider
                    colAgachado.enabled = true;
                    colParado.enabled = false;

                    cabeza.SetActive(true);
                    estoyAgachado = true;
                }
                else
                {
                    if(logicaCabeza.contadorDeColisiones <= 0)
                    {
                        anim.SetBool("agachado", false);
                        //velocidadMovimiento = velocidadInicial;

                        //cambio de collider
                        cabeza.SetActive(false);
                        colAgachado.enabled = false;
                        colParado.enabled = true;
                        estoyAgachado = false;
                    }
                    
                }
            }

            anim.SetBool("tocoSuelo", true);
        }
        else
        {
            EstoyCayendo();
        }

    }
    public void EstoyCayendo()
    {
        //Caer rapido
        rb.AddForce(fuerzaExtra * Physics.gravity);

        anim.SetBool("salte", false);
        anim.SetBool("tocoSuelo", false);
    }

    public void DejarDeGolpear()
    {
        estoyAtacando = false;
        avanzoSolo = false;
        
    }

    public void AvanzoSolo()
    {
        avanzoSolo = true;
    }

    public void DejoDeAvanzar()
    {
        avanzoSolo = false;       
    }

    public void ActivarPuño()
    {
        colliderPuño.enabled = true;
    }

    public void DesactivarPuño()
    {
        colliderPuño.enabled = false;
    }

    public void ActivarPiernaDerecha()
    {
        colliderPiernaDerecha.enabled = true;
    }

    public void DesactivarPiernaDerecha()
    {
        colliderPiernaDerecha.enabled = false;
    }

    public void ActivarPiernaIzquierda()
    {
        colliderPiernaIzquierda.enabled = true;
    }

    public void DesactivarPiernaIzquierda()
    {
        colliderPiernaIzquierda.enabled = false;
    }

    public void ActivarEspada()
    {
        if (colliderEspadaActual != null)
            colliderEspadaActual.enabled = true;
    }    

    public void DesactivarEspada()
    {
        if (colliderEspadaActual != null)
            colliderEspadaActual.enabled = false;
    }

    public void RecibirDaño(int daño)
    {
        if (estaMuerto) return;

        vida -= daño;

        if (vida <= 0)
        {
            Morir();
        }
    }

    public void Morir()
    {
        estaMuerto = true;

        // Activar animación de muerte
        anim.SetTrigger("Morir");

        // Desactivar control del personaje
        this.enabled = false;

        // Opcional: Desactivar colisiones o físicas
        rb.velocity = Vector3.zero;
        rb.isKinematic = true; // Evita que se siga moviendo o caiga más

        panelGameOver.SetActive(true);


    }

    
}
