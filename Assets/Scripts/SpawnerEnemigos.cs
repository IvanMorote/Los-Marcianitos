using System.Collections.Generic;
using UnityEngine;

public class SpawnerEnemigos : MonoBehaviour
{
    [Header("Enemigos")]
    [SerializeField] private GameObject enemigoA;
    [SerializeField] private GameObject enemigoB;
    [SerializeField] private GameObject enemigoC;
    [SerializeField] private float probA = 40f;
    [SerializeField] private float probB = 35f;
    [SerializeField] private float probC = 25f;

    [Header("Tiempo entre spawns")]
    [SerializeField] private float esperaMin = 0.7f;
    [SerializeField] private float esperaMax = 1.5f;

    [Header("Oleadas (en segundos)")]
    [SerializeField] private float tiempoDosEnemigos = 90f;
    [SerializeField] private float tiempoTresEnemigos = 180f;
    [SerializeField] private float separacionMinima = 1.5f;

    private Collider2D zona;
    private float tiempoJuego;
    private float temporizador;

    void Awake()
    {
        zona = GetComponent<Collider2D>();
        zona.isTrigger = true; // solo marca la zona, no choca con nada

        if (enemigoA == null || enemigoB == null || enemigoC == null)
            Debug.LogError("SpawnerEnemigos: faltan prefabs de enemigos por asignar.", this);
    }

    void Start()
    {
        temporizador = Random.Range(esperaMin, esperaMax);
    }

    void Update()
    {
        tiempoJuego += Time.deltaTime;
        temporizador -= Time.deltaTime;

        if (temporizador > 0f) return;

        temporizador = Random.Range(esperaMin, esperaMax);
        Spawnear();
    }

    int CantidadActual()
    {
        if (tiempoJuego >= tiempoTresEnemigos) return 3;
        if (tiempoJuego >= tiempoDosEnemigos) return 2;
        return 1;
    }

    void Spawnear()
    {
        int cantidad = CantidadActual();
        List<float> ocupadas = new List<float>();

        for (int i = 0; i < cantidad; i++)
        {
            float x = ElegirX(ocupadas);
            ocupadas.Add(x);

            GameObject prefab = ElegirEnemigo();
            Vector3 posicion = new Vector3(x, zona.bounds.center.y, 0f);
            Instantiate(prefab, posicion, prefab.transform.rotation);
        }
    }

    // Intenta que los enemigos del mismo grupo no salgan uno encima de otro
    float ElegirX(List<float> ocupadas)
    {
        Bounds limites = zona.bounds;
        float x = limites.center.x;

        for (int intento = 0; intento < 10; intento++)
        {
            x = Random.Range(limites.min.x, limites.max.x);

            bool libre = true;
            foreach (float otra in ocupadas)
            {
                if (Mathf.Abs(x - otra) < separacionMinima)
                {
                    libre = false;
                    break;
                }
            }

            if (libre) return x;
        }

        return x; // si no hay hueco, usa el último intentado
    }

    GameObject ElegirEnemigo()
    {
        float total = probA + probB + probC;
        float tirada = Random.value * total;

        if (tirada < probA) return enemigoA;
        if (tirada < probA + probB) return enemigoB;
        return enemigoC;
    }
}