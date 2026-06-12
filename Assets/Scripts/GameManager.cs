using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class GameManager : MonoBehaviour
{
    // Acceso global desde otros scripts
    public static GameManager Instance { get; private set; }

    [Header("--- Configuración de turnos ---")]
    [SerializeField] private int totalNoches         = 5;
    [SerializeField] private int pasajerosPorNoche   = 6;

    [Header("--- Economía ---")]
    [SerializeField] private float pagoViaje         = 50f;
    [SerializeField] private float penalizacion      = 30f;

    [Header("--- HUD ---")]
    [SerializeField] private TMP_Text nocheText;
    [SerializeField] private TMP_Text dineroText;
    [SerializeField] private TMP_Text reputacionText;

    [Header("--- Paneles ---")]
    [SerializeField] private GameObject resumenPanel;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text   resumenText;
    [SerializeField] private Button     btnAbrirTienda; // Botón "Tienda" en el resumen

    // -------------------------------------------------------
    //  Estado interno
    // -------------------------------------------------------

    private int   _nocheActual     = 1;
    private int   _pasajerosRestantes;
    private float _dinero          = 0f;
    private int   _reputacion      = 100;
    private int   _aciertos;
    private int   _errores;

    private Passengergenerator _generador;

    // -------------------------------------------------------
    //  Ciclo de vida Unity
    // -------------------------------------------------------

    private void Awake()
    {
        // Singleton
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        _generador = GetComponent<Passengergenerator>();
    }

    private void OnEnable()
    {
        GameEvents.OnCorrectReject  += AlAcertarRechazo;
        GameEvents.OnWrongReject    += AlErrarRechazo;
        GameEvents.OnHumanBoarded   += AlSubirHumano;
        GameEvents.OnVisitorBoarded += AlSubirVisitante;
        GameEvents.OnTurnEnd        += MostrarResumen;
        GameEvents.OnGameOver       += MostrarGameOver;
    }

    private void OnDisable()
    {
        GameEvents.OnCorrectReject  -= AlAcertarRechazo;
        GameEvents.OnWrongReject    -= AlErrarRechazo;
        GameEvents.OnHumanBoarded   -= AlSubirHumano;
        GameEvents.OnVisitorBoarded -= AlSubirVisitante;
        GameEvents.OnTurnEnd        -= MostrarResumen;
        GameEvents.OnGameOver       -= MostrarGameOver;
    }

    private void Start()
    {
        IniciarNoche();
    }

    // -------------------------------------------------------
    //  Inicio de noche
    // -------------------------------------------------------

    private void IniciarNoche()
    {
        _pasajerosRestantes = pasajerosPorNoche;
        _aciertos = 0;
        _errores  = 0;

        ActualizarHUD();
        GameEvents.TriggerTurnStart();

        Debug.Log("[GameManager] Noche " + _nocheActual + " / " + totalNoches + " iniciada.");
    }

    // -------------------------------------------------------
    //  Reacciones a eventos
    // -------------------------------------------------------

    private void AlAcertarRechazo()
    {
        _dinero   += pagoViaje * 0.5f; // Pago parcial por rechazo correcto
        _aciertos++;
        Debug.Log("[GameManager] Rechazo correcto. +" + (pagoViaje * 0.5f));
        SiguientePasajeroOFin();
    }

    private void AlErrarRechazo()
    {
        _reputacion -= 15;
        _reputacion  = Mathf.Clamp(_reputacion, 0, 100);
        _errores++;
        Debug.Log("[GameManager] Rechazo incorrecto. Reputación: " + _reputacion);

        if (_reputacion <= 0)
        {
            GameEvents.TriggerGameOver();
            return;
        }

        SiguientePasajeroOFin();
    }

    private void AlSubirHumano()
    {
        _dinero   += pagoViaje;
        _aciertos++;
        Debug.Log("[GameManager] Humano a bordo. Esperando fin de viaje...");
        // TripManager llama SiguientePasajeroOFin al terminar el viaje
        // NO llamamos SiguientePasajeroOFin() aquí
    }

    private void AlSubirVisitante()
    {
        _reputacion -= 20;
        _reputacion  = Mathf.Clamp(_reputacion, 0, 100);
        _errores++;
        Debug.Log("[GameManager] Visitante a bordo. Peligro. Reputación: " + _reputacion);

        if (_reputacion <= 0)
        {
            GameEvents.TriggerGameOver();
            return;
        }
        // TripManager también maneja el fin de viaje del visitante
    }

    // -------------------------------------------------------
    //  API pública para la tienda
    // -------------------------------------------------------

    public float Dinero => _dinero;

    // Devuelve true si había suficiente dinero y lo descuenta
    public bool GastarDinero(float cantidad)
    {
        if (_dinero < cantidad) return false;
        _dinero -= cantidad;
        ActualizarHUD();
        return true;
    }

    // Llamado por TripManager al terminar el viaje
    public void OnViajeTerminado()
    {
        SiguientePasajeroOFin();
    }

    // -------------------------------------------------------
    //  Avance de pasajeros y noches
    // -------------------------------------------------------

    private void SiguientePasajeroOFin()
    {
        _pasajerosRestantes--;
        ActualizarHUD();

        if (_pasajerosRestantes <= 0)
        {
            GameEvents.TriggerTurnEnd();
        }
        else
        {
            _generador.GenerateNextPassenger();
        }
    }

    // -------------------------------------------------------
    //  Resumen de noche
    // -------------------------------------------------------

    private void MostrarResumen()
    {
        string texto =
            "Noche " + _nocheActual + " completada\n\n" +
            "Decisiones correctas:  " + _aciertos + "\n" +
            "Decisiones incorrectas: " + _errores + "\n" +
            "Dinero ganado:         $" + _dinero + "\n" +
            "Reputación:            " + _reputacion + " / 100";

        if (resumenText  != null) resumenText.text = texto;
        if (resumenPanel != null) resumenPanel.SetActive(true);

        Debug.Log("[GameManager] " + texto);
    }

    // Llamado por el botón "Continuar" del panel de resumen
    public void OnContinuar()
    {
        if (resumenPanel != null) resumenPanel.SetActive(false);

        _nocheActual++;

        if (_nocheActual > totalNoches)
        {
            Debug.Log("[GameManager] Juego completado. Mostrar final.");
            // TODO: activar pantalla de final
            return;
        }

        IniciarNoche();
    }

    // -------------------------------------------------------
    //  Game Over
    // -------------------------------------------------------

    private void MostrarGameOver()
    {
        Debug.Log("[GameManager] GAME OVER");
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
    }

    // -------------------------------------------------------
    //  HUD
    // -------------------------------------------------------

    private void ActualizarHUD()
    {
        if (nocheText      != null) nocheText.text      = "Noche " + _nocheActual;
        if (dineroText     != null) dineroText.text      = "$" + _dinero;
        if (reputacionText != null) reputacionText.text  = "Rep: " + _reputacion;
    }
}