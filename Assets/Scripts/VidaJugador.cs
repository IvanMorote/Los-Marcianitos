using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class VidaJugador : MonoBehaviour
{
    [SerializeField] private int vidasMaximas = 5;
    [SerializeField] private Image barraVida;
    [SerializeField] private float velocidadBarra = 1f; // fracción de barra por segundo
    [SerializeField] private string escenaGameOver = "GameOver";

    private int vidas;
    private bool muerto;
    private Escudo escudo;

    public bool VidaCompleta => vidas >= vidasMaximas;

    void Awake()
    {
        GetComponentInChildren<Collider2D>().isTrigger = true;

        if (!TryGetComponent(out Rigidbody2D rb)) rb = gameObject.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;

        escudo = GetComponent<Escudo>();

        if (barraVida != null)
        {
            barraVida.type = Image.Type.Filled;
            barraVida.fillMethod = Image.FillMethod.Horizontal;
            barraVida.fillOrigin = 0;
            barraVida.fillAmount = 1f;
        }
    }

    void Start()
    {
        vidas = vidasMaximas;
    }

    void Update()
    {
        if (barraVida == null) return;

        float objetivo = (float)vidas / vidasMaximas;
        barraVida.fillAmount = Mathf.MoveTowards(barraVida.fillAmount, objetivo, velocidadBarra * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D otro)
    {
        if (otro.TryGetComponent(out BalaEnemiga _))
        {
            Destroy(otro.gameObject); // el escudo también absorbe la bala
            RecibirDano(1);
        }
        else if (otro.TryGetComponent(out Enemigo _))
        {
            RecibirDano(1);
        }
        else if (otro.TryGetComponent(out Asteroide asteroide))
        {
            RecibirDano(asteroide.Dano);
        }
    }

    public void RecibirDano(int cantidad)
    {
        if (muerto) return;
        if (escudo != null && escudo.Activo) return; // con escudo no hay daño

        vidas = Mathf.Max(vidas - cantidad, 0);

        if (vidas == 0)
        {
            muerto = true;
            if (barraVida != null) barraVida.fillAmount = 0f;
            SceneManager.LoadScene(escenaGameOver);
        }
    }

    public void Curar(int cantidad)
    {
        if (muerto) return;
        vidas = Mathf.Min(vidas + cantidad, vidasMaximas); // la barra sube sola, suavemente
    }
}