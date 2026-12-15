using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class DisparoAleatorio : MonoBehaviour
{
    GameObject posInicial;
    GameObject posFinal;
    GameObject canyon;
    private Rigidbody rb;
    private float fuerza;
    private ForceMode modoFuerza = ForceMode.Impulse;
    public GameObject prefabBala;
    GameObject balaInstanciada;
    int escala;




    void Start()
    {
        posInicial = GameObject.Find("posInicial");
        posFinal = GameObject.Find("posFinal");
        canyon = GameObject.Find("Cañón");
    }

    // Update is called once per frame
    void Update()
    {
        // Cambiamos el color del cañón de blanco a rojo cuando la bala está cerca
        int cerca = 10;


        if (balaInstanciada != null)
        {
            Vector3 posicionBala;
            posicionBala = balaInstanciada.transform.position;
            Vector3 posicionCanyon;
            posicionCanyon = canyon.transform.position;
            float distancia = Vector3.Distance(posicionBala, posicionCanyon);

            if (distancia < cerca)
            {
                canyon.GetComponent<MeshRenderer>().material.color = Color.red;
            }
            else
            {
                canyon.GetComponent<MeshRenderer>().material.color = Color.white;
            }
            // Comprobar la distancia entre la última bala instanciada (balaInstanciada)
            // y la posición del cañon (canyon) para colorear o no dicho cañón
        }
    }
    

    private void OnMouseDown()
    {
        escala = Random.Range(1, 4);
        fuerza = Random.Range(10, 61);

        Color[] listaColores = { Color.red, Color.purple, Color.yellow, Color.blue, Color.green };
        Vector3 posicion = posInicial.transform.position;
        Vector3 escalaRandom = new Vector3(escala, escala, escala);

        balaInstanciada = Instantiate(prefabBala, posicion, Quaternion.identity);

        rb = balaInstanciada.GetComponent<Rigidbody>();
        balaInstanciada.transform.localScale = escalaRandom;
        Color colorElegido = listaColores[ Random.Range(0,listaColores.Length)];
        balaInstanciada.GetComponent<MeshRenderer>().material.color = colorElegido;

        Vector3 direccion = posFinal.transform.position - posInicial.transform.position;
        direccion = direccion.normalized;

        rb.AddForce(direccion * fuerza, modoFuerza);
    



        // Añadir  fuerza en el vector dirección
        //AddForce(...)

        // Tenemos que avisar al GameManager para que incremente el número de balas en 1, y lo muestre en el canvas
        GameManager.IncNumBalas();
    }

}
