using UnityEngine;

public class PowerUp : MonoBehaviour
{
    public enum Tipo { Curar, CargadoInstantaneo, RalentizarEnemigos, AbanicoNormal }

    [SerializeField] private float velocidad = 2f;
    [SerializeField] private float margenSalida = 1f;

    void Awake()
    {
        Debug.Log("PowerUp activo en: " + name); // borrar cuando funcione

        Collider2D col = GetComponentInChildren<Collider2D>();
        if (col == null)
        {
            Debug.LogError("PowerUp: no tiene ningún Collider 2D. Cambia el Capsule Collider por Capsule Collider 2D.", this);
        }
        else
        {
            col.isTrigger = true;
        }

        // Kinematic y sin gravedad: cae solo por el script, a velocidad constante
        if (!TryGetComponent(out Rigidbody2D rb)) rb = gameObject.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
    }

    void Update()
    {
        transform.position += Vector3.down * velocidad * Time.deltaTime;

        // Si se escapa por abajo de la pantalla, se pierde
        Camera cam = Camera.main;
        if (cam != null)
        {
            float suelo = cam.transform.position.y - cam.orthographicSize - margenSalida;
            if (transform.position.y < suelo) Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D otro)
    {
        Debug.Log("PowerUp tocado por: " + otro.name); // borrar cuando funcione

        PowerUpsJugador jugador = otro.GetComponentInParent<PowerUpsJugador>();
        if (jugador == null)
        {
            if (otro.CompareTag("Player"))
                Debug.LogWarning("La nave no tiene el script PowerUpsJugador.", otro);
            return;
        }

        // Los 4 efectos tienen la misma probabilidad (25%)
        int cantidad = System.Enum.GetValues(typeof(Tipo)).Length;
        Tipo elegido = (Tipo)Random.Range(0, cantidad);

        jugador.Aplicar(elegido);
        Destroy(gameObject);
    }
}