using UnityEngine;

public class Asteroide : MonoBehaviour
{
    [SerializeField] private float velocidad = 3f;
    [SerializeField] private float limiteInferior = -10f;
    [SerializeField] private int dano = 1;

    public int Dano => dano;

    void Awake()
    {
        Collider2D col = GetComponentInChildren<Collider2D>();
        if (col != null) col.isTrigger = true;
    }

    void Update()
    {
        transform.position += Vector3.down * velocidad * Time.deltaTime;

        if (transform.position.y < limiteInferior) Destroy(gameObject);
    }
}