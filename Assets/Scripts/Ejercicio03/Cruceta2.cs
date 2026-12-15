using UnityEngine;

public class Cruceta2 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    GameObject cruceta;
    Vector3 posicion;
   
    void Start()
    {
        cruceta = GameObject.Find("Cruceta");
        posicion = cruceta.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey("a"))
        {
            Debug.Log("pulsada tecla A");
            if(posicion.z <= -16)
            {
                posicion.z = -16;
            }
            else
            {
                posicion = new Vector3(posicion.x, posicion.y, posicion.z - 0.1f);
                cruceta.transform.position = posicion;
            }
            
        }
        if (Input.GetKey("d"))
        {
            Debug.Log("pulsada tecla D");
            if (posicion.z >= 15)
            {
                posicion.z = 15;
            }
            else
            {
                posicion = new Vector3(posicion.x, posicion.y, posicion.z + 0.1f);
                cruceta.transform.position = posicion;
            }
        }
        if (Input.GetKey("w"))
        {
            Debug.Log("pulsada tecla W");
            if (posicion.y >= 13)
            {
                posicion.y = 13;
            }
            else
            {
                posicion = new Vector3(posicion.x, posicion.y + 0.1f, posicion.z);
                cruceta.transform.position = posicion;
            }
            
        }
        if (Input.GetKey("s"))
        {
            Debug.Log("pulsada tecla S");
            if (posicion.y <= 0.5f)
            {
                posicion.y = 0.5f;
            }
            else
            {
                posicion = new Vector3(posicion.x, posicion.y - 0.1f, posicion.z);
                cruceta.transform.position = posicion;
            }
            
        }
    }
}
