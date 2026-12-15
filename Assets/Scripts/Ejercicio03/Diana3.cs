using Unity.VisualScripting;
using UnityEngine;

public class Diana3 : MonoBehaviour
{
    GameObject diana;
    GameObject[] posiciones;
    int posicionAleatoria;
    int ultimaPosicion;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        diana = GameObject.Find("Diana");
        ultimaPosicion = -1;
    }


    private void OnCollisionEnter(Collision collision)
    {
        GameObject colisionador = collision.gameObject;
        Destroy(colisionador);

        posiciones = GameObject.FindGameObjectsWithTag("Posicion");

        posicionAleatoria = Random.Range(0, posiciones.Length);

        while (posicionAleatoria == ultimaPosicion)
        {
            posicionAleatoria = Random.Range(0, posiciones.Length);

        }
        ultimaPosicion = posicionAleatoria;

        diana.transform.position = posiciones[posicionAleatoria].transform.position;

        GameManager3.Aciertos();

    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
