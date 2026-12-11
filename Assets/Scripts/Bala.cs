using UnityEngine;

public class Bala : MonoBehaviour
{
    [SerializeField] private float velocidad = 12f;
    [SerializeField] private float vida = 3f;
    [SerializeField] private int dano = 1;
    [SerializeField] private bool destruirAlImpactar = true;

    private Vector2 direccion = Vector2.up;

    public int Dano => dano;
    public bool DestruirAlImpactar => destruirAlImpactar;
    public void Configurar(Vector2 nuevaDireccion)
    {
        direccion = nuevaDireccion.normalized;
    }

    public void ConfigurarCargada()
    {
        dano = 999;
        destruirAlImpactar = false; 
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