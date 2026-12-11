using UnityEngine;

public class BalaEnemiga : MonoBehaviour
{
    [SerializeField] private float velocidad = 6f;
    [SerializeField] private float vida = 5f;

    private Vector2 direccion = Vector2.down;

    // Lo llama el enemigo al crear la bala
    public void Configurar(Vector2 nuevaDireccion)
    {
        direccion = nuevaDireccion.normalized;
    }

    void Start()
    {
        Destroy(gameObject, vida);
    }

    void Update()
    {
        transform.position += (Vector3)(direccion * velocidad * Time.deltaTime);
    }
}