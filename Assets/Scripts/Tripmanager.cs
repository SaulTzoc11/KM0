using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// ============================================================
//  KM 0 — TripManager.cs (v3 — sistema completo)
//
//  Orquesta el viaje completo:
//    • Vista frontal con fondos por zona
//    • Vista trasera con pasajero (TripCameraSystem)
//    • Diálogos durante el viaje (TripDialogueSystem)
//    • Facciones del pasajero (PassengerFaceSystem)
//    • QTE para mantener el control
//    • Space para voltear la cámara manualmente
//
//  ADJUNTAR A: Trip_Panel
// ============================================================

public class TripManager : MonoBehaviour
{
    [Header("Fondos de carretera (vista frontal)")]
    [SerializeField] private Image roadBackground;
    [SerializeField] private Image roadBackgroundFade;
    [SerializeField] private float fadeSpeed = 1.5f;

    [Header("Teclas")]
    [SerializeField] private KeyCode lookBackKey  = KeyCode.Space;
    [SerializeField] private KeyCode dialogueKey  = KeyCode.E;

    [Header("Sistema QTE")]
    [SerializeField] private GameObject qtePanel;
    [SerializeField] private TMP_Text   qteKeyText;
    [SerializeField] private Slider     qteTimerBar;
    [SerializeField] private float      qteTimeLimit = 2.5f;
    [SerializeField] private float      qteInterval  = 6f;

    [Header("Progreso")]
    [SerializeField] private Slider   segmentProgressBar;
    [SerializeField] private Slider   totalProgressBar;
    [SerializeField] private TMP_Text zoneNameText;
    [SerializeField] private TMP_Text segmentText;
    [SerializeField] private float    segmentDuration = 15f;

    [Header("Resultado")]
    [SerializeField] private TMP_Text   tripResultText;
    [SerializeField] private GameObject tripPanel;

    [Header("Hint de controles")]
    [SerializeField] private TMP_Text controlsHint;

    // Estado
    private bool      _tripActive    = false;
    private bool      _isVisitor     = false;
    private float     _segmentTimer  = 0f;
    private float     _qteTimer      = 0f;
    private float     _qteCountdown  = 0f;
    private bool      _qteActive     = false;
    private KeyCode   _currentQteKey;
    private int       _qteSuccess    = 0;
    private int       _qteFail       = 0;
    private RouteData _currentRoute;

    private static readonly KeyCode[] Teclas =
    {
        KeyCode.LeftArrow, KeyCode.RightArrow,
        KeyCode.UpArrow,   KeyCode.DownArrow,
        KeyCode.A, KeyCode.D, KeyCode.W, KeyCode.S
    };

    private static readonly Dictionary<KeyCode, string> NombreTecla =
        new Dictionary<KeyCode, string>
        {
            {KeyCode.LeftArrow,"<"},{KeyCode.RightArrow,">"},
            {KeyCode.UpArrow,"^"},{KeyCode.DownArrow,"v"},
            {KeyCode.A,"A"},{KeyCode.D,"D"},
            {KeyCode.W,"W"},{KeyCode.S,"S"}
        };

    private void Awake()
    {
        OcultarUI();
        GameEvents.OnHumanBoarded   += IniciarViajeHumano;
        GameEvents.OnVisitorBoarded += IniciarViajeVisitante;
        RouteSystem.OnZoneChanged   += AlCambiarZona;
    }

    private void OnDestroy()
    {
        GameEvents.OnHumanBoarded   -= IniciarViajeHumano;
        GameEvents.OnVisitorBoarded -= IniciarViajeVisitante;
        RouteSystem.OnZoneChanged   -= AlCambiarZona;
    }

    private void OnEnable()  { }
    private void OnDisable() { }

    // -------------------------------------------------------
    //  Iniciar viaje
    // -------------------------------------------------------

    private void IniciarViajeHumano()    => IniciarViaje(false);
    private void IniciarViajeVisitante() => IniciarViaje(true);

