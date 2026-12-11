using UnityEngine;
using UnityEngine.InputSystem;

public class CanjearVida : MonoBehaviour
{
    [SerializeField] private int costePuntos = 12000;

    private VidaJugador vida;

    void Awake()
    {
        vida = GetComponent<VidaJugador>();
    }

    void Update()
    {
        Keyboard teclado = Keyboard.current;
        if (teclado == null || !teclado.qKey.wasPressedThisFrame) return;

        if (vida == null || Puntuacion.Instancia == null) return;
        if (vida.VidaCompleta) return; // no gastes puntos si no te hace falta

        if (Puntuacion.Instancia.TryGastar(costePuntos))
        {
            vida.Curar(1);
        }
    }
}