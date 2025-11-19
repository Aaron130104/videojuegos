using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LogicaSeguirCamara : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
    }

    void LateUpdate()
    {
        transform.LookAt(Camera.main.transform);
        transform.Rotate(0, 180, 0); // Corrige la dirección porque la UI mira hacia atrás
    }
        
    
}
