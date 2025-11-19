using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CamaraTerceraPersona : MonoBehaviour
{
    public Transform objetivo; // El jugador
    public Vector3 offset = new Vector3(0, 2, -4); // Altura y distancia detrás
    public float suavizado = 10f;
    public LayerMask capaObstaculos; // Asigna en el Inspector (por ejemplo, paredes)

    void LateUpdate()
    {
        Vector3 posicionDeseada = objetivo.position + objetivo.TransformDirection(offset);
        RaycastHit hit;

        // Lanza un raycast desde el jugador hacia la cámara
        if (Physics.Linecast(objetivo.position, posicionDeseada, out hit, capaObstaculos))
        {
            // Si hay una pared, coloca la cámara en el punto de impacto
            posicionDeseada = hit.point;
        }

        // Mueve suavemente la cámara a la posición deseada
        transform.position = Vector3.Lerp(transform.position, posicionDeseada, Time.deltaTime * suavizado);
        transform.LookAt(objetivo);
    }
}
