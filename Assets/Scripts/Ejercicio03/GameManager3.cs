using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager3 : MonoBehaviour
{
    static int numeroBalas;
    static public GameObject textoBalas;

    static int numeroAciertos;
    static public GameObject textoAciertos;

    static public GameObject textoPotencia;

    static public GameObject slider;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        numeroBalas = 0;
        textoBalas = GameObject.Find("NumeroBalas");

        numeroAciertos = 0;
        textoAciertos = GameObject.Find("Aciertos");

        textoPotencia = GameObject.Find("Potencia");

        slider = GameObject.Find("Slider");
    }

    // Update is called once per frame
    void Update()
    {        

    }
    static public void AumentarBala()
    {
        numeroBalas++;
        Debug.Log("Aumento las balas -> " + numeroBalas);

        TextMeshProUGUI textoCanva = textoBalas.GetComponent<TextMeshProUGUI>();

        textoCanva.text = "Balas: " + numeroBalas;
    }

    static public void Aciertos()
    {
        numeroAciertos++;
        Debug.Log("Aumento los aciertos -> " + numeroAciertos);

        TextMeshProUGUI textoCanvaAciertos = textoAciertos.GetComponent<TextMeshProUGUI>();

        textoCanvaAciertos.text = "Aciertos: " + numeroAciertos;
    }
    static public void Potencia()
    {
        
        TextMeshProUGUI textoCanvaPotencia = textoPotencia.GetComponent<TextMeshProUGUI>();

        textoCanvaPotencia.text = "Potencia: " + Disparo2.potenciaFinal.ToString("F0");

        Slider sliderPotencia = slider.GetComponent<Slider>();
        sliderPotencia.value = Disparo2.potenciaFinal;

    }
}
