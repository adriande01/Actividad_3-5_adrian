using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sc : MonoBehaviour
{
    // Definición de las variables de
    public int numeroEntero;
    public float numeroDecimal;
    public char caracter;

    [SerializeField]
    private  string cadenaDeTexto;
    private bool valorLogico;
    private Vector3 oldPostition;


    // Start is called before the first frame update
    void Start()
    {
        movementSpeed = 0;
        oldPostition = transform.position;
        Debug.Log("He sido creado");
        Vector3 nuevaPosicion; 
        // Asignación abreviada mediante new
        nuevaPosicion = new Vector3(2, 0.5f, 0);
        transform.position = nuevaPosicion;
    }

    // Update is called once per frame
    public float tiempoEntreFotogramas, fotogramasPorSegundo, movementSpeed;
    void Update()
    {
        tiempoEntreFotogramas = Time.deltaTime;
        fotogramasPorSegundo = 1 / tiempoEntreFotogramas;
        oldPostition = transform.position;
        transform.position += Vector3.right * tiempoEntreFotogramas;
        movementSpeed = transform.position.x - oldPostition.x;
    }



    private void OnApplicationQuit()
    {
        Debug.Log("Terminado");
    }
}
