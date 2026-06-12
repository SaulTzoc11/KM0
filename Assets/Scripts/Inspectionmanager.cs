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
    [SerializeField] private Button   acceptButton;
    [SerializeField] private Button   rejectButton;

    [Header("--- Paneles a activar/desactivar ---")]
    [SerializeField] private GameObject inspectionPanel;
    [SerializeField] private GameObject questionPanel;

    // Pasajero actual
    private Passengerdata _current;

    // -------------------------------------------------------
    //  Ciclo de vida Unity
    // -------------------------------------------------------

    private void Awake()
    {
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

        // Resetear estado: ocultar preguntas, mostrar inspección con botones
        ResetearPaneles();
    }

    // -------------------------------------------------------
    //  Resetear al estado inicial (botones visibles)
    // -------------------------------------------------------

    public void ResetearPaneles()
    {
        // Siempre ocultar el panel de preguntas primero
        if (questionPanel   != null) questionPanel.SetActive(false);

        // Mostrar panel de inspección
        if (inspectionPanel != null) inspectionPanel.SetActive(true);

        // Asegurar que los botones están activos e interactuables
        if (acceptButton != null)
        {
            acceptButton.gameObject.SetActive(true);
            acceptButton.interactable = true;
        }
        if (rejectButton != null)
        {
            rejectButton.gameObject.SetActive(true);
            rejectButton.interactable = true;
        }

        Debug.Log("[InspectionManager] Paneles reseteados. Botones visibles.");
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