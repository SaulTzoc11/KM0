using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class AnxietySystem : MonoBehaviour
{
    public static AnxietySystem Instance { get; private set; }

    [Header("Configuración de ansiedad")]
    [Range(0f, 1f)]
    [SerializeField] private float anxietyLevel    = 0f;     // 0 = calma, 1 = pánico
    [SerializeField] private float decayRate       = 0.02f;  // Baja por segundo
    [SerializeField] private float maxLevel        = 1f;

    [Header("Cuánto sube por evento")]
    [SerializeField] private float anomalyIncrease    = 0.15f; // Respuesta anómala
    [SerializeField] private float visitorBoardIncrease = 0.40f; // Visitante subió
    [SerializeField] private float wrongDecisionIncrease = 0.20f; // Decisión incorrecta

    [Header("UI")]
    [SerializeField] private Slider anxietyBar;
    [SerializeField] private Image  anxietyFill;   // Imagen del fill del slider
    [SerializeField] private TMP_Text anxietyLabel;

    // Colores de la barra según nivel
    private static readonly Color ColorCalma  = new Color(0.2f, 0.8f, 0.2f);
    private static readonly Color ColorMedio  = new Color(0.9f, 0.7f, 0.1f);
    private static readonly Color ColorPanico = new Color(0.9f, 0.1f, 0.1f);

    public float NormalizedAnxiety => anxietyLevel / maxLevel;

    // -------------------------------------------------------

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
    }

    private void OnEnable()
    {
        GameEvents.OnVisitorBoarded  += AlSubirVisitante;
        GameEvents.OnWrongReject     += AlErrorDecision;
        GameEvents.OnTurnEnd         += AlTerminarTurno;
    }

    private void OnDisable()
    {
        GameEvents.OnVisitorBoarded  -= AlSubirVisitante;
        GameEvents.OnWrongReject     -= AlErrorDecision;
        GameEvents.OnTurnEnd         -= AlTerminarTurno;
    }

    private void Update()
    {
        // La ansiedad baja lentamente con el tiempo
        if (anxietyLevel > 0f)
        {
            anxietyLevel -= decayRate * Time.deltaTime;
            anxietyLevel  = Mathf.Clamp(anxietyLevel, 0f, maxLevel);
            ActualizarUI();
            GameEvents.TriggerAnxietyChanged(NormalizedAnxiety);
        }
    }

    // -------------------------------------------------------
    //  API pública para subir la ansiedad
    // -------------------------------------------------------

    public void AumentarAnsiedad(float cantidad)
    {
        anxietyLevel  = Mathf.Clamp(anxietyLevel + cantidad, 0f, maxLevel);
        ActualizarUI();
        GameEvents.TriggerAnxietyChanged(NormalizedAnxiety);
        Debug.Log("[AnxietySystem] Ansiedad: " + (NormalizedAnxiety * 100f).ToString("F0") + "%");
    }

    // -------------------------------------------------------
    //  Reacciones a eventos
    // -------------------------------------------------------

    private void AlSubirVisitante()   => AumentarAnsiedad(visitorBoardIncrease);
    private void AlErrorDecision()    => AumentarAnsiedad(wrongDecisionIncrease);
    private void AlTerminarTurno()    => anxietyLevel = Mathf.Max(0f, anxietyLevel - 0.3f);

    // Llamado desde QuestionSystem cuando detecta anomalía
    public void AnomaliaDetectada()   => AumentarAnsiedad(anomalyIncrease);

    // Usado por la tienda (chicles)
    public void ReducirAnsiedad(float cantidad)
    {
        anxietyLevel = Mathf.Clamp(anxietyLevel - cantidad, 0f, maxLevel);
        ActualizarUI();
    }

    // -------------------------------------------------------
    //  UI
    // -------------------------------------------------------

    private void ActualizarUI()
    {
        if (anxietyBar  != null) anxietyBar.value = NormalizedAnxiety;
        if (anxietyLabel != null)
            anxietyLabel.text = "TENSIÓN: " + (NormalizedAnxiety * 100f).ToString("F0") + "%";

        // Color de la barra según nivel
        if (anxietyFill != null)
        {
            if (NormalizedAnxiety < 0.4f)
                anxietyFill.color = Color.Lerp(ColorCalma, ColorMedio,
                    NormalizedAnxiety / 0.4f);
            else
                anxietyFill.color = Color.Lerp(ColorMedio, ColorPanico,
                    (NormalizedAnxiety - 0.4f) / 0.6f);
        }
    }
}