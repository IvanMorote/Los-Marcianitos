using System.Collections;
using UnityEngine;

public class SpawnerAsteroides : MonoBehaviour
{
    [Header("Asteroides")]
    [SerializeField] private GameObject asteroidePequeno;
    [SerializeField] private GameObject asteroideMediano;
    [SerializeField] private GameObject asteroideGrande;
    [SerializeField] private float probPequeno = 45f;
    [SerializeField] private float probMediano = 30f;
    [SerializeField] private float probGrande = 25f;

    [Header("Tiempo")]
    [SerializeField] private float esperaMin = 5f;
    [SerializeField] private float esperaMax = 15f;

    [Header("Aviso")]
    [SerializeField] private GameObject avisoPrefab;
    [SerializeField] private float duracionAviso = 2f;
    [SerializeField] private float intervaloParpadeo = 0.2f;
    [SerializeField] private bool avisoDentroDePantalla = true;
    [SerializeField] private float margenAviso = 0.5f;

    private Collider2D zona;

    void Awake()
    {
        zona = GetComponent<Collider2D>();
        zona.isTrigger = true; // solo marca la zona, no choca con nada
    }

    void Start()
    {
        StartCoroutine(Bucle());
    }

    IEnumerator Bucle()
    {
        while (true)
        {
            // El aviso empieza 'duracionAviso' segundos antes, así el asteroide sale a los 5-15 s
            float espera = Random.Range(esperaMin, esperaMax);
            yield return new WaitForSeconds(Mathf.Max(espera - duracionAviso, 0f));

            Vector3 posicion = PuntoAleatorio();
            GameObject prefab = ElegirAsteroide();

            yield return StartCoroutine(MostrarAviso(posicion));

            Instantiate(prefab, posicion, prefab.transform.rotation);
        }
    }

    Vector3 PuntoAleatorio()
    {
        Bounds limites = zona.bounds;
        float x = Random.Range(limites.min.x, limites.max.x);
        return new Vector3(x, limites.center.y, 0f);
    }

    GameObject ElegirAsteroide()
    {
        float total = probPequeno + probMediano + probGrande;
        float tirada = Random.value * total;

        if (tirada < probPequeno) return asteroidePequeno;
        if (tirada < probPequeno + probMediano) return asteroideMediano;
        return asteroideGrande;
    }

    IEnumerator MostrarAviso(Vector3 posicionSpawn)
    {
        if (avisoPrefab == null)
        {
            yield return new WaitForSeconds(duracionAviso);
            yield break;
        }

        // Misma X que el asteroide. Si el spawn queda fuera de la cámara, el aviso se sube al borde visible
        Vector3 posicionAviso = posicionSpawn;
        if (avisoDentroDePantalla && Camera.main != null)
        {
            Camera cam = Camera.main;
            float techo = cam.transform.position.y + cam.orthographicSize - margenAviso;
            posicionAviso.y = Mathf.Min(posicionAviso.y, techo);
        }

        GameObject aviso = Instantiate(avisoPrefab, posicionAviso, avisoPrefab.transform.rotation);
        Renderer[] renderers = aviso.GetComponentsInChildren<Renderer>();

        float transcurrido = 0f;
        bool visible = true;
        while (transcurrido < duracionAviso)
        {
            foreach (Renderer r in renderers) r.enabled = visible;
            yield return new WaitForSeconds(intervaloParpadeo);
            transcurrido += intervaloParpadeo;
            visible = !visible;
        }

        Destroy(aviso);
    }
}