    private void IniciarViaje(bool esVisitante)
    {
        _isVisitor    = esVisitante;
        _tripActive   = true;
        _segmentTimer = 0f;
        _qteCountdown = qteInterval;
        _qteSuccess   = 0;
        _qteFail      = 0;

        // Generar ruta
        _currentRoute = RouteSystem.Instance?.GenerateRoute(Passengergenerator.Current);

        // Iniciar subsistemas
        TripDialogueSystem.Instance?.IniciarSistema(esVisitante);
        PassengerFaceSystem.Instance?.Iniciar(esVisitante, Passengergenerator.Current);

        // Mostrar primera zona
        // Activar panel ANTES de cualquier coroutine
        if (tripPanel      != null) tripPanel.SetActive(true);
        if (qtePanel       != null) qtePanel.SetActive(false);
        if (tripResultText != null) tripResultText.gameObject.SetActive(false);

        // Limpiar cualquier Image blanca en hijos del Trip_Panel
        if (tripPanel != null)
        {
            foreach (var img in tripPanel.GetComponentsInChildren<UnityEngine.UI.Image>(true))
            {
                // Solo blancos o casi blancos que no sean fondos conocidos
                Color c = img.color;
                if (c.r > 0.85f && c.g > 0.85f && c.b > 0.85f && c.a > 0.5f)
                {
                    string n = img.gameObject.name;
                    // No tocar las imágenes de contenido real
                    if (n != "RoadBackground" && n != "RoadBackgroundFade" &&
                        n != "TaxiInterior"  && n != "PassengerSeat" &&
                        n != "MirrorImage"   && n != "Fill" &&
                        n != "Background"    && n != "Checkmark")
                    {
                        img.color = new Color(c.r, c.g, c.b, 0f);
                        Debug.Log("[TripManager] Image transparentada: " + n);
                    }
                }
            }
        }

        // Hint de controles
        if (controlsHint != null)
            controlsHint.text = "[SPACE] Mirar atrás   [E] Hablar   [↑↓←→] Conducir";

        ActualizarFondoZona();
        ActualizarInfoZona();

        // Subir ansiedad si es visitante
        if (esVisitante && AnxietySystem.Instance != null)
            AnxietySystem.Instance.AumentarAnsiedad(0.3f);

        Debug.Log("[TripManager] Viaje iniciado. Visitante: " + esVisitante);
    }

    // -------------------------------------------------------
    //  Update principal
    // -------------------------------------------------------

    private void Update()
    {
        if (!_tripActive) return;

        ManejarInput();
        ActualizarProgreso();
        ManejarQTE();
    }

    // -------------------------------------------------------
    //  Input
    // -------------------------------------------------------

    private void ManejarInput()
    {
        // Voltear cámara manualmente
        bool spacePressed = false;
        try { spacePressed = Input.GetKeyDown(lookBackKey); } catch { }
        if (spacePressed && TripCameraSystem.Instance != null)
            TripCameraSystem.Instance.VoltearCamara();
    }

    // -------------------------------------------------------
    //  Progreso por tramos
    // -------------------------------------------------------

    private void ActualizarProgreso()
    {
        // Solo avanza cuando estamos viendo al frente
        bool vistaTrasera = TripCameraSystem.Instance?.IsRearView ?? false;
        if (vistaTrasera) return;

        _segmentTimer += Time.deltaTime;
        float segProg = _segmentTimer / segmentDuration;

        if (segmentProgressBar != null)
            segmentProgressBar.value = Mathf.Clamp01(segProg);

        if (_currentRoute != null && totalProgressBar != null)
        {
            int totalSegs = Mathf.Max(_currentRoute.route.Count - 1, 1);
            int segActual = RouteSystem.Instance?.CurrentSegment ?? 0;
            totalProgressBar.value = Mathf.Clamp01((segActual + segProg) / totalSegs);
        }

        if (_segmentTimer >= segmentDuration)
        {
            _segmentTimer = 0f;
            bool hayMas = RouteSystem.Instance?.AvanzarSegmento() ?? false;
            if (!hayMas) TerminarViaje();
            else         ActualizarInfoZona();
        }
    }

    // -------------------------------------------------------
    //  Cambio de zona
    // -------------------------------------------------------

    private void AlCambiarZona(CityZone zona)
    {
        ActualizarFondoZona();
        ActualizarInfoZona();

        // Trigger de diálogo al cambiar zona
        TripDialogueSystem.Instance?.TriggerPorEvento(DialogueTrigger.OnZoneChange);

        if (AnxietySystem.Instance != null && zona.dangerLevel > 0.5f)
            AnxietySystem.Instance.AumentarAnsiedad(zona.dangerLevel * 0.08f);
    }

    private void ActualizarFondoZona()
    {
        CityZone zona = RouteSystem.Instance?.GetZonaActual();
        if (zona?.backgrounds == null || zona.backgrounds.Length == 0) return;
        Sprite nuevo = zona.backgrounds[Random.Range(0, zona.backgrounds.Length)];
        StartCoroutine(FadeToNewBackground(nuevo));
    }

