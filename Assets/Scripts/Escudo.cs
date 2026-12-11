using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class Escudo : MonoBehaviour
{
    [SerializeField] private GameObject spriteEscudo;
    [SerializeField] private Image indicador;
    [SerializeField] private float duracion = 3f;
    [SerializeField] private float recarga = 10f;

    public bool Activo { get; private set; }

    private float tiempoActivoRestante;
    private float recargaRestante;

    void Awake()
    {
        if (spriteEscudo != null) spriteEscudo.SetActive(false);
        if (indicador != null) indicador.fillAmount = 1f;
    }

    void Update()
    {
        if (Activo)
        {
            tiempoActivoRestante -= Time.deltaTime;
            if (tiempoActivoRestante <= 0f) Desactivar();
        }
        else if (recargaRestante > 0f)
        {
            recargaRestante = Mathf.Max(recargaRestante - Time.deltaTime, 0f);
        }
        else
        {
            Keyboard teclado = Keyboard.current;
            if (teclado != null && teclado.eKey.wasPressedThisFrame) Activar();
        }

        ActualizarIndicador();
    }

    void Activar()
    {
        Activo = true;
        tiempoActivoRestante = duracion;
        if (spriteEscudo != null) spriteEscudo.SetActive(true);
    }

    void Desactivar()
    {
        Activo = false;
        recargaRestante = recarga; // la recarga empieza cuando se apaga
        if (spriteEscudo != null) spriteEscudo.SetActive(false);
    }

    void ActualizarIndicador()
    {
        if (indicador == null) return;

        // Vacío mientras el escudo está activo, y se va llenando durante la recarga
        indicador.fillAmount = Activo ? 0f : 1f - (recargaRestante / recarga);
    }
}