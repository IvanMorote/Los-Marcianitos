using System.Collections;
using UnityEngine;

public class Enemigo : MonoBehaviour
{
    // 1 = normal, 0.5 = a la mitad. Lo cambia el power up de ralentizar
    public static float FactorVelocidad = 1f;

    [Header("Movimiento")]
    [SerializeField] private float velocidad = 2f;
    [SerializeField] private float limiteInferior = -8f;

    [Header("Disparo")]
    [SerializeField] private GameObject balaEnemiga;
    [SerializeField] private Transform puntoDisparo;
    [SerializeField] private float cadenciaMin = 0.5f;
    [SerializeField] private float cadenciaMax = 1.5f;
    [SerializeField] private int balasPorDisparo = 1;
    [SerializeField] private float anguloEntreBalas = 20f;

    [Header("Vida")]
    [SerializeField] private int vidaMaxima = 5;
    [SerializeField] private int puntosPorMuerte = 500;

    [Header("Power up al morir")]
    [SerializeField] private GameObject powerUpPrefab;
    [SerializeField, Range(0f, 1f)] private float probabilidadDrop = 0.05f;

    [Header("Muerte")]
    [SerializeField] private Animator animator;
    [SerializeField] private string estadoMuerte = "Muerte";

    private int vida;
    private bool muerto;
    private float temporizador;
    private Collider2D colision;

    void Awake()
    {
        colision = GetComponentInChildren<Collider2D>();
        colision.isTrigger = true;

        if (!TryGetComponent(out Rigidbody2D rb)) rb = gameObject.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;

        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (animator != null) animator.enabled = false; // apagado hasta que muera
    }

    void Start()
    {
        vida = vidaMaxima;
        temporizador = Random.Range(cadenciaMin, cadenciaMax);
    }

    void Update()
    {
        if (muerto) return;

        transform.position += Vector3.down * velocidad * FactorVelocidad * Time.deltaTime;

        // También dispara más despacio mientras dura la ralentización
        temporizador -= Time.deltaTime * FactorVelocidad;
        if (temporizador <= 0f)
        {
            Disparar();
            temporizador = Random.Range(cadenciaMin, cadenciaMax);
        }

        if (transform.position.y < limiteInferior) Destroy(gameObject);
    }

    void Disparar()
    {
        for (int i = 0; i < balasPorDisparo; i++)
        {
            // Reparte las balas de forma simétrica alrededor de "recto hacia abajo"
            float angulo = (i - (balasPorDisparo - 1) / 2f) * anguloEntreBalas;
            Quaternion giro = Quaternion.Euler(0f, 0f, angulo);

            GameObject bala = Instantiate(balaEnemiga, puntoDisparo.position, giro * balaEnemiga.transform.rotation);
            bala.GetComponent<BalaEnemiga>().Configurar(giro * Vector2.down);
        }
    }

    void OnTriggerEnter2D(Collider2D otro)
    {
        if (muerto) return;
        if (!otro.TryGetComponent(out Bala bala)) return;

        vida = Mathf.Max(vida - bala.Dano, 0);
        if (bala.DestruirAlImpactar) Destroy(otro.gameObject);

        if (vida == 0)
        {
            if (Puntuacion.Instancia != null) Puntuacion.Instancia.Sumar(puntosPorMuerte);
            SoltarPowerUp();
            StartCoroutine(Morir());
        }
    }

    void SoltarPowerUp()
    {
        if (powerUpPrefab == null) return;
        if (Random.value >= probabilidadDrop) return; // 5% de probabilidad

        Instantiate(powerUpPrefab, transform.position, powerUpPrefab.transform.rotation);
    }

    IEnumerator Morir()
    {
        muerto = true;
        colision.enabled = false;

        if (animator != null)
        {
            animator.enabled = true;
            animator.Play(estadoMuerte, 0, 0f);
            yield return null; // espera un frame para leer la duración real del estado
            yield return new WaitForSeconds(animator.GetCurrentAnimatorStateInfo(0).length);
        }

        Destroy(gameObject);
    }
}