    private IEnumerator FadeToNewBackground(Sprite nuevoSprite)
    {
        if (roadBackgroundFade == null)
        {
            if (roadBackground != null) roadBackground.sprite = nuevoSprite;
            yield break;
        }

        if (roadBackground?.sprite != null)
        {
            roadBackgroundFade.sprite = roadBackground.sprite;
            roadBackgroundFade.color  = Color.white;
        }
        else
            roadBackgroundFade.color = new Color(1,1,1,0);

        if (roadBackground != null) roadBackground.sprite = nuevoSprite;

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * fadeSpeed;
            roadBackgroundFade.color = new Color(1,1,1, Mathf.Clamp01(1f-t));
            yield return null;
        }
        roadBackgroundFade.color  = new Color(1,1,1,0);
        roadBackgroundFade.sprite = null;
    }

    private void ActualizarInfoZona()
    {
        if (_currentRoute == null) return;
        CityZone zona = RouteSystem.Instance?.GetZonaActual();
        int seg       = RouteSystem.Instance?.CurrentSegment ?? 0;
        int total     = (_currentRoute.route?.Count ?? 1) - 1;

        if (zoneNameText != null && zona != null)
            zoneNameText.text = zona.zoneName.ToUpper();
        if (segmentText != null)
            segmentText.text = "TRAMO " + (seg+1) + " / " + (total+1);
    }

    // -------------------------------------------------------
    //  QTE — solo activo en vista frontal
    // -------------------------------------------------------

    private void ManejarQTE()
    {
        bool vistaTrasera = TripCameraSystem.Instance?.IsRearView ?? false;
        if (vistaTrasera)
        {
            if (_qteActive)
            {
                _qteActive = false;
                if (qtePanel != null) qtePanel.SetActive(false);
            }
            return;
        }

        if (_qteActive)
        {
            _qteTimer -= Time.deltaTime;
            if (qteTimerBar != null)
                qteTimerBar.value = Mathf.Clamp01(_qteTimer / qteTimeLimit);

            // Detectar cualquier tecla presionada y verificar si es la correcta
            if (Input.anyKeyDown)
            {
                foreach (KeyCode kc in System.Enum.GetValues(typeof(KeyCode)))
                {
                    if (kc == KeyCode.Mouse0 || kc == KeyCode.Mouse1 || kc == KeyCode.Mouse2) continue;
                    try
                    {
                        if (Input.GetKeyDown(kc))
                        {
                            if (kc == _currentQteKey) { QTEExito(); return; }
                            else { QTEFallo(); return; } // Tecla incorrecta = fallo
                        }
                    } catch { }
                }
            }
            if (_qteTimer <= 0f) QTEFallo();
        }
        else
        {
            _qteCountdown -= Time.deltaTime;
            if (_qteCountdown <= 0f) LanzarQTE();
        }
    }

    private void LanzarQTE()
    {
        _qteActive     = true;
        _qteTimer      = qteTimeLimit;
        _currentQteKey = Teclas[Random.Range(0, Teclas.Length)];
        if (qtePanel   != null) qtePanel.SetActive(true);
        if (qteKeyText != null)
            qteKeyText.text = NombreTecla.ContainsKey(_currentQteKey)
                ? NombreTecla[_currentQteKey] : _currentQteKey.ToString();
    }

    private void QTEExito()
    {
        _qteSuccess++;
        _qteActive    = false;
        _qteCountdown = Random.Range(qteInterval * 0.7f, qteInterval * 1.4f);
        if (qtePanel  != null) qtePanel.SetActive(false);
        if (AnxietySystem.Instance != null)
            AnxietySystem.Instance.AumentarAnsiedad(-0.04f);
    }

    private void QTEFallo()
    {
        _qteFail++;
        _qteActive    = false;
        _qteCountdown = qteInterval * 0.5f;
        if (qtePanel  != null) qtePanel.SetActive(false);
        if (AnxietySystem.Instance != null)
            AnxietySystem.Instance.AumentarAnsiedad(0.12f);
        TripDialogueSystem.Instance?.TriggerPorEvento(DialogueTrigger.OnQTEFail);
    }

    // -------------------------------------------------------
    //  Terminar viaje
    // -------------------------------------------------------

    private void TerminarViaje()
    {
        _tripActive = false;
        TripDialogueSystem.Instance?.DetenerSistema();
        PassengerFaceSystem.Instance?.Detener();
        if (qtePanel != null) qtePanel.SetActive(false);

        // Asegurar vista frontal al terminar
        TripCameraSystem.Instance?.IrAlFrente();

        float precision = (_qteSuccess + _qteFail) > 0
            ? (float)_qteSuccess / (_qteSuccess + _qteFail) : 1f;

        string destino  = _currentRoute?.dropoffLocation?.locationName ?? "Destino";
        string resultado = _isVisitor
            ? "Llegaste a " + destino + "...\nAl fin."
            : precision > 0.7f
                ? "Llegaste a " + destino + "\n+$50"
                : "Llegaste a " + destino + "\n+$25";

        if (tripResultText != null)
        {
            tripResultText.text = resultado;
            tripResultText.gameObject.SetActive(true);
        }

        Debug.Log("[TripManager] Viaje terminado. QTE: "
                  + (precision * 100f).ToString("F0") + "%");
        StartCoroutine(CerrarViajeDelay(3f));
    }

    private IEnumerator CerrarViajeDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        OcultarUI();
        if (GameManager.Instance != null)
            GameManager.Instance.OnViajeTerminado();
    }

    private void OcultarUI()
    {
        if (tripPanel      != null) tripPanel.SetActive(false);
        if (qtePanel       != null) qtePanel.SetActive(false);
        if (tripResultText != null) tripResultText.gameObject.SetActive(false);
    }
}