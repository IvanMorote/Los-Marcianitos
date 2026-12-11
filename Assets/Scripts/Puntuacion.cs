using UnityEngine;
using TMPro;

[RequireComponent(typeof(TMP_Text))]
public class Puntuacion : MonoBehaviour
{
    public static Puntuacion Instancia { get; private set; }

    [SerializeField] private GameObject nave;
    [SerializeField] private float puntosPorSegundo = 20f;

    private TMP_Text texto;
    private float puntos;

    void Awake()
    {
        Instancia = this;
        texto = GetComponent<TMP_Text>();
    }

    void Update()
    {
        if (nave != null && nave.activeInHierarchy)
        {
            puntos += puntosPorSegundo * Time.deltaTime;
        }

        texto.text = "Puntuación: " + Mathf.FloorToInt(puntos);
    }
    public void Sumar(int cantidad)
    {
        puntos += cantidad;
    }
    public bool TryGastar(int cantidad)
    {
        if (Mathf.FloorToInt(puntos) < cantidad) return false;

        puntos -= cantidad;
        return true;
    }
}