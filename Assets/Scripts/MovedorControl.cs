using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovedorControl : MonoBehaviour
{
    public Transform[] bloques;
    public Vector3[] direcciones;
    public MeshRenderer[] renderers;
    public Camera cam;

     void Awake()
    {
        // Inicializar meshRender
        if(renderers.Length == 4)
        {
            // Elemento 0: Rojo
            renderers[0].material.color = Color.red;

            // Elemento 1: Verde
            renderers[1].material.color = Color.green;

            // Elemento 2: Azul
            renderers[2].material.color = Color.blue;

            // Elemento 3: Amarillo
            renderers[3].material.color = Color.yellow;
        }
        else
        {
            // Mensaje de advertencia si no se asignan suficientes objetos
            Debug.LogWarning("Necesitas asignar al menos 4 MeshRenders al inspector");
        }

    }
    void Start()
    {
        direcciones = new Vector3[] { Vector3.right, Vector3.left, Vector3.right, Vector3.left };
    }
    void Update()
    {
        Light luz = FindObjectOfType<Light>();
        if( luz != null )
        {
            luz.color = Color.red;
        }
        else
        {
            luz.color= Color.blue;
        }

        for (int i = 0; i < bloques.Length; i++)
        {
            //bloques[i].position += Vector3.right * Time.deltaTime;
            bloques[i].position += (i + 1) * direcciones[i] * Time.deltaTime;
            if (bloques[i].position.x < -4)
            {
                direcciones[i] = Vector3.right;
            }
            else if (bloques[i].position.x > 4)
            {
                direcciones[i] = Vector3.left;
            }
        }

        
    }

}
