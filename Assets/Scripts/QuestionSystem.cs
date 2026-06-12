using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class QuestionSystem : MonoBehaviour
{
    [Header("--- Botones de preguntas (asignar exactamente 4) ---")]
    [SerializeField] private Button[]   questionButtons;
    [SerializeField] private TMP_Text[] questionLabels;    // Texto visible en cada botón

    [Header("--- Respuesta del pasajero ---")]
    [SerializeField] private TMP_Text answerText;
    [SerializeField] private float    typewriterSpeed = 0.03f; // Segundos entre letra y letra

    [Header("--- Botones de decisión final (ocultos al inicio) ---")]
    [SerializeField] private Button finalAcceptButton;   // "Subir al taxi"
    [SerializeField] private Button finalDenyButton;     // "Denegar acceso"

    [Header("--- Barra de sospecha ---")]
    [SerializeField] private Slider suspicionBar;        // 0 = nada, 1 = máxima sospecha

    [Header("--- Panel de preguntas (este mismo GameObject) ---")]
    [SerializeField] private GameObject questionPanel;

    [Header("--- Referencia al InspectionManager ---")]
    [SerializeField] private InspectionManager inspectionManager;

    // -------------------------------------------------------
    //  Estado interno
    // -------------------------------------------------------

    private Passengerdata _current;
    private bool[]        _preguntasHechas;
    private int           _anomaliasEncontradas;
    private int           _preguntasRealizadas;
    private const int     TOTAL = 4;

    // Orden fijo de los botones
    private static readonly QuestionType[] Orden =
    {
        QuestionType.Destination,
        QuestionType.Name,
        QuestionType.Origin,
        QuestionType.Empathy
    };

    // Texto legible para cada botón
    private static readonly Dictionary<QuestionType, string> Textos =
        new Dictionary<QuestionType, string>
        {
            { QuestionType.Destination, "¿A dónde se dirige esta noche?" },
            { QuestionType.Name,        "¿Puede confirmar su nombre?"    },
            { QuestionType.Origin,      "¿De dónde viene usted?"         },
            { QuestionType.Empathy,     "¿Cómo estuvo su día?"           }
        };

    // -------------------------------------------------------
    //  Ciclo de vida Unity
    // -------------------------------------------------------

    private void Awake()
    {
        if (finalAcceptButton != null)
            finalAcceptButton.onClick.AddListener(OnFinalAccept);
        if (finalDenyButton != null)
            finalDenyButton.onClick.AddListener(OnFinalDeny);

        MostrarBotonesFinales(false);

        // Suscribirse en Awake para recibir el evento aunque el panel esté inactivo
        Passengergenerator.OnPassengerGenerated += IniciarPreguntas;
    }

    private void OnDestroy()
    {
        Passengergenerator.OnPassengerGenerated -= IniciarPreguntas;
    }

    private void OnEnable()
    {
        // Si el panel se activa después de que ya hay pasajero, cargar datos
        if (Passengergenerator.Current != null && _current == null)
            IniciarPreguntas(Passengergenerator.Current);
    }

    private void OnDisable() { }

    // -------------------------------------------------------
    //  Inicializar al recibir nuevo pasajero
    // -------------------------------------------------------

    private void IniciarPreguntas(Passengerdata data)
    {
        _current               = data;
        _preguntasHechas       = new bool[TOTAL];
        _anomaliasEncontradas  = 0;
        _preguntasRealizadas   = 0;

        if (answerText    != null) answerText.text   = "";
        if (suspicionBar  != null) suspicionBar.value = 0f;

        MostrarBotonesFinales(false);

        // Configurar los 4 botones
        for (int i = 0; i < questionButtons.Length && i < TOTAL; i++)
        {
            int idx = i; // necesario para que el closure capture el valor correcto
            questionButtons[i].onClick.RemoveAllListeners();
            questionButtons[i].onClick.AddListener(() => HacerPregunta(idx));
            questionButtons[i].interactable = true;

            if (questionLabels != null && i < questionLabels.Length)
                questionLabels[i].text = Textos[Orden[i]];
        }
    }

    // -------------------------------------------------------
    //  El jugador pulsa un botón de pregunta
    // -------------------------------------------------------

    private void HacerPregunta(int index)
    {
        if (_preguntasHechas[index]) return;

        _preguntasHechas[index]       = true;
        questionButtons[index].interactable = false;
        _preguntasRealizadas++;

        // Buscar la respuesta del pasajero para este tipo de pregunta
        QuestionAnswer respuesta = null;
        foreach (var qa in _current.answers)
        {
            if (qa.questionType == Orden[index])
            {
                respuesta = qa;
                break;
            }
        }

        string textoRespuesta = (respuesta != null) ? respuesta.answerText : "...";

        // Si la respuesta es una anomalía, subir la barra de sospecha
        if (respuesta != null && respuesta.isAnomaly)
        {
            _anomaliasEncontradas++;
            ActualizarBarraSospecha();
            Debug.Log("[QuestionSystem] Anomalía detectada. Total: " + _anomaliasEncontradas);
        }

        StopAllCoroutines();
        StartCoroutine(EfectoTypewriter(textoRespuesta));

        // Si ya se hicieron las 4 preguntas, mostrar decisión final
        if (_preguntasRealizadas >= TOTAL)
            StartCoroutine(MostrarBotonesFinalesDespues(1.5f));
    }

    // -------------------------------------------------------
    //  Efecto typewriter (letra por letra)
    // -------------------------------------------------------

    private IEnumerator EfectoTypewriter(string texto)
    {
        answerText.text = "";
        foreach (char c in texto)
        {
            answerText.text += c;
            yield return new WaitForSeconds(typewriterSpeed);
        }
    }

    // -------------------------------------------------------
    //  Barra de sospecha
    // -------------------------------------------------------

    private void ActualizarBarraSospecha()
    {
        if (suspicionBar != null)
            suspicionBar.value = (float)_anomaliasEncontradas / TOTAL;
    }

    // -------------------------------------------------------
    //  Botones finales
    // -------------------------------------------------------

    private IEnumerator MostrarBotonesFinalesDespues(float delay)
    {
        yield return new WaitForSeconds(delay);
        MostrarBotonesFinales(true);
    }

    private void MostrarBotonesFinales(bool visible)
    {
        if (finalAcceptButton != null) finalAcceptButton.gameObject.SetActive(visible);
        if (finalDenyButton   != null) finalDenyButton.gameObject.SetActive(visible);
    }

    // -------------------------------------------------------
    //  Decisión final del jugador
    // -------------------------------------------------------

    public void OnFinalAccept()
    {
        if (questionPanel != null) questionPanel.SetActive(false);

        if (_current.passengerType == PassengerType.Visitor)
        {
            Debug.Log("[QuestionSystem] Visitante subió al taxi. Viaje peligroso.");
            GameEvents.TriggerVisitorBoarded();
        }
        else
        {
            Debug.Log("[QuestionSystem] Humano subió al taxi. Viaje normal.");
            GameEvents.TriggerHumanBoarded();
        }
    }

    public void OnFinalDeny()
    {
        if (questionPanel != null) questionPanel.SetActive(false);

        if (_current.passengerType == PassengerType.Visitor)
        {
            Debug.Log("[QuestionSystem] Denegación correcta: era visitante.");
            GameEvents.TriggerCorrectReject();
        }
        else
        {
            Debug.Log("[QuestionSystem] Denegación incorrecta: era humano.");
            GameEvents.TriggerWrongReject();
        }

        // Volver a mostrar el panel de inspección con botones para el siguiente pasajero
        if (inspectionManager != null) inspectionManager.ResetearPaneles();
    }
}