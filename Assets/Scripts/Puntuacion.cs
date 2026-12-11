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
        // Solo suma mientras la nave siga viva
        if (nave != null && nave.activeInHierarchy)
        {
            puntos += puntosPorSegundo * Time.deltaTime;
        }

        texto.text = "Puntuación: " + Mathf.FloorToInt(puntos);
    }

    // Suma instantánea, sin animación
    public void Sumar(int cantidad)
    {
        puntos += cantidad;
    }

    // Resta puntos solo si hay suficientes. Devuelve true si se ha podido gastar
    public bool TryGastar(int cantidad)
    {
        if (Mathf.FloorToInt(puntos) < cantidad) return false;

        puntos -= cantidad;
        return true;
    }
}