using UnityEngine;
using UnityEngine.InputSystem;

public class MovimientoNave : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float velocidad = 7f;

    [Header("Dash")]
    [SerializeField] private float distanciaDash = 2f;
    [SerializeField] private float duracionDash = 0.12f;
    [SerializeField] private float recargaDash = 5f;

    private Camera camara;
    private Vector2 mitadNave;
    private BoxCollider2D colision;
    private Vector2 direccionDash;
    private float tiempoDashRestante;
    private float recargaRestante;

    void Start()
    {
        camara = Camera.main;
        mitadNave = GetComponent<SpriteRenderer>().bounds.extents;
        colision = GetComponent<BoxCollider2D>();
    }

    void Update()
    {
        Keyboard teclado = Keyboard.current;
        if (teclado == null) return;

        if (recargaRestante > 0f) recargaRestante -= Time.deltaTime;

        // Movimiento con WASD
        Vector2 direccion = Vector2.zero;
        if (teclado.wKey.isPressed) direccion.y += 1;
        if (teclado.sKey.isPressed) direccion.y -= 1;
        if (teclado.aKey.isPressed) direccion.x -= 1;
        if (teclado.dKey.isPressed) direccion.x += 1;

        // Dash con las flechas
        if (recargaRestante <= 0f)
        {
            Vector2 flecha = Vector2.zero;
            if (teclado.upArrowKey.wasPressedThisFrame) flecha = Vector2.up;
            else if (teclado.downArrowKey.wasPressedThisFrame) flecha = Vector2.down;
            else if (teclado.leftArrowKey.wasPressedThisFrame) flecha = Vector2.left;
            else if (teclado.rightArrowKey.wasPressedThisFrame) flecha = Vector2.right;

            if (flecha != Vector2.zero)
            {
                direccionDash = flecha;
                tiempoDashRestante = duracionDash;
                recargaRestante = recargaDash;
                colision.enabled = false;
            }
        }

        Vector3 posicion = transform.position;
        posicion += (Vector3)(direccion.normalized * velocidad * Time.deltaTime);

        if (tiempoDashRestante > 0f)
        {
            float paso = Mathf.Min(Time.deltaTime, tiempoDashRestante);
            posicion += (Vector3)(direccionDash * (distanciaDash / duracionDash) * paso);
            tiempoDashRestante -= paso;
            if (tiempoDashRestante <= 0f) colision.enabled = true;
        }

        // Limitar a los bordes de la pantalla
        float alto = camara.orthographicSize;
        float ancho = alto * camara.aspect;
        posicion.x = Mathf.Clamp(posicion.x, -ancho + mitadNave.x, ancho - mitadNave.x);
        posicion.y = Mathf.Clamp(posicion.y, -alto + mitadNave.y, alto - mitadNave.y);

        transform.position = posicion;
    }
}