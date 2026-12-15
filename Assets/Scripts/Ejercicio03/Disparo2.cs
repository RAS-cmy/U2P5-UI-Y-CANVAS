using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Disparo2 : MonoBehaviour
{
    GameObject posInicial;
    GameObject posFinal;
    GameObject canyon;
    private Rigidbody rb;
    private ForceMode modoFuerza = ForceMode.Impulse;
    private float potencia = 50;
    static public float potenciaFinal;
    private bool activar = false;



    public GameObject prefabBala;
    GameObject balaInstanciada;

    void Start()
    {
        posInicial = GameObject.Find("posInicial");
        posFinal = GameObject.Find("Cruceta");
        canyon = GameObject.Find("CañónObjeto");
    }

    private void OnMouseDown()
    {
        EmpezarCarga(); 
    }

    

    // Update is called once per frame
    void Update()
    {
        // Cambiamos el color del cañón de blanco a rojo cuando la bala está cerca
        int cerca = 10;

        if(activar == true)
        {
            potenciaFinal += potencia * Time.deltaTime;
        }
        if(potenciaFinal >= 100)
        {
            potenciaFinal = 100;
        }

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

        GameManager3.Potencia();

    }
    private void OnMouseUp()
    {
        Disparar();
    }

    public void EmpezarCarga()
    {
        activar = true;
    }

    public void Disparar()
    {
        Vector3 posicion = posInicial.transform.position;

        balaInstanciada = Instantiate(prefabBala, posicion, Quaternion.identity);

        rb = balaInstanciada.GetComponent<Rigidbody>();

        Vector3 direccion = posFinal.transform.position - posInicial.transform.position;
        direccion = direccion.normalized;

        if (rb != null)
        {
            rb.AddForce(direccion * potenciaFinal, modoFuerza);
        }

        activar = false;

        GameManager3.Potencia();

        potenciaFinal = 0;

        GameManager3.AumentarBala();
    }
}
