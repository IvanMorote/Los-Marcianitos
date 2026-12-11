using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RawImage))]
public class FondoScroll : MonoBehaviour
{
    [SerializeField] private float velocidad = 0.1f;

    private RawImage imagen;

    void Awake()
    {
        imagen = GetComponent<RawImage>();
    }

    void Update()
    {
        Rect uv = imagen.uvRect;
        uv.y = Mathf.Repeat(uv.y + velocidad * Time.deltaTime, 1f);
        imagen.uvRect = uv;
    }
}