using UnityEngine;
using UnityEngine.InputSystem;

public class DisparoNave : MonoBehaviour
{
    [SerializeField] private GameObject balaNormal;
    [SerializeField] private GameObject balaCargada;
    [SerializeField] private Transform puntoDisparo;
    [SerializeField] private float tiempoCarga = 2.5f;

    [Header("Abanico (power up)")]
    [SerializeField] private int balasAbanico = 3;
    [SerializeField] private float anguloAbanico = 15f;

    [Header("Sonidos")]
    [SerializeField] private AudioClip sonidoNormal;
    [SerializeField] private AudioClip sonidoCargado;
    [SerializeField, Range(0f, 1f)] private float volumenNormal = 0.6f;
    [SerializeField, Range(0f, 1f)] private float volumenCargado = 0.8f;

    private AudioSource audioSource;
    private PowerUpsJugador powerUps;
    private GameObject cargaActual;
    private float carga;

    public bool Cargando => cargaActual != null;

    void Awake()
    {
        powerUps = GetComponentInParent<PowerUpsJugador>();
        if (powerUps == null) powerUps = GetComponentInChildren<PowerUpsJugador>();
        if (powerUps == null) powerUps = FindFirstObjectByType<PowerUpsJugador>();

        if (powerUps == null)
            Debug.LogError("DisparoNave: no encuentra el script PowerUpsJugador. Añádelo a la Nave.", this);

        // Si la nave no tiene AudioSource, se crea uno
        if (!TryGetComponent(out audioSource)) audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }

    void Update()
    {
        Mouse raton = Mouse.current;
        if (raton == null) return;

        if (Cargando)
        {
            ActualizarCarga(raton);
        }
        else if (raton.rightButton.wasPressedThisFrame)
        {
            // Con el power up, el disparo cargado sale al instante
            if (powerUps != null && powerUps.ConsumirCargadoInstantaneo()) DispararCargadoInstantaneo();
            else EmpezarCarga();
        }
        else if (raton.leftButton.wasPressedThisFrame)
        {
            DispararNormal();
        }
    }

    void Sonar(AudioClip clip, float volumen)
    {
        if (clip != null) audioSource.PlayOneShot(clip, volumen);
    }

    void DispararNormal()
    {
        int cantidad = (powerUps != null && powerUps.AbanicoActivo) ? balasAbanico : 1;

        for (int i = 0; i < cantidad; i++)
        {
            // Reparte las balas de forma simétrica alrededor de "recto hacia arriba"
            float angulo = (i - (cantidad - 1) / 2f) * anguloAbanico;
            Quaternion giro = Quaternion.Euler(0f, 0f, angulo);

            GameObject bala = Instantiate(balaNormal, puntoDisparo.position, giro * balaNormal.transform.rotation);
            bala.GetComponent<Bala>().Configurar(giro * Vector2.up);
        }

        Sonar(sonidoNormal, volumenNormal); // una sola vez, aunque salgan 3 balas
    }

    void DispararCargadoInstantaneo()
    {
        GameObject bala = Instantiate(balaCargada, puntoDisparo.position, balaCargada.transform.rotation);
        bala.GetComponent<Bala>().ConfigurarCargada();

        Sonar(sonidoCargado, volumenCargado);
    }

    void EmpezarCarga()
    {
        carga = 0f;
        cargaActual = Instantiate(balaCargada, puntoDisparo.position, balaCargada.transform.rotation);
        cargaActual.transform.localScale = Vector3.zero;
        cargaActual.GetComponent<Bala>().ConfigurarCargada();
        Activar(cargaActual, false); // quieta y sin colisión mientras se forma
    }

    void ActualizarCarga(Mouse raton)
    {
        if (!raton.rightButton.isPressed)
        {
            CancelarCarga();
            return;
        }

        carga += Time.deltaTime;
        cargaActual.transform.position = puntoDisparo.position;
        cargaActual.transform.localScale = balaCargada.transform.localScale * Mathf.Clamp01(carga / tiempoCarga);

        if (carga >= tiempoCarga)
        {
            Activar(cargaActual, true); // sale disparada
            Sonar(sonidoCargado, volumenCargado);
            cargaActual = null;
        }
    }

    void Activar(GameObject bala, bool activa)
    {
        bala.GetComponent<Bala>().enabled = activa;
        Collider2D col = bala.GetComponent<Collider2D>();
        if (col != null) col.enabled = activa;
    }

    void CancelarCarga()
    {
        if (cargaActual != null) Destroy(cargaActual);
        cargaActual = null;
    }

    void OnDisable()
    {
        CancelarCarga();
    }
}