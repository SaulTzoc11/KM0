using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class PhoneController : MonoBehaviour
{
    [Header("Referencia al panel del teléfono")]
    [SerializeField] private RectTransform phonePanel;  // Phone_Panel

    [Header("Textos de la pantalla del teléfono")]
    [SerializeField] private TMP_Text nameValue;
    [SerializeField] private TMP_Text destValue;
    [SerializeField] private TMP_Text descValue;
    [SerializeField] private Image    passengerPhotoSmall;

    [Header("Tecla para abrir/cerrar el teléfono")]
    [SerializeField] private KeyCode phoneKey = KeyCode.Tab;

    [Header("Animación")]
    [SerializeField] private float animationDuration = 0.35f;

    // Posición fuera de pantalla (abajo) y posición visible
    private Vector2 _posEscondido;
    private Vector2 _posVisible;
    private bool    _phoneVisible = false;
    private bool    _animating    = false;

    private Passengerdata _currentData;

    // -------------------------------------------------------
    //  Inicialización
    // -------------------------------------------------------

    private void Awake()
    {
        // El teléfono empieza fuera de pantalla abajo
        // Estos valores se calculan en Start según el tamaño real
    }

    private void Start()
    {
        // Calcular posiciones relativas al Canvas
        float altura = phonePanel.rect.height > 0 ? phonePanel.rect.height : 800f;

        _posVisible   = new Vector2(0, 0);
        _posEscondido = new Vector2(0, -(altura + 100f));

        phonePanel.anchoredPosition = _posEscondido;
        phonePanel.gameObject.SetActive(true); // activo pero fuera de pantalla
    }

    private void OnEnable()
    {
        Passengergenerator.OnPassengerGenerated += GuardarDatos;
    }

    private void OnDisable()
    {
        Passengergenerator.OnPassengerGenerated -= GuardarDatos;
    }

    private void GuardarDatos(Passengerdata data)
    {
        _currentData = data;
        // Si el teléfono está abierto, actualizar los datos
        if (_phoneVisible) MostrarDatos(data);
    }

    // -------------------------------------------------------
    //  Input
    // -------------------------------------------------------

    private void Update()
    {
        if (Input.GetKeyDown(phoneKey) && !_animating)
        {
            if (_phoneVisible)
                StartCoroutine(AnimarTelefono(false));
            else
            {
                if (_currentData != null) MostrarDatos(_currentData);
                StartCoroutine(AnimarTelefono(true));
            }
        }
    }

    // -------------------------------------------------------
    //  Mostrar datos con efecto typewriter
    // -------------------------------------------------------

    private void MostrarDatos(Passengerdata data)
    {
        StopAllCoroutines();
        if (nameValue != null) StartCoroutine(Typewriter(nameValue, data.passengerName,    0.04f));
        if (destValue != null) StartCoroutine(Typewriter(destValue, data.appDestination,   0.04f));
        if (descValue != null) StartCoroutine(Typewriter(descValue, data.appDescription,   0.03f));
        if (passengerPhotoSmall != null && data.appPhoto != null)
            passengerPhotoSmall.sprite = data.appPhoto;
    }

    private IEnumerator Typewriter(TMP_Text campo, string texto, float velocidad)
    {
        campo.text = "";
        yield return new WaitForSeconds(0.1f); // pequeño delay al abrir
        foreach (char c in texto)
        {
            campo.text += c;
            yield return new WaitForSeconds(velocidad);
        }
    }

    // -------------------------------------------------------
    //  Animación de subida/bajada
    // -------------------------------------------------------

    private IEnumerator AnimarTelefono(bool mostrar)
    {
        _animating = true;
        _phoneVisible = mostrar;

        Vector2 desde = phonePanel.anchoredPosition;
        Vector2 hasta = mostrar ? _posVisible : _posEscondido;

        float tiempo = 0f;
        while (tiempo < animationDuration)
        {
            tiempo += Time.deltaTime;
            float t = tiempo / animationDuration;
            // Ease out cubic para movimiento suave
            float ease = 1f - Mathf.Pow(1f - t, 3f);
            phonePanel.anchoredPosition = Vector2.Lerp(desde, hasta, ease);
            yield return null;
        }

        phonePanel.anchoredPosition = hasta;
        _animating = false;
    }

    // -------------------------------------------------------
    //  Ocultar teléfono (llamado desde otros sistemas)
    // -------------------------------------------------------
    public void OcultarTelefono()
    {
        if (_phoneVisible && !_animating)
            StartCoroutine(AnimarTelefono(false));
    }
}