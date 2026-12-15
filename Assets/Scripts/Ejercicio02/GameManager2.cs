using TMPro;
using UnityEngine;

public class GameManager2 : MonoBehaviour
{
    int numeroBalas;

    public TextMeshProUGUI textoBalas;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        numeroBalas = 0;
        textoBalas.text = "Balas: 0";
    }

    // Update is called once per frame
    void Update()
    {
        // esto a cruceta.cs
        

    }
    public void AumentarBala()
    {
        numeroBalas++;
        Debug.Log("Aumento las balas -> " + numeroBalas);

        textoBalas.text = "Balas: " + numeroBalas;
    }

    public void ResetearBalas()
    {
    }
}
