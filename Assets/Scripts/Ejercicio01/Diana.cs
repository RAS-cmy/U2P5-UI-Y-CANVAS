using UnityEngine;

public class Diana : MonoBehaviour
{
    int estadosDiana;
    GameObject diana;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        diana = GameObject.Find("Diana");
    }
    

    private void OnCollisionEnter(Collision collision)
    {
        estadosDiana++;
        GameObject colisionador = collision.gameObject;

        Destroy(colisionador);
        GameManager.DecNumBalas();

        if (estadosDiana == 1)
        {
            diana.GetComponent<MeshRenderer>().material.color = Random.ColorHSV();
        }else if(estadosDiana == 3)
        {
            Destroy(diana);
        }

    }
    // Update is called once per frame
    void Update()
    {
        if (estadosDiana == 2)
        {
            diana.transform.eulerAngles = new Vector3(diana.transform.eulerAngles.x,diana.transform.eulerAngles.y + 1, diana.transform.eulerAngles.z);
        }
    }
}
