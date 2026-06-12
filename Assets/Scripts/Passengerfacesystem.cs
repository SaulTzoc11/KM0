using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class PassengerFaceSystem : MonoBehaviour
{
    public static PassengerFaceSystem Instance { get; private set; }

    [Header("Imagen del pasajero en asiento trasero")]
    [SerializeField] private Image passengerImage;

    [Header("Texto del nombre en vista trasera (opcional)")]
    [SerializeField] private TMP_Text passengerNameText;

    [Header("Expresiones del pasajero actual")]
    [SerializeField] private Sprite[] normalExpressions;     // Ansiedad 0-30%
    [SerializeField] private Sprite[] uncomfortExpressions;  // Ansiedad 30-60%
    [SerializeField] private Sprite[] strangeExpressions;    // Ansiedad 60-80%
    [SerializeField] private Sprite[] horrifyingExpressions; // Ansiedad 80-100%

    [Header("Configuración")]
    [SerializeField] private float changeInterval = 8f;

    private bool  _active        = false;
    private bool  _isVisitor     = false;
    private float _changeTimer   = 0f;
    private float _currentAnxiety = 0f;
    private Passengerdata _currentData;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
    }

    private void OnEnable()
    {
        GameEvents.OnAnxietyChanged += ActualizarAnsiedad;
    }

    private void OnDisable()
    {
        GameEvents.OnAnxietyChanged -= ActualizarAnsiedad;
    }

    private void ActualizarAnsiedad(float nivel) => _currentAnxiety = nivel;

    public void Iniciar(bool esVisitante, Passengerdata data)
    {
        _active      = true;
        _isVisitor   = esVisitante;
        _currentData = data;
        _changeTimer = changeInterval;

        // Mostrar foto real del pasajero si tiene sprite asignado
        if (passengerImage != null && data?.realPhoto != null)
            passengerImage.sprite = data.realPhoto;

        // Mostrar nombre en vista trasera
        if (passengerNameText != null && data != null)
        {
            passengerNameText.text = data.passengerName;
            passengerNameText.gameObject.SetActive(true);
        }

        MostrarExpresionSegunAnsiedad();
    }

    public void Detener()
    {
        _active = false;

        // Limpiar imagen y nombre al terminar el viaje
        if (passengerImage  != null) passengerImage.sprite = null;
        if (passengerNameText != null) passengerNameText.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (!_active) return;

        _changeTimer -= Time.deltaTime;
        if (_changeTimer <= 0f)
        {
            _changeTimer = changeInterval;
            MostrarExpresionSegunAnsiedad();
        }
    }

    // -------------------------------------------------------
    //  Cambiar expresión según ansiedad
    // -------------------------------------------------------

    public void MostrarExpresionSegunAnsiedad()
    {
        // Si el pasajero tiene foto real asignada, usarla siempre
        if (_currentData?.realPhoto != null)
        {
            if (passengerImage != null) passengerImage.sprite = _currentData.realPhoto;
            return;
        }

        // Si no hay foto, usar los pools de expresiones
        Sprite[] pool = ObtenerPool(_currentAnxiety);
        if (pool == null || pool.Length == 0) return;

        Sprite nueva = pool[Random.Range(0, pool.Length)];
        if (passengerImage != null) passengerImage.sprite = nueva;
    }

    public void MostrarExpresion(Sprite expresion)
    {
        if (passengerImage != null && expresion != null)
            passengerImage.sprite = expresion;
    }

    private Sprite[] ObtenerPool(float ansiedad)
    {
        if (ansiedad >= 0.80f && horrifyingExpressions?.Length > 0)
            return horrifyingExpressions;
        if (ansiedad >= 0.60f && strangeExpressions?.Length > 0)
            return strangeExpressions;
        if (ansiedad >= 0.30f && uncomfortExpressions?.Length > 0)
            return uncomfortExpressions;
        return normalExpressions;
    }
}