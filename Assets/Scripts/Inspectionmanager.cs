using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class InspectionManager : MonoBehaviour
{
    [Header("--- Ficha de la App ---")]
    [SerializeField] private Image    appPhotoImage;
    [SerializeField] private TMP_Text appNameText;
    [SerializeField] private TMP_Text appDestText;
    [SerializeField] private TMP_Text appDescText;

    [Header("--- Pasajero real en la acera ---")]
    [SerializeField] private Image    realPassengerImage;

    [Header("--- Botones de decisión ---")]
    [SerializeField] private Button   acceptButton;   // "Abrir ventana / Preguntar"
    [SerializeField] private Button   rejectButton;   // "Ignorar / No abrir"

    [Header("--- Paneles a activar/desactivar ---")]
    [SerializeField] private GameObject inspectionPanel;  // Este mismo panel
    [SerializeField] private GameObject questionPanel;    // Panel de preguntas

    // Pasajero actual
    private Passengerdata _current;

    // -------------------------------------------------------
    //  Ciclo de vida Unity
    // -------------------------------------------------------

    private void Awake()
    {
        // Conectar botones
        if (acceptButton != null) acceptButton.onClick.AddListener(OnAccept);
        if (rejectButton != null) rejectButton.onClick.AddListener(OnReject);
    }

    private void OnEnable()
    {
        Passengergenerator.OnPassengerGenerated += HandleNewPassenger;
    }

    private void OnDisable()
    {
        Passengergenerator.OnPassengerGenerated -= HandleNewPassenger;
    }

    // -------------------------------------------------------
    //  Recibe el pasajero y llena la UI
    // -------------------------------------------------------

    private void HandleNewPassenger(Passengerdata data)
    {
        _current = data;

        // Llenar ficha de la App
        if (appPhotoImage  != null) appPhotoImage.sprite  = data.appPhoto;
        if (appNameText    != null) appNameText.text       = data.passengerName;
        if (appDestText    != null) appDestText.text       = data.appDestination;
        if (appDescText    != null) appDescText.text       = data.appDescription;

        // Mostrar sprite real del pasajero
        if (realPassengerImage != null) realPassengerImage.sprite = data.realPhoto;

        // Activar panel
        if (inspectionPanel != null) inspectionPanel.SetActive(true);
    }

    // -------------------------------------------------------
    //  Botón ACEPTAR → pasa a fase de preguntas
    // -------------------------------------------------------

    public void OnAccept()
    {
        Debug.Log("[Inspection] Jugador abre la ventana. Iniciando interrogatorio.");

        if (inspectionPanel != null) inspectionPanel.SetActive(false);
        if (questionPanel   != null) questionPanel.SetActive(true);
    }

    // -------------------------------------------------------
    //  Botón RECHAZAR → evalúa sin preguntar
    // -------------------------------------------------------

    public void OnReject()
    {
        bool esVisitante = (_current.passengerType == PassengerType.Visitor);

        if (esVisitante)
        {
            Debug.Log("[Inspection] Correcto: era un visitante. +Reputación");
            GameEvents.TriggerCorrectReject();
        }
        else
        {
            Debug.Log("[Inspection] Incorrecto: era humano. -Reputación");
            GameEvents.TriggerWrongReject();
        }

        if (inspectionPanel != null) inspectionPanel.SetActive(false);
    }
}