using UnityEngine;

public class Canyon2 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    GameObject canyon;
    GameObject mira;
    void Start()
    {
        canyon = GameObject.Find("Cañón");
        mira = GameObject.Find("Cruceta");
    }

    // Update is called once per frame
    void Update()
    {
       canyon.transform.LookAt(mira.transform.position); 
    }
}
