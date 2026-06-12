using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class TripDialogueSystem : MonoBehaviour
{
    public static TripDialogueSystem Instance { get; private set; }

    [Header("Diálogos disponibles")]
    [SerializeField] private TripDialogue[] availableDialogues;

    [Header("UI del diálogo")]
    [SerializeField] private GameObject  dialoguePanel;
    [SerializeField] private TMP_Text    speakerNameText;
    [SerializeField] private TMP_Text    dialogueText;
    [SerializeField] private Image       speakerPortrait;    // Retrato del hablante
    [SerializeField] private GameObject  driverResponsePanel; // Opciones del conductor
    [SerializeField] private TMP_Text[]  responseButtons;    // Opciones de respuesta

    [Header("Opciones del conductor (teclas)")]
    [SerializeField] private KeyCode     dialogueKey = KeyCode.E; // Iniciar diálogo

    [Header("Intervalo entre diálogos aleatorios")]
    [SerializeField] private float minInterval = 15f;
    [SerializeField] private float maxInterval = 35f;

    // Estado
    private bool         _isPlaying      = false;
    private bool         _tripActive     = false;
    private bool         _isVisitor      = false;
    private float        _nextDialogueTimer;
    private TripDialogue _currentDialogue;
    private List<TripDialogue> _usedDialogues = new List<TripDialogue>();

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
        if (dialoguePanel != null) dialoguePanel.SetActive(false);
        if (driverResponsePanel != null) driverResponsePanel.SetActive(false);
    }

    // -------------------------------------------------------
    //  Control del sistema
    // -------------------------------------------------------

    public void IniciarSistema(bool esVisitante)
    {
        _tripActive    = true;
        _isVisitor     = esVisitante;
        _usedDialogues.Clear();
        _nextDialogueTimer = Random.Range(minInterval, maxInterval);
    }

    public void DetenerSistema()
    {
        _tripActive = false;
        StopAllCoroutines();
        if (dialoguePanel != null) dialoguePanel.SetActive(false);
    }

    // -------------------------------------------------------
    //  Update — detecta triggers
    // -------------------------------------------------------

    private void Update()
    {
        if (!_tripActive || _isPlaying) return;

        // Timer para diálogos aleatorios del pasajero
        _nextDialogueTimer -= Time.deltaTime;
        if (_nextDialogueTimer <= 0f)
        {
            _nextDialogueTimer = Random.Range(minInterval, maxInterval);
            IntentarDialogoAleatorio();
        }

        // El jugador inicia diálogo con E
        if (Input.GetKeyDown(dialogueKey))
            IntentarDialogoJugador();
    }

    // -------------------------------------------------------
    //  Selección de diálogo
    // -------------------------------------------------------

    private void IntentarDialogoAleatorio()
    {
        var candidatos = ObtenerCandidatos(iniciadorPasajero: true);
        if (candidatos.Count == 0) return;

        // Probabilidad de que el pasajero hable (sube con ansiedad)
        float prob = _isVisitor ? 0.7f : 0.4f;
        if (AnxietySystem.Instance != null)
            prob += AnxietySystem.Instance.NormalizedAnxiety * 0.3f;

        if (Random.value < prob)
            StartCoroutine(ReproducirDialogo(candidatos[Random.Range(0, candidatos.Count)]));
    }

    private void IntentarDialogoJugador()
    {
        var candidatos = ObtenerCandidatos(iniciadorPasajero: false);
        if (candidatos.Count == 0) return;
        StartCoroutine(ReproducirDialogo(candidatos[Random.Range(0, candidatos.Count)]));
    }

    public void TriggerPorEvento(DialogueTrigger trigger)
    {
        if (_isPlaying) return;
        var candidatos = ObtenerCandidatosPorTrigger(trigger);
        if (candidatos.Count > 0)
            StartCoroutine(ReproducirDialogo(candidatos[Random.Range(0, candidatos.Count)]));
    }

    private List<TripDialogue> ObtenerCandidatos(bool iniciadorPasajero)
    {
        var lista = new List<TripDialogue>();
        float ansiedad = AnxietySystem.Instance?.NormalizedAnxiety ?? 0f;

        foreach (var d in availableDialogues)
        {
            if (_usedDialogues.Contains(d)) continue;
            if (d.onlyForVisitors && !_isVisitor) continue;
            if (ansiedad < d.minAnxiety) continue;
            if (iniciadorPasajero && !d.canBeInitiatedByPassenger) continue;
            if (!iniciadorPasajero && !d.canBeInitiatedByDriver) continue;
            lista.Add(d);
        }
        return lista;
    }

    private List<TripDialogue> ObtenerCandidatosPorTrigger(DialogueTrigger trigger)
    {
        var lista = new List<TripDialogue>();
        foreach (var d in availableDialogues)
        {
            if (_usedDialogues.Contains(d)) continue;
            if (d.trigger == trigger) lista.Add(d);
        }
        return lista;
    }

    // -------------------------------------------------------
    //  Reproducir diálogo
    // -------------------------------------------------------

    private IEnumerator ReproducirDialogo(TripDialogue dialogo)
    {
        _isPlaying      = true;
        _currentDialogue = dialogo;
        _usedDialogues.Add(dialogo);

        // Voltear cámara al pasajero
        if (TripCameraSystem.Instance != null)
            TripCameraSystem.Instance.IrAtras();

        yield return new WaitForSeconds(0.5f); // Esperar transición

        if (dialoguePanel != null) dialoguePanel.SetActive(true);

        // Reproducir líneas
        foreach (var linea in dialogo.lines)
        {
            // Actualizar expresión del pasajero
            if (linea.passengerExpression != null && TripCameraSystem.Instance != null)
                TripCameraSystem.Instance.ActualizarPasajeroAsiento(linea.passengerExpression);

            // Mostrar hablante
            if (speakerNameText != null)
                speakerNameText.text = linea.speaker == DialogueSpeaker.Passenger
                    ? Passengergenerator.Current?.passengerName ?? "Pasajero"
                    : linea.speaker == DialogueSpeaker.Driver
                        ? "Tú"
                        : "...";

            // Efecto typewriter
            yield return StartCoroutine(EfectoTypewriter(linea.text));

            // Si es anomalía, subir ansiedad
            if (linea.isAnomaly && AnxietySystem.Instance != null)
                AnxietySystem.Instance.AumentarAnsiedad(0.08f);

            // Esperar duración de la línea
            yield return new WaitForSeconds(linea.displayDuration);
        }

        // Aplicar efectos del diálogo
        if (AnxietySystem.Instance != null && dialogo.anxietyChange != 0f)
            AnxietySystem.Instance.AumentarAnsiedad(dialogo.anxietyChange);

        if (dialoguePanel != null) dialoguePanel.SetActive(false);

        // Regresar al frente
        yield return new WaitForSeconds(0.3f);
        if (TripCameraSystem.Instance != null)
            TripCameraSystem.Instance.IrAlFrente();

        yield return new WaitForSeconds(0.5f);
        _isPlaying = false;
    }

    private IEnumerator EfectoTypewriter(string texto)
    {
        if (dialogueText == null) yield break;
        dialogueText.text = "";
        foreach (char c in texto)
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(0.03f);
        }
    }
}