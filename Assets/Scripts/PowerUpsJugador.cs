using UnityEngine;
using TMPro;

public class PowerUpsJugador : MonoBehaviour
{
    [Header("Cargado instantáneo")]
    [SerializeField] private int disparosCargadosInstantaneos = 5;

    [Header("Ralentizar enemigos")]
    [SerializeField] private float duracionRalentizar = 10f;
    [SerializeField] private float factorRalentizar = 0.5f;

    [Header("Abanico")]
    [SerializeField] private float duracionAbanico = 15f;

    [Header("Aviso en pantalla (opcional)")]
    [SerializeField] private TMP_Text mensaje;
    [SerializeField] private float duracionMensaje = 2f;

    private VidaJugador vida;
    private int cargadosRestantes;
    private float ralentizarRestante;
    private float abanicoRestante;
    private float mensajeRestante;

    public bool AbanicoActivo => abanicoRestante > 0f;

    void Awake()
    {
        vida = GetComponentInParent<VidaJugador>();
        Enemigo.FactorVelocidad = 1f;
        if (mensaje != null) mensaje.text = "";
    }

    void Update()
    {
        if (abanicoRestante > 0f) abanicoRestante -= Time.deltaTime;

        if (ralentizarRestante > 0f)
        {
            ralentizarRestante -= Time.deltaTime;
            if (ralentizarRestante <= 0f) Enemigo.FactorVelocidad = 1f;
        }

        if (mensajeRestante > 0f)
        {
            mensajeRestante -= Time.deltaTime;
            if (mensajeRestante <= 0f && mensaje != null) mensaje.text = "";
        }
    }

    public void Aplicar(PowerUp.Tipo tipo)
    {
        Debug.Log("Power up recogido: " + tipo);

        switch (tipo)
        {
            case PowerUp.Tipo.Curar:
                if (vida != null) vida.Curar(1);
                else Debug.LogWarning("PowerUpsJugador no encuentra VidaJugador en la nave.");
                Avisar("+1 vida");
                break;

            case PowerUp.Tipo.CargadoInstantaneo:
                cargadosRestantes = disparosCargadosInstantaneos; // recoger otro reinicia a 5
                Avisar("Próximos " + disparosCargadosInstantaneos + " disparos cargados sin carga");
                break;

            case PowerUp.Tipo.RalentizarEnemigos:
                ralentizarRestante = duracionRalentizar;
                Enemigo.FactorVelocidad = factorRalentizar;
                Avisar("Enemigos ralentizados " + duracionRalentizar + " s");
                break;

            case PowerUp.Tipo.AbanicoNormal:
                abanicoRestante = duracionAbanico;
                Avisar("Disparo en abanico " + duracionAbanico + " s");
                break;
        }
    }

    void Avisar(string texto)
    {
        if (mensaje == null) return;
        mensaje.text = texto;
        mensajeRestante = duracionMensaje;
    }

    // Lo llama DisparoNave: devuelve true si este disparo cargado sale sin carga
    public bool ConsumirCargadoInstantaneo()
    {
        if (cargadosRestantes <= 0) return false;
        cargadosRestantes--;
        return true;
    }

    void OnDisable()
    {
        Enemigo.FactorVelocidad = 1f;
    }
}